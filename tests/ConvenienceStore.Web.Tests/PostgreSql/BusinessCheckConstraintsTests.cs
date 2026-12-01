using ConvenienceStore.Web.Tests.HaTang;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Npgsql;

namespace ConvenienceStore.Web.Tests.PostgreSql;

internal static class BusinessCheckConstraintContract
{
    internal static readonly (string Table, string Name, string Sql)[] Checks =
    [
        ("ct_phieu_nhap", "ck_ctpn_gia_nhap", "(gia_nhap >= 0)"),
        ("ct_phieu_nhap", "ck_ctpn_so_luong_max", "(so_luong <= 2147483647)"),
        ("phieu_nhap", "ck_pn_tong_tien", "(tong_tien >= 0)"),
        ("ct_gio_hang", "ck_ctgh_gia_hop_le", "(don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0)"),
        ("ct_hoa_don", "ck_cthd_gia_hop_le", "(don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0)"),
        ("ct_phieu_doi_tra", "ck_ctdt_don_gia_thuc_tra", "(don_gia_thuc_tra >= 0)")
    ];
}

public sealed class BusinessCheckConstraintsTests(CsdlPostgreSqlTam database) : IClassFixture<CsdlPostgreSqlTam>
{
    private const string Baseline = "20261124050401_PostgreSqlBaseline";

    [Theory]
    [InlineData(1L, -1L, "ck_ctpn_gia_nhap")]
    [InlineData(2147483648L, 0L, "ck_ctpn_so_luong_max")]
    [InlineData(1L, 0L, null)]
    [InlineData(2147483647L, 0L, null)]
    [InlineData(2147483647L, 1L, null)]
    [InlineData(3L, 200L, null)]
    [InlineData(1L, long.MaxValue, null)]
    public Task PurchaseLine_EnforcesCostAndQuantityBoundary(long quantity, long cost, string? constraint) =>
        ProbeAsync("""
            INSERT INTO ct_phieu_nhap(phieu_nhap_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,gia_nhap)
            VALUES(970005,970006,'DB05','cai',@quantity,@cost) RETURNING thanh_tien
            """, constraint, constraint is null ? checked(quantity * cost) : null,
            ("quantity", quantity), ("cost", cost));

    [Theory]
    [InlineData(-1L, "ck_pn_tong_tien")]
    [InlineData(0L, null)]
    [InlineData(1000L, null)]
    public Task PurchaseHeader_EnforcesNonnegativeTotal(long total, string? constraint) =>
        ProbeAsync("""
            UPDATE phieu_nhap SET tong_tien=@total WHERE id=970005 RETURNING tong_tien
            """, constraint, constraint is null ? total : null, ("total", total));

    [Theory]
    [InlineData("cart", -100L, -100L, false)]
    [InlineData("cart", 0L, 0L, false)]
    [InlineData("cart", 150L, 0L, false)]
    [InlineData("cart", 1000L, -100L, false)]
    [InlineData("invoice", -100L, -100L, false)]
    [InlineData("invoice", 0L, 0L, false)]
    [InlineData("invoice", 150L, 0L, false)]
    [InlineData("invoice", 1000L, -100L, false)]
    [InlineData("cart", 100L, 0L, true)]
    [InlineData("cart", 1000L, 100L, true)]
    [InlineData("cart", 100L, 100L, true)]
    [InlineData("invoice", 100L, 0L, true)]
    [InlineData("invoice", 1000L, 100L, true)]
    [InlineData("invoice", 100L, 100L, true)]
    public Task SalesLine_RejectsInvalidPriceOrDiscount(string kind, long price, long discount, bool valid)
    {
        // A real promotion reference makes the old *_km check valid even for negative
        // discounts; multiples of 100 also satisfy the old discount modulo check.
        var sql = kind == "cart" ? """
            INSERT INTO ct_gio_hang(gio_hang_id,san_pham_id,so_luong,don_gia,giam_don_vi,khuyen_mai_id)
            VALUES(970005,970006,1,@price,@discount,970005) RETURNING don_gia-giam_don_vi
            """ : """
            INSERT INTO ct_hoa_don(hoa_don_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,
                don_gia,giam_don_vi,khuyen_mai_id,gia_von)
            VALUES(970005,970006,'DB05','cai',1,@price,@discount,970005,0) RETURNING thanh_tien
            """;
        var name = kind == "cart" ? "ck_ctgh_gia_hop_le" : "ck_cthd_gia_hop_le";
        return ProbeAsync(sql, valid ? null : name, valid ? price - discount : null,
            ("price", price), ("discount", discount));
    }

