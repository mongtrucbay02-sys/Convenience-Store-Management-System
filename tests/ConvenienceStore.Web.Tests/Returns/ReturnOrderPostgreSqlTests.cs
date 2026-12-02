
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using ConvenienceStore.Web.Data;
using ConvenienceStore.Web.Modules.Returns.Models;
using ConvenienceStore.Web.Modules.Returns.Services;
using ConvenienceStore.Web.Modules.Reports.Models;
using ConvenienceStore.Web.Modules.Reports.Services;
using ConvenienceStore.Web.Modules.Inventory.Models;
using ConvenienceStore.Web.Shared.Data;
using ConvenienceStore.Web.Shared.Errors;
using ConvenienceStore.Web.Tests.Inventory;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ConvenienceStore.Web.Tests.Returns;

[Collection(CsdlKhoCollection.Ten)]
public sealed class ReturnOrderPostgreSqlTests(CsdlKhoFixture fixture)
{
    /// <summary>
    /// Gateway giả lập KH-06 chưa được tích hợp.
    /// Chỉ sử dụng trong kiểm thử.
    /// </summary>
    private sealed class PendingKh06ReturnPointsGateway
        : IReturnPointsGateway
    {
        public Task<int> RecoverAsync(
            CuaHangDbContext db,
            long invoiceId,
            long returnId,
            long cashierId,
            long refund,
            CancellationToken ct)
        {
            return Task.FromException<int>(
                new LoiNghiepVu(
                    "CHUA_TICH_HOP_KH06",
                    409,
                    "Chưa tích hợp KH-06 nên không thể thu hồi điểm."
                )
            );
        }
    }

    private static readonly DateTimeOffset Now =
        new(2026, 11, 5, 15, 0, 0, TimeSpan.FromHours(7));

    private readonly TimeProvider clock =
        new InvoiceLookupServiceTests.FixedTime(Now);

    private System.Security.Claims.ClaimsPrincipal User =>
        InvoiceLookupServiceTests.Cashier(
            id: fixture.TaiKhoanThuNganId.ToString());

    private ReturnOrderService Service(
        CuaHangDbContext db,
        IReturnPointsGateway? gateway = null) =>
        new(
            db,
            BoTroGoiDichVuKho.TaoDichVu(db),
            gateway ?? new PendingKh06ReturnPointsGateway(),
            clock);

    private async Task<long> Insert(
        string sql,
        params (string, object?)[] args) =>
        Convert.ToInt64(
            await fixture.DocMotGiaTriAsync(sql, args));

    private sealed record Seed(
        long Invoice,
        int Product,
        long Price,
        int Quantity,
        int? Customer);

