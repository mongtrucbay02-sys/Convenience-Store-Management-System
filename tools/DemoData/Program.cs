using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Data;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Modules.Inventory.Services;
using ConvenienceStore.Web.Modules.Inventory.Models;
using ConvenienceStore.Web.Modules.Purchasing.Controllers;
using ConvenienceStore.Web.Modules.Purchasing.Models;
using ConvenienceStore.Web.Modules.Purchasing.Services;
using ConvenienceStore.Web.Modules.Reports.Models;
using ConvenienceStore.Web.Modules.Reports.Services;
using ConvenienceStore.Web.Modules.Returns.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;

namespace SmartMart.DemoData;

internal static class Program
{
    private const int ProductCount = 100;
    private const int Days = 60;
    private const long OpeningCash = 1_000_000;
    private static readonly TimeSpan Vietnam = TimeSpan.FromHours(7);
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static async Task<int> Main(string[] args)
    {
        try
        {
            if (args.Length != 3 || args[0] is not ("seed" or "verify") ||
                !DateOnly.TryParseExact(args[1], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var anchor))
                throw new ArgumentException("Usage: DemoData seed|verify YYYY-MM-DD OUTPUT.json. Use scripts/ci/run-demo-rehearsal.sh for seed; direct seed requires its container/server/database ownership proof. Read-only verify needs SMARTMART_DEMO_ISOLATED=1 and SMARTMART_DEMO_CONNECTION.");
            if (Environment.GetEnvironmentVariable("SMARTMART_DEMO_ISOLATED") != "1")
                throw new InvalidOperationException("Explicit isolated-database acknowledgement is required.");
            var connection = new NpgsqlConnectionStringBuilder(
                Environment.GetEnvironmentVariable("SMARTMART_DEMO_CONNECTION") ?? "");
            if (connection.Host is not ("127.0.0.1" or "localhost" or "::1") ||
                !Regex.IsMatch(connection.Database ?? "", @"^smartmart_demo_[a-z0-9_]{1,40}$"))
                throw new InvalidOperationException("Refused: use a loopback host and a disposable smartmart_demo_* database only.");
            connection.SearchPath = "smartmart";
            connection.Pooling = false;
            await using var db = Db(connection.ConnectionString);
            var version = Convert.ToInt32(await db.DocMotGiaTriAsync("SHOW server_version_num", default));
            if (version is < 170000 or >= 180000)
                throw new InvalidOperationException("This rehearsal requires PostgreSQL 17.");
            if (args[0] == "seed")
            {
                // Every ownership check is read-only and precedes schema/data writes.
                await RunnerOwnership.RequireAsync(db, connection);
                await Seed(db, anchor);
            }
            var result = await Verify(db, anchor);
            var output = Path.GetFullPath(args[2]);
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            await File.WriteAllTextAsync(output, JsonSerializer.Serialize(result, JsonOptions) + "\n");
            Console.WriteLine($"Demo {args[0]} PASS: 100 products, 5 suppliers, 20 confirmed receipts, 120 invoices over 60 days; BC-02/03/06 and stock/cash reconciliation verified.");
            return 0;
        }
        catch (Exception error)
        {
            // No connection string or password is included in the diagnostic.
            Console.Error.WriteLine($"Demo rehearsal failed ({error.GetType().Name}): {error.Message}");
            return 1;
        }
    }

    private static CuaHangDbContext Db(string connection) => new(
        new DbContextOptionsBuilder<CuaHangDbContext>()
            .UseNpgsql(connection, pg => pg.SetPostgresVersion(17, 0)).Options);
    private static DichVuKho Stock(CuaHangDbContext db) => new(db, NullLogger<DichVuKho>.Instance);
    private static DateTimeOffset At(DateOnly day, int hour) => new(day.ToDateTime(new TimeOnly(hour, 0)), Vietnam);
    private static long SalePrice(int index) => 10_000 + index % 10 * 1_000;
    private static long Cost(int index) => 6_000 + index % 10 * 500;