    [Theory]
    [InlineData(-1L, "ck_ctdt_don_gia_thuc_tra")]
    [InlineData(0L, null)]
    [InlineData(1L, null)]
    [InlineData(100L, null)]
    public Task ReturnLine_AllowsZeroButRejectsNegativePaidPrice(long price, string? constraint) =>
        ProbeAsync("""
            INSERT INTO ct_phieu_doi_tra(phieu_doi_tra_id,san_pham_id,hoa_don_id,so_luong,
                don_gia_thuc_tra,ly_do,cach_xu_ly,gia_von)
            VALUES(970005,970005,970005,1,@price,'LOI_SAN_PHAM','NHAP_LAI',0) RETURNING thanh_tien
            """, constraint, constraint is null ? price : null, ("price", price));

    [Theory]
    [InlineData("cost", "ck_ctpn_gia_nhap")]
    [InlineData("quantity", "ck_ctpn_so_luong_max")]
    [InlineData("cart", "ck_ctgh_gia_hop_le")]
    public async Task MutableRows_UpdateAlsoEnforcesNewChecks(string field, string constraint)
    {
        await ProbeAsync(field == "cart" ? """
            INSERT INTO ct_gio_hang(gio_hang_id,san_pham_id,so_luong,don_gia)
            VALUES(970005,970006,1,100);
            UPDATE ct_gio_hang SET don_gia=0 WHERE gio_hang_id=970005 AND san_pham_id=970006
            """ : """
            INSERT INTO ct_phieu_nhap(phieu_nhap_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,gia_nhap)
            VALUES(970005,970006,'DB05','cai',1,0);
            """ + (field == "cost"
                ? "UPDATE ct_phieu_nhap SET gia_nhap=-1 WHERE phieu_nhap_id=970005"
                : "UPDATE ct_phieu_nhap SET so_luong=2147483648 WHERE phieu_nhap_id=970005"), constraint, null);
    }

    [Fact]
    public void IncrementalMigration_ContainsOnlySixAddChecksAndSixInverseDrops()
    {
        using var db = database.TaoDbContext();
        var assembly = db.GetService<IMigrationsAssembly>();
        var entry = Assert.Single(assembly.Migrations, m => m.Key.EndsWith("_AddBusinessCheckConstraints"));
        var migration = assembly.CreateMigration(entry.Value, db.Database.ProviderName!);
        var up = migration.UpOperations.Select(o => Assert.IsType<AddCheckConstraintOperation>(o)).ToArray();
        var down = migration.DownOperations.Select(o => Assert.IsType<DropCheckConstraintOperation>(o)).ToArray();
        Assert.Equal(6, up.Length);
        Assert.Equal(6, down.Length);
        foreach (var expected in BusinessCheckConstraintContract.Checks)
        {
            var added = Assert.Single(up, o => o.Name == expected.Name);
            Assert.Equal("smartmart", added.Schema);
            Assert.Equal(expected.Table, added.Table);
            Assert.Equal(expected.Sql, added.Sql);
            var removed = Assert.Single(down, o => o.Name == expected.Name);
            Assert.Equal("smartmart", removed.Schema);
            Assert.Equal(expected.Table, removed.Table);
        }
    }