    private async Task<Seed> Setup(
        long price = 25000,
        int quantity = 10,
        int age = 1,
        bool forbidden = false,
        int points = 0,
        bool withStock = true,
        long discount = 0)
    {
        int product = withStock
            ? await new BoTroGoiDichVuKho(fixture)
                .TaoSanPhamCoTonAsync("DT02", 2, 5000)
            : await new DuLieuTestKho(fixture)
                .TaoSanPhamAsync("DT02");

        if (forbidden)
        {
            int category = (int)await Insert(
                "INSERT INTO danh_muc (ten,khong_doi_tra) " +
                "VALUES (@n,TRUE) RETURNING id;",
                ("@n", "DT02" + Guid.NewGuid().ToString("N")));

            await fixture.ChayAsync(
                "UPDATE san_pham SET danh_muc_id=@dm WHERE id=@p",
                ("@dm", category),
                ("@p", product));
        }

        await fixture.ChayAsync(
            "INSERT INTO chinh_sach_doi_tra " +
            "(hieu_luc_tu,nguong_tien_can_duyet,so_ngay_doi_tra) " +
            "VALUES (@now,500000,7)",
            ("@now", Now.DateTime.AddHours(-1)));

        int? customer = null;

        if (points > 0)
        {
            customer = (int)await Insert(
                "INSERT INTO khach_hang " +
                "(ho_ten,so_dien_thoai,diem_hien_co,nguoi_tao_id) " +
                "VALUES ('Khách DT02',@phone,@d,@tn) RETURNING id;" +
                "",
                ("@phone", "0" + Random.Shared.Next(100000000, 999999999)),
                ("@d", points),
                ("@tn", fixture.TaiKhoanThuNganId));
        }

        long cart = await Insert(
            "INSERT INTO gio_hang " +
            "(thu_ngan_id,trang_thai,hoan_tat_luc,khach_hang_id) " +
            "VALUES (@tn,'DA_HOAN_TAT',@time,@kh) RETURNING id;" +
            "",
            ("@tn", fixture.TaiKhoanThuNganId),
            ("@time", Now.DateTime.AddDays(-age)),
            ("@kh", customer));

        long invoice = await Insert(
            """
            INSERT INTO hoa_don (
                ma_hoa_don,
                gio_hang_id,
                thu_ngan_id,
                khach_hang_id,
                thanh_toan_luc,
                tong_tien_hang,
                tong_giam,
                tong_thanh_toan,
                tien_khach_dua,
                tien_thua,
                diem_cong,
                so_tien_mot_diem
            )
            VALUES (
                @ma,@g,@tn,@kh,@time,
                @subtotal,@giam,@total,@total,0,@d,@rate
            ) RETURNING id;
            """,
            ("@ma", "HD" + Guid.NewGuid().ToString("N")[..12]),
            ("@g", cart),
            ("@tn", fixture.TaiKhoanThuNganId),
            ("@kh", customer),
            ("@time", Now.DateTime.AddDays(-age)),
            ("@subtotal", price * quantity),
            ("@giam", discount * quantity),
            ("@total", (price - discount) * quantity),
            ("@d", points),
            ("@rate", points > 0
                ? (price - discount) * quantity / points
                : null));

        long? promo = null;

        if (discount > 0)
        {
            promo = await Insert(
                """
                INSERT INTO chuong_trinh_khuyen_mai (
                    ma,ten,loai_giam,gia_tri,
                    bat_dau_luc,ket_thuc_luc,nguoi_tao_id
                )
                VALUES (
                    @ma,'KM snapshot','SO_TIEN',@d,
                    '2026-01-01','2026-01-02',@ad
                ) RETURNING id;
                """,
                ("@ma", "KM" + Guid.NewGuid().ToString("N")[..12]),
                ("@d", discount),
                ("@ad", fixture.TaiKhoanAdminId));
        }

        await fixture.ChayAsync(
            """
            INSERT INTO ct_hoa_don (
                hoa_don_id,
                san_pham_id,
                ten_san_pham,
                don_vi_tinh,
                so_luong,
                don_gia,
                gia_von,
                giam_don_vi,
                khuyen_mai_id
            )
            VALUES (
                @hd,@p,'Sản phẩm DT02','Hộp',
                @sl,@gia,8000,@giam,@km
            )
            """,
            ("@hd", invoice),
            ("@p", product),
            ("@sl", quantity),
            ("@gia", price),
            ("@giam", discount),
            ("@km", promo));

        // Mỗi test bắt đầu với số dư quỹ đủ lớn.
        // Test E1 sẽ chủ động đặt số dư quỹ về 0.
        await fixture.ChayAsync(
            "UPDATE quy_tien_mat SET so_du=10000000 WHERE id=1");

        return new(invoice, product, price, quantity, customer);
    }

    private static ReturnOrderRequest Request(
        Seed seed,
        int quantity = 1,
        string handling = "NHAP_LAI") =>
        new()
        {
            InvoiceId = seed.Invoice,
            CashConfirmed = true,
            Lines =
            [
                new()
                {
                    ProductId = seed.Product,
                    Quantity = quantity,
                    Reason = "KHONG_DUNG_NHU_CAU",
                    Condition = "Còn nguyên bao bì",
                    Handling = handling
                }
            ]
        };

    private async Task<long> Create(
        ReturnOrderService service,
        ReturnOrderRequest request)
    {
        request.ConfirmationToken =
            (await service.PreviewAsync(request, User))
            .ConfirmationToken;

        return await service.CreateAsync(request, User);
    }

