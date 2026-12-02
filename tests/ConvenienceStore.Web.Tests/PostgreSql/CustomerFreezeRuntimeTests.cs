using ConvenienceStore.Web.Modules.Customers.Services;
using ConvenienceStore.Web.Modules.Reports.Models;
using ConvenienceStore.Web.Modules.Reports.Services;
using ConvenienceStore.Web.Modules.Promotions.Services;
using ConvenienceStore.Web.Modules.Returns.Models;
using ConvenienceStore.Web.Modules.Returns.Services;
using ConvenienceStore.Web.Modules.Pos.Services;
using ConvenienceStore.Web.Shared.Data;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace ConvenienceStore.Web.Tests.PostgreSql;

public sealed partial class PostgreSqlRuntimeTests
{
    private static Task<int> AppendDisabledRule(ConvenienceStore.Web.Data.CuaHangDbContext db) => db.ChayAsync("""
        INSERT INTO quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu,nguoi_tao_id)
        VALUES(10000,FALSE,NOW(),1)
        """, default);

    [Fact]
    public async Task LoyaltyDisabled_NewCheckoutAndCancellationPreserveOldBalanceWithoutNewPointEvents()
    {
        var product = await Product();
        await using var db = Db();
        var customer = await new CustomerService(db).SaveAsync(null,
            new() { Name = "Khách giữ điểm cũ", Phone = "0901333444" }, 1, default);
        await db.ChayAsync("""
            UPDATE khach_hang SET diem_hien_co=5 WHERE id=@id;
            INSERT INTO lich_su_diem(khach_hang_id,loai,so_diem,diem_sau,ly_do,nguoi_thuc_hien_id)
            VALUES(@id,'DIEU_CHINH',5,5,'Lịch sử trước freeze',1)
            """, default, ("@id", customer));
        await AppendDisabledRule(db);
        var cart = Cart();
        Assert.Null(await cart.AddAsync(product));
        Assert.Null(await cart.SetCustomerAsync(customer));
        var checkout = new PosCheckoutService(db,
            new PostgreSqlPosCheckoutStore(db, Stock(db), new CashLedgerService(), NullLogger<PostgreSqlPosCheckoutStore>.Instance),
            NullLogger<PosCheckoutService>.Instance);
        var result = await checkout.CompleteAsync(20000, User(2, "TN"));
        Assert.True(result.Success, result.ErrorMessage);
        Assert.Equal(0, result.PointsEarned);
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == result.InvoiceId);
        Assert.Equal(0, invoice.DiemCong);
        Assert.Null(invoice.SoTienMotDiem);
        Assert.Equal(5, (await db.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == customer)).DiemHienCo);
        Assert.Single(await db.LichSuDiems.Where(l => l.KhachHangId == customer).ToListAsync());
        Assert.False(await db.LichSuDiems.AnyAsync(l => l.HoaDonId == invoice.Id));
        var report = await new CustomerReportsService(new PostgreSqlCustomerReportDataSource(db,
            new PromotionUsageStore(db)), TimeProvider.System).GetAsync("BC-10", new ReportQuery { Period = "today" }, default);
        Assert.Equal(0, report.Metrics.Single(m => m.Label == "Điểm đã cộng").Value);
        await new PosInvoiceCancellationService(db, Stock(db), TimeProvider.System, new CashLedgerService())
            .CancelAsync(invoice.Id, "Hủy hóa đơn không cộng điểm", User(1, "AD"));
        Assert.Equal(5, (await db.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == customer)).DiemHienCo);
        Assert.Single(await db.LichSuDiems.Where(l => l.KhachHangId == customer).ToListAsync());
        Assert.False(await db.LichSuDiems.AnyAsync(l => l.HoaDonId == invoice.Id));
    }

    [Fact]
    public async Task LoyaltyDisabled_NewInvoiceReturnDoesNotCreateRecoveryLedger()
    {
        await using var db = Db();
        await AppendDisabledRule(db);
        var invoiceId = await Sale();
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(0, invoice.DiemCong);
        Assert.Null(invoice.SoTienMotDiem);
        var product = await db.CtHoaDons.Where(l => l.HoaDonId == invoiceId).Select(l => l.SanPhamId).SingleAsync();
        var returns = new ReturnOrderService(db, Stock(db), new ReturnPointsGateway(), TimeProvider.System,
            new ReturnRefundService(new CashLedgerService()));
        var request = new ReturnOrderRequest { InvoiceId = invoiceId, CashConfirmed = true,
            Lines = [new() { ProductId = product, Quantity = 1, Reason = "LOI_SAN_PHAM", Condition = "Nguyên hộp", Handling = "NHAP_LAI" }] };
        request.ConfirmationToken = (await returns.PreviewAsync(request, User(2, "TN"))).ConfirmationToken;
        await returns.CreateAsync(request, User(2, "TN"));
        Assert.Equal(0, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        Assert.Empty(await db.LichSuDiems.ToListAsync());
        Assert.Equal(19, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LoyaltyDisabled_HistoricalInvoiceStillRecoversItsSnapshotPoints(bool cancel)
    {
        var invoiceId = await Sale();
        await using var db = Db();
        var before = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(4, before.DiemCong);
        await AppendDisabledRule(db);
        if (cancel)
        {
            var service = new PosInvoiceCancellationService(db, Stock(db), TimeProvider.System, new CashLedgerService());
            await service.CancelAsync(invoiceId, "Thu hồi lịch sử sau freeze", User(1, "AD"));
            await Assert.ThrowsAsync<LoiNghiepVu>(() => service.CancelAsync(invoiceId, "Không hủy hai lần", User(1, "AD")));
        }
        else
        {
            var product = await db.CtHoaDons.Where(l => l.HoaDonId == invoiceId).Select(l => l.SanPhamId).SingleAsync();
            var refunds = new ReturnRefundService(new CashLedgerService());
            var service = new ReturnOrderService(db, Stock(db), new ReturnPointsGateway(), TimeProvider.System, refunds);
            var request = new ReturnOrderRequest { InvoiceId = invoiceId, CashConfirmed = true,
                Lines = [new() { ProductId = product, Quantity = 1, Reason = "LOI_SAN_PHAM", Condition = "Nguyên hộp", Handling = "NHAP_LAI" }] };
            request.ConfirmationToken = (await service.PreviewAsync(request, User(2, "TN"))).ConfirmationToken;
            var returnId = await service.CreateAsync(request, User(2, "TN"));
            await using var retry = await db.Database.BeginTransactionAsync();
            await Assert.ThrowsAsync<LoiNghiepVu>(() => refunds.RefundAsync(db, returnId, 2));
            await retry.RollbackAsync();
        }
        var after = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(before.DiemCong, after.DiemCong);
        Assert.Equal(before.SoTienMotDiem, after.SoTienMotDiem);
        var events = await db.LichSuDiems.AsNoTracking().Where(l => l.HoaDonId == invoiceId).ToListAsync();
        Assert.Equal(2, events.Count);
        Assert.Single(events, l => l.Loai == "TICH_DIEM");
        Assert.Equal(cancel ? -4 : -2, Assert.Single(events, l => l.Loai.StartsWith("THU_HOI_")).SoDiem);
        Assert.Equal(cancel ? 0 : 2, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
    }

    [Fact]
    public async Task LoyaltyDisabled_FutureEnabledRuleIsNotEffectiveYet()
    {
        await using var db = Db();
        await AppendDisabledRule(db);
        await db.ChayAsync("""
            INSERT INTO quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu,nguoi_tao_id)
            VALUES(10000,TRUE,NOW()+INTERVAL '1 day',1)
            """, default);
        var invoiceId = await Sale();
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(0, invoice.DiemCong);
        Assert.Null(invoice.SoTienMotDiem);
        Assert.Empty(await db.LichSuDiems.ToListAsync());
        // Such a future rule can reactivate awards later: deployment must reject it, not silently delete it.
        Assert.True(await db.QuyTacTichDiems.AnyAsync(r => r.DangBat && r.HieuLucTu > DateTime.UtcNow));
    }

    private Task ExecuteFreezeTemplateAsync() => ExecuteFreezeTemplateAsAsync(null, null, true);

    private async Task ExecuteFreezeTemplateAsAsync(string? approvedCurrent, string? approvedSession, bool fillApproval)
    {
        var text = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "DeploymentReference", "loyalty-freeze-rollout-20261129.md"));
        var sql = System.Text.RegularExpressions.Regex.Match(text, "```sql\\s*(.*?)```",
            System.Text.RegularExpressions.RegexOptions.Singleline).Groups[1].Value;
        Assert.False(string.IsNullOrWhiteSpace(sql));
        if (fillApproval)
        {
            var login = new Npgsql.NpgsqlConnectionStringBuilder(_connection).Username!;
            approvedCurrent ??= login;
            approvedSession ??= login;
            Assert.Matches("^[a-z_][a-z0-9_]*$", approvedCurrent);
            Assert.Matches("^[a-z_][a-z0-9_]*$", approvedSession);
            sql = sql.Replace("__APPROVED_DEPLOYMENT_ROLE__", approvedCurrent, StringComparison.Ordinal)
                .Replace("__APPROVED_DEPLOYMENT_LOGIN__", approvedSession, StringComparison.Ordinal);
        }
        await using var connection = new Npgsql.NpgsqlConnection(_connection);
        await connection.OpenAsync();
        try
        {
            await using var command = new Npgsql.NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        catch
        {
            await using var rollback = new Npgsql.NpgsqlCommand("ROLLBACK", connection);
            await rollback.ExecuteNonQueryAsync();
            throw;
        }
    }

    [Fact]
    public async Task LoyaltyRolloutTemplate_AppendsDisabledRuleOnceWithoutRewritingHistory()
    {
        await using var db = Db();
        var before = await db.QuyTacTichDiems.AsNoTracking().SingleAsync();
        await ExecuteFreezeTemplateAsync();
        await ExecuteFreezeTemplateAsync();
        var rules = await db.QuyTacTichDiems.AsNoTracking().OrderBy(r => r.Id).ToListAsync();
        Assert.Equal(2, rules.Count);
        Assert.Equal(before.DangBat, rules[0].DangBat);
        Assert.Equal(before.HieuLucTu, rules[0].HieuLucTu);
        Assert.Equal(before.SoTienMotDiem, rules[0].SoTienMotDiem);
        Assert.False(rules[1].DangBat);
        Assert.Equal(before.SoTienMotDiem, rules[1].SoTienMotDiem);
        Assert.Equal(31, Convert.ToInt32(await db.DocMotGiaTriAsync(
            "SELECT count(*) FROM information_schema.tables WHERE table_schema='smartmart' AND table_type='BASE TABLE'", default)));
        Assert.Empty(await db.LichSuDiems.ToListAsync());
    }

    [Fact]
    public async Task LoyaltyRolloutTemplate_RejectsFutureRuleAndRollsBackWithoutAppending()
    {
        await using var db = Db();
        await db.ChayAsync("""
            INSERT INTO quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu)
            VALUES(10000,TRUE,NOW()+INTERVAL '1 day')
            """, default);
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(ExecuteFreezeTemplateAsync);
        Assert.Equal("P0001", error.SqlState);
        Assert.Equal(2, await db.QuyTacTichDiems.CountAsync());
        Assert.False(await db.QuyTacTichDiems.AnyAsync(r => !r.DangBat));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LoyaltyRolloutTemplate_RejectsEitherUnapprovedIdentityWithoutWrites(bool wrongCurrent)
    {
        var login = new Npgsql.NpgsqlConnectionStringBuilder(_connection).Username!;
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(() => ExecuteFreezeTemplateAsAsync(
            wrongCurrent ? "not_approved" : login, wrongCurrent ? login : "not_approved", true));
        Assert.Equal("P0001", error.SqlState);
        await using var db = Db();
        Assert.True((await db.QuyTacTichDiems.AsNoTracking().SingleAsync()).DangBat);
        Assert.Empty(await db.LichSuDiems.ToListAsync());
    }

    [Fact]
    public async Task LoyaltyRolloutTemplate_RejectsUnfilledApprovalPlaceholders()
    {
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(() => ExecuteFreezeTemplateAsAsync(null, null, false));
        Assert.Equal("P0001", error.SqlState);
        await using var db = Db();
        Assert.True((await db.QuyTacTichDiems.AsNoTracking().SingleAsync()).DangBat);
    }

    [Fact]
    public async Task LoyaltyRolloutTemplate_PostconditionFailureRollsBackAppendedRule()
    {
        await using var db = Db();
        // Fault injection exists only in this disposable database; never a production trigger.
        await db.ChayAsync("""
            CREATE FUNCTION smartmart.test_force_enabled_rule() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN NEW.dang_bat := TRUE; RETURN NEW; END $$;
            CREATE TRIGGER test_force_enabled_rule BEFORE INSERT ON smartmart.quy_tac_tich_diem
            FOR EACH ROW EXECUTE FUNCTION smartmart.test_force_enabled_rule();
            """, default);
        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(ExecuteFreezeTemplateAsync);
        Assert.Equal("P0001", error.SqlState);
        // Proves the automatic pre-COMMIT assertion aborted the INSERT rather than committing an enabled rule.
        Assert.True((await db.QuyTacTichDiems.AsNoTracking().SingleAsync()).DangBat);
        Assert.False(await db.QuyTacTichDiems.AnyAsync(r => !r.DangBat));
        Assert.Empty(await db.LichSuDiems.ToListAsync());
    }

    [Fact]
    public async Task Customers_FrozenAdjustmentAndAnonymizationPreserveHistoricalPointLedger()
    {
        await using var db = Db();
        var customers = new CustomerService(db);
        var id = await customers.SaveAsync(null, new() { Name = "Khách lịch sử", Phone = "0901222333" }, 1, default);
        // Owner-only fixture setup represents history written before the freeze.
        await db.ChayAsync("""
            UPDATE khach_hang SET diem_hien_co=5 WHERE id=@id;
            INSERT INTO lich_su_diem(khach_hang_id,loai,so_diem,diem_sau,ly_do,nguoi_thuc_hien_id)
            VALUES(@id,'DIEU_CHINH',5,5,'Lịch sử trước khóa',1)
            """, default, ("@id", id));
        var before = await db.LichSuDiems.AsNoTracking().Where(l => l.KhachHangId == id)
            .Select(l => new { l.Id, l.Loai, l.SoDiem, l.DiemSau, l.LyDo, l.NguoiThucHienId, l.ThoiDiem })
            .SingleAsync();
        var denied = await Assert.ThrowsAsync<LoiNghiepVu>(() => customers.AdjustAsync(id,
            new() { Points = 5, Reason = "Không được ghi" }, 1, default));
        Assert.Equal(403, denied.MaHttp);
        var history = await customers.HistoryAsync(id, true, default);
        Assert.Equal(5, history.Customer.Points);
        Assert.Single(history.Points);
        await customers.DeleteAsync(id, default);
        var hidden = await db.KhachHangs.AsNoTracking().SingleAsync(k => k.Id == id);
        Assert.Equal("DA_AN", hidden.TrangThai);
        Assert.Null(hidden.HoTen);
        Assert.Null(hidden.SoDienThoai);
        Assert.Null(hidden.Email);
        Assert.Equal(5, hidden.DiemHienCo);
        Assert.Equal(before, await db.LichSuDiems.AsNoTracking().Where(l => l.KhachHangId == id)
            .Select(l => new { l.Id, l.Loai, l.SoDiem, l.DiemSau, l.LyDo, l.NguoiThucHienId, l.ThoiDiem })
            .SingleAsync());
    }
}