    [Fact]
    public async Task Migration_UpDownReUp_PreservesBaselineCatalogAndExistingData()
    {
        await using var db = database.TaoDbContext();
        var migrator = db.GetService<IMigrator>();
        var before = await CatalogWithoutDb05Async();
        var policyCount = await database.DocMotGiaTriAsync("SELECT count(*) FROM chinh_sach_doi_tra");
        var targetChecks = await NewChecksAsync();
        Assert.Equal(6, targetChecks.Length);
        try
        {
            await migrator.MigrateAsync(Baseline);
            Assert.Empty(await NewChecksAsync());
            Assert.Equal(89L, await database.DocMotGiaTriAsync("SELECT count(*) FROM pg_constraint WHERE connamespace='smartmart'::regnamespace AND contype='c'"));
            Assert.Single(await db.Database.GetAppliedMigrationsAsync());
            Assert.Equal(before, await CatalogWithoutDb05Async());
            // These rows pass the published baseline. Roll them back before re-Up.
            await ProbeAsync("""
                INSERT INTO ct_phieu_nhap(phieu_nhap_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,gia_nhap)
                VALUES(970005,970006,'DB05','cai',1,-1) RETURNING thanh_tien
                """, null, -1L);
        }
        finally
        {
            await migrator.MigrateAsync();
        }
        Assert.Equal(targetChecks, await NewChecksAsync());
        Assert.Equal(95L, await database.DocMotGiaTriAsync("SELECT count(*) FROM pg_constraint WHERE connamespace='smartmart'::regnamespace AND contype='c'"));
        Assert.Equal(2, (await db.Database.GetAppliedMigrationsAsync()).Count());
        Assert.Equal(before, await CatalogWithoutDb05Async());
        Assert.Equal(policyCount, await database.DocMotGiaTriAsync("SELECT count(*) FROM chinh_sach_doi_tra"));
        Assert.False(db.Database.HasPendingModelChanges());
        await PurchaseLine_EnforcesCostAndQuantityBoundary(1, -1, "ck_ctpn_gia_nhap");
    }

    private async Task<string[]> NewChecksAsync() => (string[])(await database.DocMotGiaTriAsync("""
        SELECT ARRAY(SELECT c.relname || '|' || k.conname || '|' || pg_get_constraintdef(k.oid)
            FROM pg_constraint k JOIN pg_class c ON c.oid=k.conrelid
            WHERE k.connamespace='smartmart'::regnamespace AND k.conname IN
              ('ck_ctpn_gia_nhap','ck_ctpn_so_luong_max','ck_pn_tong_tien',
               'ck_ctgh_gia_hop_le','ck_cthd_gia_hop_le','ck_ctdt_don_gia_thuc_tra')
            ORDER BY k.conname)
        """))!;

    private async Task<string> CatalogWithoutDb05Async() => (string)(await database.DocMotGiaTriAsync("""
        SELECT jsonb_build_object(
            'objects',(SELECT jsonb_agg(jsonb_build_array(relname,relkind,relowner,relacl::text,
                relrowsecurity,relforcerowsecurity,reloptions) ORDER BY relname)
                FROM pg_class WHERE relnamespace='smartmart'::regnamespace),
            'columns',(SELECT jsonb_agg(jsonb_build_array(c.relname,a.attname,format_type(a.atttypid,a.atttypmod),
                a.attnotnull,a.attidentity,a.attgenerated,pg_get_expr(d.adbin,d.adrelid)) ORDER BY c.relname,a.attnum)
                FROM pg_attribute a JOIN pg_class c ON c.oid=a.attrelid
                LEFT JOIN pg_attrdef d ON d.adrelid=c.oid AND d.adnum=a.attnum
                WHERE c.relnamespace='smartmart'::regnamespace AND a.attnum>0 AND NOT a.attisdropped),
            'constraints',(SELECT jsonb_agg(jsonb_build_array(conname,pg_get_constraintdef(oid),convalidated) ORDER BY conname)
                FROM pg_constraint WHERE connamespace='smartmart'::regnamespace AND conname NOT IN
                  ('ck_ctpn_gia_nhap','ck_ctpn_so_luong_max','ck_pn_tong_tien',
                   'ck_ctgh_gia_hop_le','ck_cthd_gia_hop_le','ck_ctdt_don_gia_thuc_tra')),
            'indexes',(SELECT jsonb_agg(indexdef ORDER BY tablename,indexname) FROM pg_indexes WHERE schemaname='smartmart'),
            'triggers',(SELECT jsonb_agg(pg_get_triggerdef(t.oid) ORDER BY c.relname,t.tgname)
                FROM pg_trigger t JOIN pg_class c ON c.oid=t.tgrelid
                WHERE c.relnamespace='smartmart'::regnamespace AND NOT t.tgisinternal),
            'functions',(SELECT jsonb_agg(pg_get_functiondef(oid) ORDER BY proname) FROM pg_proc WHERE pronamespace='smartmart'::regnamespace),
            'policies',(SELECT jsonb_agg(to_jsonb(p) ORDER BY tablename,policyname) FROM pg_policies p WHERE schemaname='smartmart'),
            'sequences',(SELECT jsonb_agg(to_jsonb(s) ORDER BY sequencename) FROM pg_sequences s WHERE schemaname='smartmart')
        )::text
        """))!;