    private async Task<long> CountSlips(long invoice) =>
        Convert.ToInt64(
            await fixture.DocMotGiaTriAsync(
                "SELECT COUNT(*) FROM phieu_doi_tra " +
                "WHERE hoa_don_goc_id=@hd",
                ("@hd", invoice)));

    [Fact]
    public async Task MemberReturns_UpdateBalanceAndRecordEachRecovery()
    {
        var seed = await Setup(points: 5);
        await using var db = fixture.TaoDbContext();
        var service = Service(db, new ReturnPointsGateway());

        foreach (int expectedBalance in new[] { 4, 3 })
        {
            long id = await Create(service, Request(seed, 2));
            Assert.Equal(1, (await service.ReceiptAsync(id, User)).PointsRecovered);
            Assert.Equal(expectedBalance, Convert.ToInt32(await fixture.DocMotGiaTriAsync(
                "SELECT diem_hien_co FROM khach_hang WHERE id=@id", ("@id", seed.Customer))));
            Assert.Equal(-1, Convert.ToInt32(await fixture.DocMotGiaTriAsync("""
                SELECT so_diem FROM lich_su_diem
                WHERE phieu_doi_tra_id=@id AND loai='THU_HOI_TRA_HANG'
                """, ("@id", id))));
        }
    }

    [Fact]
    public async Task CompletesRefund_RestocksAtOriginalCost_AndPrintsImmutableSnapshot()
    {
        var seed = await Setup();

        await using var db = fixture.TaoDbContext();
        var service = Service(db);

        long id = await Create(service, Request(seed));
        var receipt = await service.ReceiptAsync(id, User);

        Assert.Equal("HOAN_TAT", receipt.Status);
        Assert.Equal(25000, receipt.Refund);
        Assert.StartsWith("TH-20261105-", receipt.Code);

        Assert.Equal(8000, Assert.Single(receipt.Lines).Cost);
        var stock =
            await new DuLieuTestKho(fixture).DocTonKhoAsync(seed.Product);

        Assert.Equal(3, stock!.SoLuongTon);
        Assert.Equal(6000m, stock.GiaVonBinhQuan);

        Assert.Equal(
            1,
            await new DuLieuTestKho(fixture)
                .DemTheKhoAsync(seed.Product, "TRA_HANG"));

        Assert.Equal(0m, Assert.Single(receipt.Lines).ScrapValue);
        Assert.Equal(0, receipt.PointsRecovered);
    }

    [Fact]
    public async Task RefundUsesSavedDiscountEvenWhenPromotionExpired()
    {
        var seed = await Setup(discount: 1000);

        await using var db = fixture.TaoDbContext();
        var service = Service(db);

        long id = await Create(
            service,
            Request(seed, 2, "HUY"));

        Assert.Equal(
            48000,
            (await service.ReceiptAsync(id, User)).Refund);
    }

    [Fact]
    public async Task DestroyedReturn_DoesNotIncreaseStock_AndCannotOverRefund()
    {
        var seed = await Setup();
        await using var db = fixture.TaoDbContext();
        var service = Service(db);

        long id = await Create(service, Request(seed, 2, "HUY"));
        var receipt = await service.ReceiptAsync(id, User);

        Assert.Equal(50000, receipt.Refund);
        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);
        Assert.Equal(
            0,
            await new DuLieuTestKho(fixture)
                .DemTheKhoAsync(seed.Product, "TRA_HANG"));
        Assert.Equal(16000m, Assert.Single(receipt.Lines).ScrapValue);

        var scrapValue = await fixture.DocMotGiaTriAsync("""
            SELECT gia_tri_huy
            FROM ct_phieu_doi_tra
            WHERE phieu_doi_tra_id = @id AND san_pham_id = @sp
            """, ("@id", id), ("@sp", seed.Product));