    private static async Task Seed(CuaHangDbContext db, DateOnly anchor)
    {
        var existing = Convert.ToInt64(await db.DocMotGiaTriAsync(
            "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema='smartmart'", default));
        if (existing != 0)
            throw new InvalidOperationException("Seed refuses an existing smartmart schema. Create another empty disposable database; this tool never resets data.");
        var password = Environment.GetEnvironmentVariable("SMARTMART_DEMO_PASSWORD");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 16)
            throw new InvalidOperationException("Supply a unique synthetic demo password of at least 16 characters through SMARTMART_DEMO_PASSWORD.");
        var schema = Path.Combine(FindRepository(), "docs", "db", "schema_postgresql.sql");
        await db.ChayAsync(await File.ReadAllTextAsync(schema), default);
        var baselineSchemaFingerprint = await SchemaFingerprint(db);
        var first = anchor.AddDays(1 - Days);
        var start = At(first, 7).UtcDateTime;
        await db.ChayAsync("""
            INSERT INTO vai_tro(id,ma,ten) VALUES(1,'AD','Admin demo'),(2,'TN','Thu ngân demo'),(3,'NK','Kho demo');
            INSERT INTO tai_khoan(id,ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
            VALUES(1,'demo_admin',@hash,'Admin dữ liệu giả lập',1,FALSE),
                  (2,'demo_cashier',@hash,'Thu ngân dữ liệu giả lập',2,FALSE),
                  (3,'demo_warehouse',@hash,'Kho dữ liệu giả lập',3,FALSE);
            SELECT setval('smartmart.tai_khoan_id_seq',3);
            INSERT INTO quy_tien_mat(id,so_du,da_chot_so_du_dau) VALUES(1,0,FALSE);
            INSERT INTO quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu) VALUES(10000,FALSE,@start);
            INSERT INTO chinh_sach_doi_tra(so_ngay_doi_tra,nguong_tien_can_duyet,hieu_luc_tu) VALUES(7,500000,@start);
            """, default, ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), password)), ("@start", start));
        await SetJournalClock(db, At(first, 7));
        await new CashLedgerService().ConfirmOpeningAsync(db, 1, OpeningCash, 0, "Dữ liệu DEMO giả lập trên PG17 cô lập", default);
        var categories = new[] { "Đồ uống", "Sữa và dinh dưỡng", "Bánh kẹo", "Thực phẩm khô", "Chăm sóc cá nhân" };
        for (var i = 0; i < categories.Length; i++)
        {
            await db.ChayAsync("INSERT INTO danh_muc(id,ten,mo_ta) VALUES(@id,@name,'DEMO giả lập #103')", default,
                ("@id", i + 1), ("@name", categories[i]));
            await db.ChayAsync("""
                INSERT INTO nha_cung_cap(id,ma,ten,so_dien_thoai,email,ghi_chu)
                VALUES(@id,@code,@name,@phone,@email,'Dữ liệu giả lập; không phải NCC thật')
                """, default, ("@id", i + 1), ("@code", $"DEMO-NCC-{i + 1:00}"),
                ("@name", $"Nhà cung cấp demo {i + 1}"), ("@phone", $"09000000{i + 1:00}"),
                ("@email", $"supplier{i + 1}@example.invalid"));
        }
        await db.ChayAsync("SELECT setval('smartmart.danh_muc_id_seq',5); SELECT setval('smartmart.nha_cung_cap_id_seq',5);", default);
        var products = new long[ProductCount];
        var purchase = new PurchaseReceiptService(db, Stock(db), new FixedClock(At(first, 7)));
        for (var i = 0; i < products.Length; i++)
        {
            var item = await purchase.CreateProductAsync(new($"{categories[i % 5]} demo {i + 1:000}",
                i % 5 + 1, "Hộp", SalePrice(i)), 1, default);
            products[i] = item.Id;
        }

        // This is a synthetic history loader, not a POS acceptance test. Receipts
        // use PurchaseReceiptService; every stock/cash change uses the real
        // inventory/cash-ledger services. Append-only triggers remain enabled.
        for (var dayIndex = 0; dayIndex < Days; dayIndex++)
        {
            var day = first.AddDays(dayIndex);
            if (dayIndex % 15 == 0)
            {
                for (var supplier = 0; supplier < 5; supplier++)
                {
                    var at = At(day, 8).UtcDateTime;
                    await SetJournalClock(db, At(day, 8));
                    var receipts = new PurchaseReceiptService(db, Stock(db), new FixedClock(At(day, 8)));
                    var receipt = await receipts.CreateAsync(new() {
                        SupplierId = supplier + 1, SupplierDocument = $"DEMO-{dayIndex:00}-{supplier}",
                        Lines = Enumerable.Range(0, ProductCount).Where(i => i % 5 == supplier)
                            .Select(i => new PurchaseLineInput(products[i], 100, Cost(i))).ToList()
                    }, 3, default);
                    await receipts.ConfirmAsync(receipt, 3, default);
                    await db.ChayAsync("UPDATE phieu_nhap SET ngay_lap=@at WHERE id=@id", default, ("@at", at), ("@id", receipt));
                }
            }
            for (var sale = 0; sale < 2; sale++)
            {
                var at = At(day, 11 + sale * 6).UtcDateTime;
                var code = $"HD-DEMO-{dayIndex + 1:00}{sale + 1:00}";
                await SetJournalClock(db, At(day, 11 + sale * 6));
                var indexes = Enumerable.Range(0, 2).Select(line => (dayIndex * 4 + sale * 2 + line) % ProductCount).ToArray();
                var quantity = 1 + dayIndex % 3;
                var total = indexes.Sum(index => SalePrice(index) * quantity);
                await using var transaction = await db.Database.BeginTransactionAsync();
                var cart = await db.InsertIdAsync("""
                    INSERT INTO gio_hang(thu_ngan_id,trang_thai,ngay_tao,hoan_tat_luc)
                    VALUES(2,'DA_HOAN_TAT',@at,@at)
                    """, default, ("@at", at));
                var invoice = await db.InsertIdAsync("""
                    INSERT INTO hoa_don(ma_hoa_don,gio_hang_id,thu_ngan_id,thanh_toan_luc,
                      tong_tien_hang,tong_giam,tong_thanh_toan,tien_khach_dua,tien_thua)
                    VALUES(@code,@cart,2,@at,@total,0,@total,@total,0)
                    """, default, ("@code", code), ("@cart", cart), ("@at", at), ("@total", total));
                var movements = await Stock(db).GhiNhanBienDongAsync(new(LoaiBienDong.BAN_HANG,
                    invoice, code, 2, indexes.Select(index => new DongBienDong(products[index], quantity)).ToArray()));
                foreach (var index in indexes)
                {
                    var applied = movements.Dong.Single(item => item.SanPhamId == products[index]).GiaVonApDung;
                    await db.ChayAsync("""
                        INSERT INTO ct_hoa_don(hoa_don_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,don_gia,giam_don_vi,gia_von)
                        SELECT @invoice,id,ten_san_pham,don_vi_tinh,@quantity,@price,0,@cost FROM san_pham WHERE id=@product
                        """, default, ("@invoice", invoice), ("@product", products[index]),
                        ("@quantity", quantity), ("@price", SalePrice(index)), ("@cost", applied));
                }
                await new CashLedgerService().RecordSaleAsync(db, invoice, 2, total, default);
                await transaction.CommitAsync();
                db.ChangeTracker.Clear();
            }
        }
        await db.ChayAsync("""
            ALTER TABLE smartmart.the_kho ALTER COLUMN thoi_diem SET DEFAULT CURRENT_TIMESTAMP;
            ALTER TABLE smartmart.giao_dich_tien_mat ALTER COLUMN thoi_diem SET DEFAULT now();
            """, default);
        Check(await SchemaFingerprint(db) == baselineSchemaFingerprint,
            "The isolated seed did not preserve baseline schema definitions.");
    }

    private static async Task<object> Verify(CuaHangDbContext db, DateOnly anchor)
    {
        var first = anchor.AddDays(1 - Days);
        async Task<long> Scalar(string sql) => Convert.ToInt64(await db.DocMotGiaTriAsync(sql, default));
        var expectedSold = new long[ProductCount];
        long expectedRevenue = 0;
        for (var d = 0; d < Days; d++)
        for (var line = 0; line < 4; line++)
        {
            var index = (d * 4 + line) % ProductCount;
            expectedSold[index] += 1 + d % 3;
            expectedRevenue += SalePrice(index) * (1 + d % 3);
        }
        var counts = new SortedDictionary<string, long> {
            ["categories"] = await Scalar("SELECT COUNT(*) FROM danh_muc"),
            ["suppliers"] = await Scalar("SELECT COUNT(*) FROM nha_cung_cap"),
            ["products"] = await Scalar("SELECT COUNT(*) FROM san_pham"),
            ["receipts"] = await Scalar("SELECT COUNT(*) FROM phieu_nhap WHERE trang_thai='DA_NHAP_KHO'"),
            ["invoices"] = await Scalar("SELECT COUNT(*) FROM hoa_don WHERE trang_thai='DA_THANH_TOAN'"),
            ["invoiceDays"] = await Scalar("SELECT COUNT(DISTINCT (thanh_toan_luc AT TIME ZONE 'Asia/Ho_Chi_Minh')::date) FROM hoa_don"),
            ["stockMovements"] = await Scalar("SELECT COUNT(*) FROM the_kho"),
            ["cashEntries"] = await Scalar("SELECT COUNT(*) FROM giao_dich_tien_mat")
        };
        Check(counts["categories"] == 5 && counts["suppliers"] == 5 && counts["products"] == 100, "Reference/product counts differ.");
        Check(counts["receipts"] == 20 && counts["invoices"] == 120 && counts["invoiceDays"] == 60, "Document/date counts differ.");
        Check(counts["stockMovements"] == 640 && counts["cashEntries"] == 121, "Business services did not create the expected journals.");
        Check(await Scalar("SELECT COALESCE(SUM(tong_thanh_toan),0) FROM hoa_don") == expectedRevenue, "Invoice revenue differs from fixture formula.");
        Check(await Scalar("SELECT COALESCE(SUM(thanh_tien),0) FROM ct_hoa_don") == expectedRevenue, "Invoice details do not reconcile.");
        Check(await Scalar("SELECT so_du FROM quy_tien_mat WHERE id=1") == OpeningCash + expectedRevenue, "Cash balance does not reconcile.");
        Check(await Scalar("SELECT COALESCE(SUM(so_tien),0) FROM giao_dich_tien_mat WHERE loai='THU_BAN_HANG'") == expectedRevenue, "Cash journal does not reconcile.");
        Check(await Scalar("SELECT COUNT(*) FROM hoa_don WHERE diem_cong<>0 OR so_tien_mot_diem IS NOT NULL") == 0, "Demo must not award loyalty points.");
        Check(await Scalar("SELECT COUNT(*) FROM lich_su_diem") == 0, "Demo must not manufacture point history.");
        Check(await Scalar("SELECT COUNT(*) FROM pg_trigger t JOIN pg_class c ON c.oid=t.tgrelid JOIN pg_namespace n ON n.oid=c.relnamespace WHERE n.nspname='smartmart' AND NOT t.tgisinternal AND t.tgenabled='O'") == 17,
            "The 17 baseline triggers must remain enabled.");
        Check((string?)await db.DocMotGiaTriAsync("SELECT column_default FROM information_schema.columns WHERE table_schema='smartmart' AND table_name='the_kho' AND column_name='thoi_diem'", default) == "CURRENT_TIMESTAMP", "Stock journal default was not restored.");
        Check((string?)await db.DocMotGiaTriAsync("SELECT column_default FROM information_schema.columns WHERE table_schema='smartmart' AND table_name='giao_dich_tien_mat' AND column_name='thoi_diem'", default) == "now()", "Cash journal default was not restored.");
        Check(await Scalar("""
            SELECT COUNT(*) FROM ton_kho t WHERE t.so_luong_ton < 0 OR t.so_luong_ton <>
              (SELECT COALESCE(SUM(k.so_luong_thay_doi),0) FROM the_kho k WHERE k.san_pham_id=t.san_pham_id)
            """) == 0, "Stock balance and signed stock journal differ.");
        Check(await Scalar("""
            WITH ordered AS (
              SELECT san_pham_id,id,ton_sau,SUM(so_luong_thay_doi) OVER(PARTITION BY san_pham_id ORDER BY id) AS expected
              FROM the_kho)
            SELECT COUNT(*) FROM ordered WHERE ton_sau<>expected
            """) == 0, "A stock-journal running balance differs.");
        var reports = new OperationalReportsService(new PostgreSqlTransactionalReportsDataSource(db), new FixedClock(At(anchor, 23)));
        var query = new ReportQuery { Period = "custom", From = first, To = anchor, TopN = 50 };
        var bc02 = await reports.GetRevenueAsync(query, default);
        var bc03 = await reports.GetProductsAsync(query, default);
        var bc06 = await reports.GetInventoryAsync(query, default);
        Check(bc02.Message is null && bc03.Message is null && bc06.Message is null, "Report returned an error/no-data message.");
        Check(bc02.Metrics[0].Value == 120 && bc02.Metrics[3].Value == expectedRevenue, "BC-02 differs from invoices.");
        Check(bc03.Metrics[0].Value == expectedSold.Sum() && bc03.Metrics[3].Value == expectedRevenue, "BC-03 differs from invoice details.");
        Check(bc06.Metrics[0].Value == 100, "BC-06 does not contain every product.");
        var stockRows = bc06.Rows.Where(row => row.Key.StartsWith("product:", StringComparison.Ordinal)).ToArray();
        Check(stockRows.Length == 100, "BC-06 detail count differs.");
        foreach (var row in stockRows)
        {
            var index = checked((int)long.Parse(row.Key[8..], CultureInfo.InvariantCulture)) - 1;
            Check(index is >= 0 and < ProductCount, "Unexpected demo product ID.");
            Check(long.Parse(row.Cells[6], CultureInfo.InvariantCulture) == 0 &&
                  long.Parse(row.Cells[7], CultureInfo.InvariantCulture) == 400 &&
                  long.Parse(row.Cells[8], CultureInfo.InvariantCulture) == expectedSold[index] &&
                  long.Parse(row.Cells[9], CultureInfo.InvariantCulture) == 400 - expectedSold[index],
                $"BC-06 opening/in/out/closing mismatch for {row.Key}.");
        }
        var tables = await db.DocDanhSachAsync("""
            SELECT table_name FROM information_schema.tables
            WHERE table_schema='smartmart' AND table_type='BASE TABLE' ORDER BY table_name
            """, r => r.GetString(0), default);
        Check(tables.Count == 31, "Expected the current 31-table baseline.");
        var tableFingerprints = new SortedDictionary<string, string>();
        foreach (var table in tables)
        {
            var quoted = new NpgsqlCommandBuilder().QuoteIdentifier(table);
            var rows = await db.DocDanhSachAsync($"SELECT row_to_json(t)::text FROM smartmart.{quoted} t ORDER BY row_to_json(t)::text", r => r.GetString(0), default);
            tableFingerprints[table] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', rows))));
        }
        return new {
            scope = "SYNTHETIC_DEMO_ONLY_PG17_LOOPBACK",
            period = new { from = first, to = anchor, days = Days },
            counts, expectedRevenue, soldUnits = expectedSold.Sum(), closingUnits = 40_000 - expectedSold.Sum(),
            cashOpening = OpeningCash, cashClosing = OpeningCash + expectedRevenue,
            reconciliation = "PASS", reports = new { BC02 = bc02, BC03 = bc03, BC06 = bc06 }, tableFingerprints,
            schemaFingerprint = await SchemaFingerprint(db),
            limitations = "Functional demo data/restore only; setup owner login, not TO-BE runtime-role/ACL acceptance. Reviewer Trung must independently approve BC-02/03/06. No historical sprint completion or shared Supabase backup is claimed."
        };
    }

    private static async Task<string> SchemaFingerprint(CuaHangDbContext db)
    {
        var definitions = await db.DocDanhSachAsync("""
            SELECT definition FROM (
              SELECT 'column|'||table_name||'|'||column_name||'|'||udt_name||'|'||is_nullable||'|'||COALESCE(column_default,'')||'|'||is_identity||'|'||COALESCE(identity_generation,'') AS definition
                FROM information_schema.columns WHERE table_schema='smartmart'
              UNION ALL SELECT 'constraint|'||c.relname||'|'||k.conname||'|'||pg_get_constraintdef(k.oid)
                FROM pg_constraint k JOIN pg_class c ON c.oid=k.conrelid JOIN pg_namespace n ON n.oid=c.relnamespace WHERE n.nspname='smartmart'
              UNION ALL SELECT 'trigger|'||c.relname||'|'||t.tgname||'|'||t.tgenabled::text||'|'||pg_get_triggerdef(t.oid)
                FROM pg_trigger t JOIN pg_class c ON c.oid=t.tgrelid JOIN pg_namespace n ON n.oid=c.relnamespace WHERE n.nspname='smartmart' AND NOT t.tgisinternal
              UNION ALL SELECT 'function|'||pg_get_functiondef(p.oid)
                FROM pg_proc p JOIN pg_namespace n ON n.oid=p.pronamespace WHERE n.nspname='smartmart'
              UNION ALL SELECT 'index|'||indexname||'|'||indexdef FROM pg_indexes WHERE schemaname='smartmart'
              UNION ALL SELECT 'view|'||viewname||'|'||definition FROM pg_views WHERE schemaname='smartmart'
              UNION ALL SELECT 'table|'||c.relname||'|'||c.relrowsecurity::text||'|'||c.relforcerowsecurity::text
                FROM pg_class c JOIN pg_namespace n ON n.oid=c.relnamespace WHERE n.nspname='smartmart' AND c.relkind='r'
            ) definitions ORDER BY definition
            """, r => r.GetString(0), default);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join('\n', definitions))));
    }

    private static async Task SetJournalClock(CuaHangDbContext db, DateTimeOffset at)
    {
        // Only the brand-new disposable database is reachable. Inject timestamps
        // before INSERT so append-only history is never updated or triggers disabled.
        // Both original defaults are restored before a successful seed is accepted.
        var literal = at.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss'Z'", CultureInfo.InvariantCulture);
        await db.ChayAsync($"""
            ALTER TABLE smartmart.the_kho ALTER COLUMN thoi_diem SET DEFAULT TIMESTAMPTZ '{literal}';
            ALTER TABLE smartmart.giao_dich_tien_mat ALTER COLUMN thoi_diem SET DEFAULT TIMESTAMPTZ '{literal}';
            """, default);
    }

    private static string FindRepository()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "docs", "db", "schema_postgresql.sql"))) return directory.FullName;
        throw new FileNotFoundException("Run the tool from the repository checkout containing docs/db/schema_postgresql.sql.");
    }
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