    private async Task ProbeAsync(string sql, string? constraint, long? expected, params (string Name, object Value)[] values)
    {
        await using var connection = await database.MoKetNoiAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        await using (var seed = new NpgsqlCommand(Seed, connection, transaction))
            await seed.ExecuteNonQueryAsync();
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in values) command.Parameters.AddWithValue(name, value);
        try
        {
            if (constraint is null)
                Assert.Equal(expected, (long)(await command.ExecuteScalarAsync())!);
            else
            {
                var error = await Assert.ThrowsAsync<PostgresException>(async () => { await command.ExecuteScalarAsync(); });
                Assert.Equal(PostgresErrorCodes.CheckViolation, error.SqlState);
                Assert.Equal(constraint, error.ConstraintName);
                Assert.Equal("smartmart", error.SchemaName);
            }
        }
        finally
        {
            await transaction.RollbackAsync();
        }
        Assert.Equal(0L, await database.DocMotGiaTriAsync("SELECT count(*) FROM tai_khoan WHERE id=970005"));
    }

    private const string Seed = """
        INSERT INTO tai_khoan(id,ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id)
            VALUES(970005,'db05_actor','synthetic','DB05',1);
        INSERT INTO danh_muc(id,ten) VALUES(970005,'DB05');
        INSERT INTO san_pham(id,ma,ten_san_pham,danh_muc_id,don_vi_tinh,nguoi_tao_id)
            VALUES(970005,'DB05-SP1','DB05',970005,'cai',970005),
                  (970006,'DB05-SP2','DB05',970005,'cai',970005);
        INSERT INTO nha_cung_cap(id,ma,ten,so_dien_thoai) VALUES(970005,'DB05-NCC','DB05','0900970005');
        INSERT INTO phieu_nhap(id,ma_phieu,nha_cung_cap_id,ngay_nhap,nguoi_lap_id)
            VALUES(970005,'DB05-PN',970005,CURRENT_DATE,970005);
        INSERT INTO chuong_trinh_khuyen_mai(id,ma,ten,loai_giam,gia_tri,bat_dau_luc,ket_thuc_luc,nguoi_tao_id)
            VALUES(970005,'DB05-KM','DB05','PHAN_TRAM',10,now(),now()+interval '1 day',970005);
        INSERT INTO gio_hang(id,thu_ngan_id,trang_thai,hoan_tat_luc) VALUES(970005,970005,'DA_HOAN_TAT',now());
        INSERT INTO hoa_don(id,ma_hoa_don,gio_hang_id,thu_ngan_id,thanh_toan_luc,tong_tien_hang,tong_thanh_toan,tien_khach_dua,tien_thua)
            VALUES(970005,'DB05-HD',970005,970005,now(),1000,1000,1000,0);
        INSERT INTO ct_hoa_don(hoa_don_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,don_gia,gia_von)
            VALUES(970005,970005,'DB05','cai',1,1000,0);
        INSERT INTO chinh_sach_doi_tra(id,hieu_luc_tu) VALUES(970005,now());
        INSERT INTO phieu_doi_tra(id,ma_phieu,loai,hoa_don_goc_id,chinh_sach_id,trang_thai,gia_tri_hang_tra,tien_hoan,thu_ngan_id,hoan_tat_luc)
            VALUES(970005,'DB05-TH','TRA_HANG',970005,970005,'HOAN_TAT',1000,1000,970005,now());
        """;
}