        Assert.Equal(16000m, Convert.ToDecimal(scrapValue));
    }

    [Fact]
    public async Task DiscontinuedProduct_CanStillBeRestocked_E1()
    {
        var seed = await Setup();

        await fixture.ChayAsync(
            "UPDATE san_pham SET trang_thai='NGUNG_KINH_DOANH' WHERE id=@id",
            ("@id", seed.Product));

        await using var db = fixture.TaoDbContext();
        var service = Service(db);

        var form = await service.FormAsync(seed.Invoice, User);
        Assert.True(Assert.Single(form.Lines).Discontinued);

        var request = Request(seed, 1, "NHAP_LAI");
        var preview = await service.PreviewAsync(request, User);
        Assert.True(Assert.Single(preview.Lines).Discontinued);
        Assert.False(preview.NeedsApproval);

        request.ConfirmationToken = preview.ConfirmationToken;
        var returnId = await service.CreateAsync(request, User);
        var receipt = await service.ReceiptAsync(returnId, User);

        Assert.Equal("HOAN_TAT", receipt.Status);
        Assert.True(Assert.Single(receipt.Lines).Discontinued);
        Assert.Equal(
            3,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);
        Assert.Equal(
            1,
            await new DuLieuTestKho(fixture)
                .DemTheKhoAsync(seed.Product, "TRA_HANG"));
    }

    [Theory]
    [InlineData(8, false, 25000)]
    [InlineData(1, true, 25000)]
    [InlineData(1, false, 500100)]
    public async Task ExceptionsAndOverThreshold_BlockCreationWithoutEffects(
        int age,
        bool forbidden,
        long price)
    {
        var seed = await Setup(
            price: price,
            age: age,
            forbidden: forbidden,
            points: 5);

        await fixture.ChayAsync(
            """
            INSERT INTO lich_su_diem (
                khach_hang_id, loai, so_diem, diem_sau, hoa_don_id, nguoi_thuc_hien_id)
            VALUES (@kh, 'TICH_DIEM', 5, 5, @hd, @tn)
            """,
            ("@kh", seed.Customer), ("@hd", seed.Invoice), ("@tn", fixture.TaiKhoanThuNganId));

        var before = await ReadBlockedReturnSnapshot(seed);
        await using var db = fixture.TaoDbContext();
        var service = Service(db, new ReturnPointsGateway());

        var request = Request(seed);
        var preview = await service.PreviewAsync(request, User);
        Assert.True(preview.NeedsApproval);
        request.ConfirmationToken = preview.ConfirmationToken;

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => service.CreateAsync(request, User));

        Assert.Equal(422, error.MaHttp);
        Assert.Equal("DOI_TRA_NGOAI_LE_TAM_NGUNG", error.Ma);
        Assert.Contains("luồng duyệt đã tạm ngừng", error.Message);
        Assert.Equal(0, await CountSlips(seed.Invoice));
        Assert.Equal(before, await ReadBlockedReturnSnapshot(seed));

        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);

        Assert.Equal(
            0,
            await new DuLieuTestKho(fixture)
                .DemTheKhoAsync(seed.Product, "TRA_HANG"));
    }

    private async Task<string?> ReadBlockedReturnSnapshot(Seed seed) =>
        (string?)await fixture.DocMotGiaTriAsync(
            """
            SELECT jsonb_build_object(
                'counter', (SELECT jsonb_agg(to_jsonb(c) ORDER BY c.ky)
                            FROM bo_dem_chung_tu c WHERE c.tien_to = 'TH'),
                'fund', (SELECT to_jsonb(q) FROM quy_tien_mat q WHERE q.id = 1),
                'cash', (SELECT jsonb_agg(to_jsonb(g) ORDER BY g.id)
                         FROM giao_dich_tien_mat g WHERE g.loai = 'CHI_HOAN_TRA'),
                'points', (SELECT diem_hien_co FROM khach_hang WHERE id = @kh),
                'pointLedger', (SELECT jsonb_agg(to_jsonb(l) ORDER BY l.id)
                                FROM lich_su_diem l WHERE l.khach_hang_id = @kh)
            )::text
            """,
            ("@kh", seed.Customer));

    [Fact]
    public async Task ExactlyThresholdAndLastCalendarDay_CompleteWithoutApproval()
    {
        var seed = await Setup(price: 500000, age: 7);

        await using var db = fixture.TaoDbContext();

        long id = await Create(
            Service(db),
            Request(seed));

        Assert.Equal(
            "HOAN_TAT",
            (await Service(db).ReceiptAsync(id, User)).Status);
    }

    [Fact]
    public async Task PendingReservesQuantity_RejectedReleasesIt_WithoutRestocking()
    {
        var seed = await Setup(age: 8);

        await using var db = fixture.TaoDbContext();
        var service = Service(db);

        // Seed a historical pending slip without reopening the disabled creation flow.
        long id = await Insert(
            """
            INSERT INTO phieu_doi_tra (
                ma_phieu, loai, hoa_don_goc_id, chinh_sach_id, trang_thai,
                can_duyet_qua_han, gia_tri_hang_tra, tien_hoan, thu_ngan_id, ngay_lap)
            VALUES (
                @ma, 'TRA_HANG', @hd, (SELECT MAX(id) FROM chinh_sach_doi_tra),
                'CHO_DUYET', TRUE, @tien, @tien, @tn, @now)
            RETURNING id;
            """,
            ("@ma", "TH" + Guid.NewGuid().ToString("N")[..12]),
            ("@hd", seed.Invoice),
            ("@tien", 8 * seed.Price),
            ("@tn", fixture.TaiKhoanThuNganId),
            ("@now", Now.DateTime));
        await fixture.ChayAsync(
            """
            INSERT INTO ct_phieu_doi_tra (
                phieu_doi_tra_id, san_pham_id, hoa_don_id, so_luong,
                don_gia_thuc_tra, ly_do, cach_xu_ly, ngoai_le, gia_von)
            VALUES (@id, @sp, @hd, 8, @gia, 'HET_HAN', 'NHAP_LAI', TRUE, 8000);
            """,
            ("@id", id),
            ("@sp", seed.Product),
            ("@hd", seed.Invoice),
            ("@gia", seed.Price));

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => service.PreviewAsync(Request(seed, 3), User));

        Assert.Equal(422, error.MaHttp);

        // DT-06 is external; simulate its rejected state.
        await fixture.ChayAsync(
            "UPDATE phieu_doi_tra SET trang_thai='BI_TU_CHOI'," +
            "nguoi_duyet_id=@ad,duyet_luc=@now WHERE id=@id",
            ("@ad", fixture.TaiKhoanAdminId),
            ("@now", Now.DateTime),
            ("@id", id));

        Assert.Equal(
            "BI_TU_CHOI",
            (await service.ReceiptAsync(id, User)).Status);

        Assert.NotNull(
            await service.PreviewAsync(Request(seed, 10), User));

        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);
    }

    [Theory]
    [InlineData("reason")]
    [InlineData("quantity")]
    [InlineData("condition")]
    [InlineData("handling")]
    [InlineData("other-note")]
    [InlineData("duplicate")]
    public async Task InvalidLinesAreRejectedWithoutWrites(string invalid)
    {
        var seed = await Setup();
        var request = Request(seed);

        switch (invalid)
        {
            case "reason":
                request.Lines[0].Reason = "";
                break;

            case "quantity":
                request.Lines[0].Quantity = 11;
                break;

            case "condition":
                request.Lines[0].Condition = "";
                break;

            case "handling":
                request.Lines[0].Handling = "INVALID";
                break;

            case "other-note":
                request.Lines[0].Reason = "KHAC";
                break;

            case "duplicate":
                request.Lines.Add(request.Lines[0]);
                break;
        }

        await using var db = fixture.TaoDbContext();

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => Service(db).PreviewAsync(request, User));

        Assert.Equal(422, error.MaHttp);
        Assert.Equal(0, await CountSlips(seed.Invoice));
    }

    [Fact]
    public async Task CancelledInvoiceIsRejected()
    {
        var seed = await Setup();

        await fixture.ChayAsync(
            "UPDATE hoa_don SET trang_thai='DA_HUY'," +
            "nguoi_huy_id=@ad,huy_luc=@now,ly_do_huy='Test' WHERE id=@id",
            ("@ad", fixture.TaiKhoanAdminId),
            ("@now", Now.DateTime),
            ("@id", seed.Invoice));

        await using var db = fixture.TaoDbContext();

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => Service(db).FormAsync(seed.Invoice, User));

        Assert.Equal(409, error.MaHttp);
    }

    [Fact]
    public async Task StaleConfirmationAndDoubleSubmitCannotCreateDuplicateReturn()
    {
        var seed = await Setup();

        await using var db = fixture.TaoDbContext();
        var service = Service(db);
        var request = Request(seed, 7);

        await Create(service, request);

        await Assert.ThrowsAsync<LoiNghiepVu>(
            () => service.CreateAsync(request, User));

        Assert.Equal(1, await CountSlips(seed.Invoice));
    }

    [Fact]
    public async Task ConcurrentReturnsCannotExceedPurchasedQuantity()
    {
        var seed = await Setup();

        var a = Request(seed, 7);
        var b = Request(seed, 7);

        await using var dba = fixture.TaoDbContext();
        await using var dbb = fixture.TaoDbContext();

        var sa = Service(dba);
        var sb = Service(dbb);

        a.ConfirmationToken =
            (await sa.PreviewAsync(a, User)).ConfirmationToken;

        b.ConfirmationToken =
            (await sb.PreviewAsync(b, User)).ConfirmationToken;

        async Task<bool> Try(
            ReturnOrderService service,
            ReturnOrderRequest request)
        {
            try
            {
                await service.CreateAsync(request, User);
                return true;
            }
            catch (LoiNghiepVu)
            {
                return false;
            }
        }

        var results = await Task.WhenAll(
            Try(sa, a),
            Try(sb, b));

        Assert.Single(results, x => x);
        Assert.Equal(1, await CountSlips(seed.Invoice));
    }

    [Fact]
    public async Task MissingKh06BlocksMemberCompletionWithoutPartialRefundOrStock()
    {
        var seed = await Setup(points: 5);

        await using var db = fixture.TaoDbContext();
        var service = Service(db);
        var request = Request(seed);

        var preview = await service.PreviewAsync(request, User);

        Assert.True(preview.RequiresPointsRecovery);

        request.ConfirmationToken = preview.ConfirmationToken;

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => service.CreateAsync(request, User));

        Assert.Equal("CHUA_TICH_HOP_KH06", error.Ma);

        Assert.Equal(0, await CountSlips(seed.Invoice));

        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);
    }

    private sealed class ThrowingPoints : IReturnPointsGateway
    {
        public Task<int> RecoverAsync(
            CuaHangDbContext db,
            long invoice,
            long slip,
            long actor,
            long refund,
            CancellationToken ct)
        {
            throw new InvalidOperationException("KH06 failed");
        }
    }

    [Fact]
    public async Task PointsFailureAfterRestockRollsBackSlipAndStockTogether()
    {
        var seed = await Setup(points: 5);
        await using var reportsDb = fixture.TaoDbContext();
        var reports = new OperationalReportsService(new PostgreSqlTransactionalReportsDataSource(reportsDb), clock);
        var query = new ReportQuery { Period = "custom", From = DateOnly.FromDateTime(Now.Date.AddDays(-2)),
            To = DateOnly.FromDateTime(Now.Date), ProductId = seed.Product };
        var before = await reports.GetGrossProfitAsync(query, default);

        await using var db = fixture.TaoDbContext();

        var service = Service(db, new ThrowingPoints());
        var request = Request(seed);

        request.ConfirmationToken =
            (await service.PreviewAsync(request, User)).ConfirmationToken;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateAsync(request, User));

        Assert.Equal(0, await CountSlips(seed.Invoice));

        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);

        Assert.Equal(
            0,
            await new DuLieuTestKho(fixture)
                .DemTheKhoAsync(seed.Product, "TRA_HANG"));
        var after = await reports.GetGrossProfitAsync(query, default);
        foreach (var metric in new[] { "Doanh thu thuần", "Giá vốn hàng bán", "Lợi nhuận gộp" })
            Assert.Equal(before.Metrics.Single(x => x.Label == metric).Value, after.Metrics.Single(x => x.Label == metric).Value);
        Assert.Equal(seed.Price * seed.Quantity, after.Metrics.Single(x => x.Label == "Doanh thu thuần").Value);
        Assert.Equal(5, await reportsDb.KhachHangs.Where(x => x.Id == seed.Customer).Select(x => x.DiemHienCo).SingleAsync());
    }

    [Fact]
    public async Task MissingStockRollsBackWholeReturn()
    {
        var seed = await Setup(withStock: false);

        await using var db = fixture.TaoDbContext();

        var service = Service(db);
        var request = Request(seed);

        request.ConfirmationToken =
            (await service.PreviewAsync(request, User)).ConfirmationToken;

        await Assert.ThrowsAnyAsync<LoiNghiepVu>(
            () => service.CreateAsync(request, User));

        Assert.Equal(0, await CountSlips(seed.Invoice));
    }

    [Fact]
    public async Task CompletedDetailsCannotBeEditedOrDeleted()
    {
        var seed = await Setup();

        await using var db = fixture.TaoDbContext();

        long id = await Create(
            Service(db),
            Request(seed));

        await Assert.ThrowsAnyAsync<DbException>(
            () => fixture.ChayAsync(
                "UPDATE ct_phieu_doi_tra SET so_luong=2 " +
                "WHERE phieu_doi_tra_id=@id",
                ("@id", id)));

        await Assert.ThrowsAnyAsync<DbException>(
            () => fixture.ChayAsync(
                "DELETE FROM ct_phieu_doi_tra " +
                "WHERE phieu_doi_tra_id=@id",
                ("@id", id)));
    }

    [Theory]
    [InlineData("AD")]
    [InlineData("NK")]
    public async Task OnlyCashierCanCreate(string role)
    {
        await using var db = fixture.TaoDbContext();

        var user = InvoiceLookupServiceTests.Cashier(role);

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => Service(db).PreviewAsync(new(), user));

        Assert.Equal(403, error.MaHttp);
    }

    // DT-04: Kiểm tra hoàn tiền mặt và giảm số dư quỹ.
    [Fact]
    public async Task CompletedReturn_RecordsOneCashOutMovementAndReducesFund()
    {
        var seed = await Setup();

        await using var db = fixture.TaoDbContext();

        var service = Service(db);

        long before = Convert.ToInt64(
            await fixture.DocMotGiaTriAsync(
                "SELECT so_du FROM quy_tien_mat WHERE id=1"));

        long id = await Create(
            service,
            Request(seed, 2));

        long after = Convert.ToInt64(
            await fixture.DocMotGiaTriAsync(
                "SELECT so_du FROM quy_tien_mat WHERE id=1"));

        Assert.Equal(before - 50000, after);

        Assert.Equal(
            1,
            Convert.ToInt32(
                await fixture.DocMotGiaTriAsync(
                    "SELECT COUNT(*) FROM giao_dich_tien_mat " +
                    "WHERE phieu_doi_tra_id=@id AND loai='CHI_HOAN_TRA'",
                    ("@id", id))));
    }

    // DT-04: Không đủ tiền mặt thì phải rollback toàn bộ giao dịch.
    [Fact]
    public async Task InsufficientCashFund_E1_RollsBackReturnAndStock()
    {
        var seed = await Setup();
        int cashOutBefore = Convert.ToInt32(
            await fixture.DocMotGiaTriAsync(
                "SELECT COUNT(*) FROM giao_dich_tien_mat " +
                "WHERE loai='CHI_HOAN_TRA'"));

        await fixture.ChayAsync(
            "UPDATE quy_tien_mat SET so_du=0 WHERE id=1");

        await using var db = fixture.TaoDbContext();

        var service = Service(db);
        var request = Request(seed);

        request.ConfirmationToken =
            (await service.PreviewAsync(request, User)).ConfirmationToken;

        var error = await Assert.ThrowsAsync<LoiNghiepVu>(
            () => service.CreateAsync(request, User));

        Assert.Equal("QUY_TIEN_MAT_KHONG_DU", error.Ma);

        Assert.Equal(0, await CountSlips(seed.Invoice));

        Assert.Equal(
            2,
            (await new DuLieuTestKho(fixture)
                .DocTonKhoAsync(seed.Product))!.SoLuongTon);

        Assert.Equal(
            cashOutBefore,
            Convert.ToInt32(
                await fixture.DocMotGiaTriAsync(
                    "SELECT COUNT(*) FROM giao_dich_tien_mat " +
                    "WHERE loai='CHI_HOAN_TRA'")));
    }
}
