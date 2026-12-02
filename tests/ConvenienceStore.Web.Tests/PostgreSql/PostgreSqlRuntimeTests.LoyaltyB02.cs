using ConvenienceStore.Web.Modules.Returns.Models;
using ConvenienceStore.Web.Modules.Returns.Services;
using ConvenienceStore.Web.Modules.Pos.Services;
using ConvenienceStore.Web.Shared.Data;
using ConvenienceStore.Web.Shared.Errors;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

public sealed partial class PostgreSqlRuntimeTests
{
    [Theory]
    [InlineData("empty", 0)]
    [InlineData("future-true", 0)]
    [InlineData("future-false", 0)]
    [InlineData("effective-false", 0)]
    [InlineData("historical-true", 4)]
    public async Task LoyaltyB02_CheckoutUsesOnlyAnExplicitEffectiveRule(string state, int expectedPoints)
    {
        await using var db = Db();
        // Only the isolated fixture is cleared. No production deletion or history rewrite.
        await db.ChayAsync("DELETE FROM quy_tac_tich_diem", default);
        if (state != "empty")
            await db.ChayAsync("""
                INSERT INTO quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu)
                VALUES(10000,@enabled,NOW()+(@days * INTERVAL '1 day'))
                """, default, ("@enabled", state.EndsWith("true", StringComparison.Ordinal)),
                ("@days", state.StartsWith("future", StringComparison.Ordinal) ? 1 : -1));
        var invoiceId = await Sale();
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(expectedPoints, invoice.DiemCong);
        Assert.Equal(expectedPoints == 0 ? (long?)null : 10000L, invoice.SoTienMotDiem);
        Assert.Equal(expectedPoints, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        var events = await db.LichSuDiems.AsNoTracking().ToListAsync();
        Assert.Equal(expectedPoints == 0 ? 0 : 1, events.Count);
        if (expectedPoints > 0)
        {
            Assert.Equal("TICH_DIEM", events[0].Loai);
            Assert.Equal(expectedPoints, events[0].SoDiem);
            Assert.Equal(invoiceId, events[0].HoaDonId);
        }
        Assert.Equal(18, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(1040000, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
    }

    private Task RunFreezeReferenceSeedAsync(ConvenienceStore.Web.Data.CuaHangDbContext db) =>
        db.ChayAsync(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "DeploymentReference", "seed_postgresql_reference.sql")), default);

    [Fact]
    public async Task LoyaltyB02_FreshReferenceSeedIsDisabledAndRepeatDoesNotDuplicateOrAward()
    {
        await using var db = Db();
        await db.ChayAsync("DELETE FROM quy_tac_tich_diem", default);
        await RunFreezeReferenceSeedAsync(db);
        var first = await db.QuyTacTichDiems.AsNoTracking().SingleAsync();
        Assert.False(first.DangBat);
        await RunFreezeReferenceSeedAsync(db);
        var repeated = await db.QuyTacTichDiems.AsNoTracking().SingleAsync();
        Assert.Equal(first.Id, repeated.Id);
        Assert.Equal(first.HieuLucTu, repeated.HieuLucTu);
        Assert.False(repeated.DangBat);
        var invoiceId = await Sale();
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(0, invoice.DiemCong);
        Assert.Null(invoice.SoTienMotDiem);
        Assert.Empty(await db.LichSuDiems.ToListAsync());
        Assert.Equal(0, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LoyaltyB02_ReferenceSeedPreservesExistingRulesAndHistoricalSnapshots(bool frozen)
    {
        var invoiceId = await Sale();
        await using var db = Db();
        if (frozen) await AppendDisabledRule(db);
        var rulesBefore = await db.QuyTacTichDiems.AsNoTracking().OrderBy(r => r.Id)
            .Select(r => new { r.Id, r.SoTienMotDiem, r.DangBat, r.HieuLucTu }).ToListAsync();
        var ledgerBefore = await db.LichSuDiems.AsNoTracking().Select(l => new { l.Id, l.SoDiem, l.DiemSau, l.HoaDonId }).ToListAsync();
        await RunFreezeReferenceSeedAsync(db);
        await RunFreezeReferenceSeedAsync(db);
        Assert.Equal(rulesBefore, await db.QuyTacTichDiems.AsNoTracking().OrderBy(r => r.Id)
            .Select(r => new { r.Id, r.SoTienMotDiem, r.DangBat, r.HieuLucTu }).ToListAsync());
        Assert.Equal(ledgerBefore, await db.LichSuDiems.AsNoTracking()
            .Select(l => new { l.Id, l.SoDiem, l.DiemSau, l.HoaDonId }).ToListAsync());
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(4, invoice.DiemCong);
        Assert.Equal(10000, invoice.SoTienMotDiem);
        Assert.Equal(4, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
    }

    private async Task<long> ReturnOneFrozenHistoricalItemAsync(long invoiceId)
    {
        await using var db = Db();
        var productId = await db.CtHoaDons.Where(l => l.HoaDonId == invoiceId).Select(l => l.SanPhamId).SingleAsync();
        var service = new ReturnOrderService(db, Stock(db), new ReturnPointsGateway(), TimeProvider.System,
            new ReturnRefundService(new CashLedgerService()));
        var request = new ReturnOrderRequest { InvoiceId = invoiceId, CashConfirmed = true,
            Lines = [new() { ProductId = productId, Quantity = 1, Reason = "LOI_SAN_PHAM", Condition = "Nguyên hộp", Handling = "NHAP_LAI" }] };
        request.ConfirmationToken = (await service.PreviewAsync(request, User(2, "TN"))).ConfirmationToken;
        return await service.CreateAsync(request, User(2, "TN"));
    }

    [Theory]
    [InlineData(true, 4)]
    [InlineData(true, 1)]
    [InlineData(true, 0)]
    [InlineData(false, 4)]
    [InlineData(false, 1)]
    [InlineData(false, 0)]
    public async Task LoyaltyB02_HistoricalRecoveryCapsAtBalanceAndPreservesInvoice(bool cancel, int balance)
    {
        var invoiceId = await Sale();
        await using var db = Db();
        await AppendDisabledRule(db);
        // Model a balance already consumed before freeze; production history is never edited.
        await db.ChayAsync("UPDATE khach_hang SET diem_hien_co=@balance", default, ("@balance", balance));
        var recovered = Math.Min(balance, cancel ? 4 : 2);
        if (cancel)
        {
            var service = new PosInvoiceCancellationService(db, Stock(db), TimeProvider.System, new CashLedgerService());
            await service.CancelAsync(invoiceId, "Kiểm tra thu hồi lịch sử", User(1, "AD"));
            await Assert.ThrowsAsync<LoiNghiepVu>(() => service.CancelAsync(invoiceId, "Retry", User(1, "AD")));
            var refund = await db.HoanTienHoaDons.AsNoTracking().SingleAsync();
            Assert.Equal(recovered, refund.DiemDaThuHoi);
            Assert.Equal(4 - recovered, refund.DiemChuaThuHoi);
        }
        else
        {
            var returnId = await ReturnOneFrozenHistoricalItemAsync(invoiceId);
            var slip = await db.PhieuDoiTras.AsNoTracking().SingleAsync(p => p.Id == returnId);
            Assert.Equal(recovered, slip.DiemThuHoi);
            await using var tx = await db.Database.BeginTransactionAsync();
            await Assert.ThrowsAsync<LoiNghiepVu>(() => new ReturnRefundService(new CashLedgerService()).RefundAsync(db, returnId, 2));
            await tx.RollbackAsync();
        }
        var invoice = await db.HoaDons.AsNoTracking().SingleAsync(h => h.Id == invoiceId);
        Assert.Equal(4, invoice.DiemCong);
        Assert.Equal(10000, invoice.SoTienMotDiem);
        Assert.Equal(balance - recovered, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        var events = await db.LichSuDiems.AsNoTracking().Where(l => l.HoaDonId == invoiceId).ToListAsync();
        Assert.Single(events, l => l.Loai == "TICH_DIEM");
        Assert.Equal(recovered > 0 ? 1 : 0, events.Count(l => l.Loai.StartsWith("THU_HOI_")));
        Assert.Equal(-recovered, events.Where(l => l.Loai.StartsWith("THU_HOI_")).Sum(l => l.SoDiem));
    }

    [Fact]
    public async Task LoyaltyB02_TwoPartialReturnsRecoverOriginalPointsOnlyOnceInTotal()
    {
        var invoiceId = await Sale();
        await using var db = Db();
        await AppendDisabledRule(db);
        await ReturnOneFrozenHistoricalItemAsync(invoiceId);
        await ReturnOneFrozenHistoricalItemAsync(invoiceId);
        Assert.Equal(4, await db.PhieuDoiTras.SumAsync(p => p.DiemThuHoi));
        Assert.Equal(0, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        Assert.Equal(2, await db.LichSuDiems.CountAsync(l => l.Loai == "THU_HOI_TRA_HANG"));
        Assert.Equal(-4, await db.LichSuDiems.Where(l => l.Loai == "THU_HOI_TRA_HANG").SumAsync(l => l.SoDiem));
        Assert.Equal(20, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(1000000, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
        Assert.Equal(4, (await db.HoaDons.AsNoTracking().SingleAsync()).DiemCong);
    }

    [Fact]
    public async Task LoyaltyB02_ConcurrentCancellationRecoversOnce()
    {
        var invoiceId = await Sale();
        await using var db = Db();
        await AppendDisabledRule(db);
        async Task<bool> Cancel()
        {
            await using var context = Db();
            try
            {
                await new PosInvoiceCancellationService(context, Stock(context), TimeProvider.System, new CashLedgerService())
                    .CancelAsync(invoiceId, "Hủy đồng thời sau freeze", User(1, "AD"));
                return true;
            }
            catch (LoiNghiepVu) { return false; }
        }
        var results = await Task.WhenAll(Cancel(), Cancel());
        Assert.Single(results, r => r);
        Assert.Single(await db.HoanTienHoaDons.ToListAsync());
        Assert.Equal(1, await db.LichSuDiems.CountAsync(l => l.Loai == "THU_HOI_HUY_HOA_DON"));
        Assert.Equal(0, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        Assert.Equal(20, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(1000000, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task LoyaltyB02_RecoveryFailureRollsBackPointsStockCashAndDocuments(bool cancel)
    {
        var invoiceId = await Sale();
        await using var db = Db();
        await AppendDisabledRule(db);
        // Fault occurs after stock/points work. Trigger is confined to the disposable fixture.
        await db.ChayAsync("""
            CREATE FUNCTION smartmart.test_reject_recovery_cash() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN RAISE EXCEPTION 'B02 test cash failure'; END $$;
            CREATE TRIGGER test_reject_recovery_cash BEFORE INSERT ON smartmart.giao_dich_tien_mat
            FOR EACH ROW EXECUTE FUNCTION smartmart.test_reject_recovery_cash();
            """, default);
        var error = cancel
            ? await Assert.ThrowsAnyAsync<Exception>(() => new PosInvoiceCancellationService(db, Stock(db), TimeProvider.System, new CashLedgerService())
                .CancelAsync(invoiceId, "Rollback sau freeze", User(1, "AD")))
            : await Assert.ThrowsAnyAsync<Exception>(() => ReturnOneFrozenHistoricalItemAsync(invoiceId));
        Assert.Contains("B02 test cash failure", error.ToString());
        Assert.Equal("DA_THANH_TOAN", (await db.HoaDons.AsNoTracking().SingleAsync()).TrangThai);
        Assert.Equal(4, (await db.KhachHangs.AsNoTracking().SingleAsync()).DiemHienCo);
        Assert.Single(await db.LichSuDiems.ToListAsync());
        Assert.Empty(await db.PhieuDoiTras.ToListAsync());
        Assert.Empty(await db.HoanTienHoaDons.ToListAsync());
        Assert.Equal(18, (await db.TonKhos.AsNoTracking().SingleAsync()).SoLuongTon);
        Assert.Equal(1040000, (await db.QuyTienMats.AsNoTracking().SingleAsync()).SoDu);
        Assert.Single(await db.GiaoDichTienMats.ToListAsync());
    }
}
