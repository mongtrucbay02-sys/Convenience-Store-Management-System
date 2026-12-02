using System.Text.Json;
using ConvenienceStore.Web.Modules.Auth.Services;
using ConvenienceStore.Web.Modules.Customers.Models;
using ConvenienceStore.Web.Modules.Customers.Services;
using ConvenienceStore.Web.Modules.Purchasing.Controllers;
using ConvenienceStore.Web.Modules.Purchasing.Models;
using ConvenienceStore.Web.Modules.Purchasing.Services;
using ConvenienceStore.Web.Modules.Promotions.Models;
using ConvenienceStore.Web.Modules.Promotions.Services;
using ConvenienceStore.Web.Modules.Returns.Models;
using ConvenienceStore.Web.Modules.Returns.Services;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// #69/#112/#114/#193/#254. Dedicated CI matrix only; the inherited fixture creates and
// drops its own loopback PG17 database. No connection to the shared Supabase.
public sealed partial class PostgreSqlRuntimeTests
{
    private sealed record FrontendFixture(int ProductId, long CustomerId, long PurchaseId, int StockAfterPurchase);

    [Fact]
    [Trait("Category", "FrontendE2E")]
    public async Task TrangFrontend_ResponsiveRolesPosAndPrint_InRequestedRealBrowser()
    {
        var requested = Environment.GetEnvironmentVariable("UI_TEST_BROWSER");
        Assert.True(requested is "chrome" or "msedge" or "firefox", "UI_TEST_BROWSER must select an installed real browser; no fallback.");
        var fixture = await SeedFrontendAsync();
        var address = await StartWeb();
        var evidence = Path.Combine(Environment.GetEnvironmentVariable("GITHUB_WORKSPACE") ?? Directory.GetCurrentDirectory(),
            "artifacts", "trang-frontend");
        Directory.CreateDirectory(evidence);
        var observations = new List<object>();
        var errors = new List<string>();
        using var playwright = await Playwright.CreateAsync();
        var browserType = requested == "firefox" ? playwright.Firefox : playwright.Chromium;
        await using var browser = await browserType.LaunchAsync(new()
        {
            Headless = true,
            Channel = requested == "firefox" ? null : requested,
            Args = requested == "firefox" ? [] : ["--no-sandbox"]
        });
        await using var context = await browser.NewContextAsync(new()
        {
            BaseURL = address.ToString(), Locale = "vi-VN", TimezoneId = "Asia/Ho_Chi_Minh",
            ViewportSize = new() { Width = 1366, Height = 900 }
        });
        await context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
        var page = await context.NewPageAsync();
        page.PageError += (_, error) => errors.Add(error);
        var status = "FAILED";
        try
        {
            await LoginFrontendAsync(page, "pg_cashier");
            await page.GotoAsync("/Pos");
            Assert.Equal(0, await page.Locator(".sidebar a[href*='/Reports/Reports']").CountAsync());
            Assert.Equal(1, await page.Locator(".sidebar a[href='/Pos']").CountAsync());
            var forbidden = await context.APIRequest.GetAsync("/api/reports/revenue");
            Assert.Equal(403, forbidden.Status);
            observations.Add(new { check = "cashier_menu_and_server_permission", status = "PASS" });
            Assert.True(await page.Locator("button.pos-flow-primary[disabled]").IsDisabledAsync());
            Assert.Equal(0, await page.Locator("a.pos-flow-primary[href*='Checkout']").CountAsync());
            observations.Add(new { check = "empty_cart_checkout_disabled", status = "PASS" });

            // One real sale through rendered forms; screenshots retain the actual
            // cart, checkout, cash and completed-order UI, not a reconstructed mock.
            await page.Locator($".pos-product form:has(input[name='productId'][value='{fixture.ProductId}']) button[type=submit]").ClickAsync();
            await page.WaitForURLAsync("**/Pos");
            foreach (var (name, path) in new[] { ("pos-cart", "/Pos"), ("pos-checkout", "/Pos/Checkout"), ("pos-cash", "/Pos/Cash") })
                await ObserveFrontendAsync(page, name, path, evidence, observations);
            await page.Locator("#cashReceived").FillAsync("100000");
            await page.Locator("#confirmCashButton").ClickAsync();
            await page.Locator("#completeOrderButton").ClickAsync();
            await page.WaitForURLAsync("**/Pos/Receipt*");
            var receiptPath = new Uri(page.Url).PathAndQuery;
            Assert.True(await page.Locator("#printPrompt").IsVisibleAsync());
            await CaptureFrontendAsync(page, "pos-completion-prompt", receiptPath, evidence, observations);
            await PrintFrontendAsync(page, "pos-k80", ".receipt-paper", 80, requested!, evidence, observations);
            await page.Locator("#printNo").ClickAsync();
            Assert.False(await page.Locator("#printPrompt").IsVisibleAsync());
            Assert.Contains("Đã chọn không in", await page.Locator("#printStatus").InnerTextAsync());
            await ObserveFrontendAsync(page, "pos-receipt", receiptPath, evidence, observations);

            long invoiceId;
            string invoiceCode;
            await using (var db = Db())
            {
                var invoice = Assert.Single(await db.HoaDons.AsNoTracking().ToListAsync());
                invoiceId = invoice.Id;
                invoiceCode = invoice.MaHoaDon;
                Assert.Equal(20000, invoice.TongThanhToan);
                Assert.Equal(fixture.StockAfterPurchase - 1, (await db.TonKhos.SingleAsync(x => x.SanPhamId == fixture.ProductId)).SoLuongTon);
                Assert.Equal(1020000, (await db.QuyTienMats.SingleAsync()).SoDu);
            }
            observations.Add(new { check = "checkout_database_reconciliation", invoiceId, total = 20000, status = "PASS" });
            await CheckFrontendCutControlsAsync(page, fixture.ProductId, invoiceId, invoiceCode, evidence, observations);

            // Produce DT-02 through the production service; the browser checks the
            // saved receipt/read-only reprint. This is not a DT-02 entry-form E2E.
            long returnId;
            await using (var db = Db())
            {
                var returns = new ReturnOrderService(db, Stock(db), new ReturnPointsGateway(), TimeProvider.System,
                    new ReturnRefundService(new CashLedgerService()));
                var request = new ReturnOrderRequest { InvoiceId = invoiceId, CashConfirmed = true,
                    Lines = [new() { ProductId = fixture.ProductId, Quantity = 1, Reason = "LOI_SAN_PHAM", Condition = "Nguyên hộp — dữ liệu mô phỏng UI", Handling = "NHAP_LAI" }] };
                request.ConfirmationToken = (await returns.PreviewAsync(request, User(2, "TN"))).ConfirmationToken;
                returnId = await returns.CreateAsync(request, User(2, "TN"));
            }
            await ObserveFrontendAsync(page, "return-list", "/Returns/Slips", evidence, observations);
            await ObserveFrontendAsync(page, "return-print", $"/Returns/Slips/{returnId}/Print", evidence, observations);
            await PrintFrontendAsync(page, "return-k80", ".return-receipt", 80, requested!, evidence, observations);

            await context.ClearCookiesAsync();
            await LoginFrontendAsync(page, "pg_admin");
            await page.GotoAsync("/Kho");
            Assert.Equal(0, await page.Locator(".sidebar a[href='/Pos']").CountAsync());
            Assert.True(await page.Locator(".sidebar a[href*='/Reports/Reports']").CountAsync() >= 10);
            var pages = new[]
            {
                ("inventory", "/Kho"), ("stock-alerts", "/Kho/CanhBao"),
                ("stock-history", $"/Kho/{fixture.ProductId}/TheKho"), ("stock-thresholds", "/Kho/Nguong"),
                ("report-dashboard", "/Reports/Reports/Dashboard"), ("report-inventory", "/Reports/Reports/Inventory"),
                ("report-revenue", "/Reports/Reports/Revenue"), ("report-customers", "/Reports/Reports/Customers"),
                ("customers", "/Customers"), ("customer-history", $"/Customers/History/{fixture.CustomerId}"),
                ("promotions", "/Promotions/Promotions"), ("return-list-admin", "/Returns/Slips"),
                ("purchase", $"/NhapHang/{fixture.PurchaseId}"), ("invoice-reprint", $"/Invoices/{invoiceId}")
            };
            foreach (var (name, path) in pages)
            {
                await ObserveFrontendAsync(page, name, path, evidence, observations);
                if (name == "customer-history")
                {
                    Assert.Equal(0, await page.Locator("form[action*='/Customers/Adjust'], input[name='Points']").CountAsync());
                    Assert.Contains("Điều chỉnh điểm thủ công đang tạm khóa", await page.Locator("main").InnerTextAsync());
                    Assert.Equal(2, await page.Locator("main table").CountAsync());
                    Assert.True(await page.GetByRole(AriaRole.Heading, new() { Name = "Lịch sử mua hàng", Exact = true }).IsVisibleAsync());
                    Assert.True(await page.GetByRole(AriaRole.Heading, new() { Name = "Biến động điểm", Exact = true }).IsVisibleAsync());
                    observations.Add(new { check = "kh08_adjust_ui_hidden_history_tables_preserved", backend_enforcement = "PENDING PR305", status = "PASS" });
                }
            }
            // Admin cancellation UI is intentionally present on screen and must
            // disappear in print without hiding the saved invoice itself.
            await PrintFrontendAsync(page, "invoice-reprint-k80", ".receipt-paper", 80, requested!, evidence, observations);
            await page.GotoAsync($"/NhapHang/{fixture.PurchaseId}");
            await PrintFrontendAsync(page, "purchase-a4", ".purchase-receipt", 210, requested!, evidence, observations);
            await CheckFrontendNavigationAsync(page, evidence, observations);
            await CheckFrontendConfirmationAsync(page, fixture.ProductId, evidence, observations);

            await context.ClearCookiesAsync();
            await LoginFrontendAsync(page, "pg_warehouse");
            await ObserveFrontendAsync(page, "warehouse-inventory", "/Kho", evidence, observations);
            Assert.Equal(0, await page.Locator(".sidebar a[href*='/Reports/Reports'], .sidebar a[href='/Pos'], .sidebar a[href='/Customers']").CountAsync());
            var warehouseReports = await context.APIRequest.GetAsync("/api/reports/revenue");
            Assert.Equal(403, warehouseReports.Status);
            observations.Add(new { check = "warehouse_menu_and_server_permission", status = "PASS" });
            await using (var db = Db())
            {
                Assert.Equal(fixture.StockAfterPurchase, (await db.TonKhos.SingleAsync(x => x.SanPhamId == fixture.ProductId)).SoLuongTon);
                Assert.Equal(99, (await db.TonKhos.SingleAsync(x => x.SanPhamId == fixture.ProductId)).NguongToiThieu);
                Assert.Equal(1000000, (await db.QuyTienMats.SingleAsync()).SoDu);
                Assert.Single(await db.HoaDons.ToListAsync());
                Assert.Single(await db.PhieuDoiTras.ToListAsync());
            }
            Assert.Empty(errors);
            status = "PASS";
        }
        catch
        {
            try { await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, "failure.png"), FullPage = true }); }
            catch { /* Keep the original assertion. */ }
            throw;
        }
        finally
        {
            await context.Tracing.StopAsync(new() { Path = Path.Combine(evidence, "frontend-trace.zip") });
            var report = new { schema_version = 1, status, browser = requested, browser_version = browser.Version,
                checked_at = DateTimeOffset.UtcNow, viewports = new[] { 360, 768, 1366, 1920 },
                scope = "Synthetic isolated PG17; actual app pages and browser print media. No physical printer, native print-dialog or release approval.",
                not_verified = new[] { "Native print dialog and K80/A4 hardware", "Expiry alerts: current model has no expiry data", "CUT UI hidden; direct-route/backend enforcement pending PR305/307", "Human mockup/handoff/reviewer acceptance" },
                observations, javascript_errors = errors };
            await File.WriteAllTextAsync(Path.Combine(evidence, "frontend-observations.json"),
                JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
        }
    }

    private async Task<FrontendFixture> SeedFrontendAsync()
    {
        var product = await Product(stock: 12);
        await using var db = Db();
        await db.ChayAsync("""
            UPDATE san_pham SET ten_san_pham='Sữa tươi UI nguyên chất không đường — hộp giấy kiểm tra tiếng Việt và tên sản phẩm dài' WHERE id=@id;
            UPDATE ton_kho SET nguong_toi_thieu=20 WHERE san_pham_id=@id;
            INSERT INTO tai_khoan(id,ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
              VALUES (3,'pg_warehouse',@hash,'Nhân viên kho mô phỏng',3,FALSE);
            """, default, ("@id", product), ("@hash", KhoiTaoAdminDauTien.BoBamMatKhau.HashPassword(new object(), Password)));
        var supplier = await db.InsertIdAsync("INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES('NCC-UI','Nhà cung cấp mô phỏng — kiểm tra tên dài và bố cục phiếu nhập nhiều trang','0900000123')", default);
        var lines = new List<PurchaseLineInput> { new(product, 2, 5000) };
        for (var i = 2; i <= 35; i++)
        {
            var id = await db.InsertIdAsync("INSERT INTO san_pham(ma,ten_san_pham,danh_muc_id,don_vi_tinh,nguoi_tao_id) VALUES(@code,@name,1,'Hộp',1)",
                default, ("@code", $"UI-{i:D3}"), ("@name", $"UI-{i:D3} Sản phẩm mô phỏng tiếng Việt có tên dài để kiểm tra xuống dòng trong bản in phiếu nhập"));
            await db.ChayAsync("INSERT INTO ton_kho(san_pham_id,so_luong_ton,gia_von_binh_quan) VALUES(@id,5,5000); INSERT INTO lich_su_gia(san_pham_id,gia_ban,hieu_luc_tu,nguoi_tao_id) VALUES(@id,20000,NOW()-INTERVAL '1 day',1);", default, ("@id", id));
            lines.Add(new(id, 2, 5000));
        }
        var purchasing = new PurchaseReceiptService(db, Stock(db), TimeProvider.System);
        var receipt = await purchasing.CreateAsync(new() { SupplierId = supplier, SupplierDocument = "UI-SYNTHETIC-35-LINES", Lines = lines }, 1, default);
        await purchasing.ConfirmAsync(receipt, 1, default);
        var customer = await new CustomerService(db).SaveAsync(null,
            new CustomerInput { Name = "Khách hàng mô phỏng giao diện tiếng Việt", Phone = "0900000456" }, 1, default);
        var now = DateTimeOffset.UtcNow;
        await new PostgreSqlPromotionDataSource(db, Http(1, "AD")).CreateAsync(new(0, "", "Chương trình UI mô phỏng — kiểm tra tên dài trên thiết bị 360 px", null,
            DiscountType.FixedAmount, 1000, null, [new(product, "PG01", "Sữa tươi UI")], now.AddDays(1), now.AddDays(2), false, PromotionStatus.Draft, 0), default);
        return new(product, customer, receipt, 14);
    }

    private static async Task LoginFrontendAsync(IPage page, string username)
    {
        await page.GotoAsync("/login.html");
        await page.Locator("#username").FillAsync(username);
        await page.Locator("#password").FillAsync(Password);
        await page.Locator("#loginForm button[type=submit]").ClickAsync();
        await page.WaitForURLAsync("**/Home/Workspace");
    }

    private static async Task ObserveFrontendAsync(IPage page, string name, string path, string evidence, List<object> observations)
    {
        var response = await page.GotoAsync(path);
        Assert.NotNull(response);
        Assert.Equal(200, response!.Status);
        var actualPath = new Uri(page.Url).AbsolutePath.TrimEnd('/');
        var expectedPath = new Uri(new Uri(page.Url), path).AbsolutePath.TrimEnd('/');
        Assert.Equal(expectedPath.ToLowerInvariant(), actualPath.ToLowerInvariant());
        Assert.True(await page.Locator("main").CountAsync() > 0, name + " must render actual content");
        if (name is "inventory" or "stock-alerts" or "report-inventory" or "purchase" or "invoice-reprint")
            Assert.Contains("Sữa tươi UI", await page.Locator("main").InnerTextAsync());
        await CaptureFrontendAsync(page, name, path, evidence, observations);
    }

    private static async Task CaptureFrontendAsync(IPage page, string name, string path, string evidence, List<object> observations)
    {
        foreach (var width in new[] { 360, 768, 1366, 1920 })
        {
            await page.SetViewportSizeAsync(width, 900);
            await page.EvaluateAsync("() => document.fonts.ready");
            var metrics = await page.EvaluateAsync<JsonElement>("""
                () => {
                  const root = document.documentElement;
                  const overflow = [...document.querySelectorAll('main *')].filter(e => {
                    const r = e.getBoundingClientRect();
                    return r.width > 0 && r.right > innerWidth + 1 && !e.closest('.table-responsive,[data-ui-table],.sm-chart-scroll,.ret-table-wrap');
                  }).slice(0,8).map(e => ({tag:e.tagName,cls:e.className,width:e.getBoundingClientRect().width}));
                  return {viewport:innerWidth, document:root.scrollWidth, client:root.clientWidth, overflow};
                }
                """);
            observations.Add(new { page = name, path, width, layout = metrics });
            Assert.True(metrics.GetProperty("document").GetInt32() <= width + 1, name + " overflows at " + width + ": " + metrics);
            Assert.Equal(0, metrics.GetProperty("overflow").GetArrayLength());
            await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, $"{name}-{width}.png"), FullPage = true });
            if (width is 360 or 1366)
                await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, $"{name}-{width}-viewport.png"), FullPage = false });
        }
    }

    private static async Task PrintFrontendAsync(IPage page, string name, string selector, int paperMm, string browser,
        string evidence, List<object> observations)
    {
        await page.EmulateMediaAsync(new() { Media = Media.Print });
        try
        {
            var paper = page.Locator(selector).First;
            Assert.True(await paper.IsVisibleAsync(), name + " document is hidden in print");
            var box = await paper.BoundingBoxAsync();
            Assert.NotNull(box);
            var maxPixels = paperMm * 96f / 25.4f;
            Assert.InRange(box!.Width, paperMm == 80 ? 250f : 500f, maxPixels + 2);
            Assert.False(await page.Locator(".sidebar").IsVisibleAsync());
            foreach (var control in await page.Locator("button, input, select, textarea").AllAsync())
                Assert.False(await control.IsVisibleAsync(), name + " prints a screen-only control");
            await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, name + "-print.png"), FullPage = true });
            if (browser != "firefox")
                await page.PdfAsync(new() { Path = Path.Combine(evidence, name + ".pdf"), PreferCSSPageSize = true, PrintBackground = true });
            observations.Add(new { check = "print_media", name, paper_mm = paperMm, rendered_width_px = box.Width,
                pdf_export = browser != "firefox", native_dialog = "NOT VERIFIED", physical_printer = "NOT VERIFIED", status = "PASS" });
        }
        finally { await page.EmulateMediaAsync(new() { Media = Media.Screen }); }
    }

    private static async Task CheckFrontendNavigationAsync(IPage page, string evidence, List<object> observations)
    {
        await page.GotoAsync("/Kho");
        await page.SetViewportSizeAsync(360, 900);
        var toggle = page.Locator("#sm-menu-toggle");
        Assert.True(await toggle.IsVisibleAsync());
        await toggle.ClickAsync();
        Assert.Equal("true", await toggle.GetAttributeAsync("aria-expanded"));
        Assert.True(await page.Locator("#sm-sidebar-content").IsVisibleAsync());
        await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, "mobile-menu-open-360.png"), FullPage = true });
        await page.Locator("#sm-sidebar-content a").First.FocusAsync();
        await page.Keyboard.PressAsync("Escape");
        Assert.Equal("false", await toggle.GetAttributeAsync("aria-expanded"));
        var region = page.Locator("[data-ui-table]").First;
        Assert.Equal("0", await region.GetAttributeAsync("tabindex"));
        Assert.False(string.IsNullOrWhiteSpace(await region.GetAttributeAsync("aria-label")));
        await region.FocusAsync();
        var dimensions = await region.EvaluateAsync<JsonElement>("e => ({client:e.clientWidth,scroll:e.scrollWidth})");
        Assert.True(dimensions.GetProperty("scroll").GetInt32() > dimensions.GetProperty("client").GetInt32());
        await region.PressAsync("ArrowRight");
        await page.WaitForFunctionAsync("() => document.querySelector('[data-ui-table]').scrollLeft > 0");
        observations.Add(new { check = "mobile_menu_escape_and_keyboard_table_scroll", status = "PASS" });
    }

    private async Task CheckFrontendCutControlsAsync(IPage page, long productId, long invoiceId, string invoiceCode,
        string evidence, List<object> observations)
    {
        var lookup = "/Returns?ma=" + Uri.EscapeDataString(invoiceCode);
        var formPath = $"/Returns/New?invoiceId={invoiceId}";
        await ObserveFrontendAsync(page, "return-lookup-eligible", lookup, evidence, observations);
        Assert.Contains(invoiceCode, await page.Locator(".ret-invoice").InnerTextAsync());
        Assert.Equal(1, await page.Locator("a[href^='/Returns/New']").CountAsync());
        Assert.Equal(0, await page.Locator("a[href*='/Returns/Exchange']").CountAsync());
        await ObserveFrontendAsync(page, "return-new", formPath, evidence, observations);
        Assert.Equal(0, await page.Locator("a[href*='/Returns/Exchange']").CountAsync());
        await SubmitReturnPreviewFrontendAsync(page);
        var create = page.Locator("form[action='/Returns/Create']");
        Assert.Equal(1, await create.CountAsync());
        Assert.NotNull(await create.Locator("input[name='Request.CashConfirmed']").GetAttributeAsync("required"));
        Assert.False(string.IsNullOrWhiteSpace(await create.Locator("input[name='Request.ConfirmationToken']").InputValueAsync()));
        await CaptureFrontendAsync(page, "return-preview-normal", "/Returns/Preview", evidence, observations);
        observations.Add(new { check = "dt03_navigation_hidden_normal_dt02_confirmation_preserved", status = "PASS" });

        // Change only the isolated fixture's policy to exercise the unavailable
        // UI. No return is submitted and the policy is restored before DT-02.
        await using (var db = Db())
            await db.ChayAsync("UPDATE danh_muc SET khong_doi_tra=TRUE WHERE id=(SELECT danh_muc_id FROM san_pham WHERE id=@id)", default, ("@id", productId));
        try
        {
            await ObserveFrontendAsync(page, "return-lookup-exception", lookup, evidence, observations);
            Assert.Equal(0, await page.Locator("a[href^='/Returns/New'], a[href*='/Returns/Exchange']").CountAsync());
            Assert.Contains("Ngoại lệ — không thể trả", await page.Locator(".ret-invoice").InnerTextAsync());
            await page.GotoAsync(formPath);
            await SubmitReturnPreviewFrontendAsync(page);
            Assert.Equal(0, await page.Locator("form[action='/Returns/Create'], input[name='Request.ConfirmationToken']").CountAsync());
            Assert.Contains("Không thể lập phiếu cho giao dịch này vì luồng duyệt ngoại lệ đã tạm ngừng", await page.Locator("main").InnerTextAsync());
            Assert.True(await page.GetByRole(AriaRole.Link, new() { Name = "Quay lại chọn hàng", Exact = true }).IsVisibleAsync());
            await CaptureFrontendAsync(page, "return-preview-unavailable", "/Returns/Preview", evidence, observations);
            await using var db = Db();
            Assert.Empty(await db.PhieuDoiTras.ToListAsync());
            Assert.Equal(1020000, (await db.QuyTienMats.SingleAsync()).SoDu);
            observations.Add(new { check = "dt06_exception_ui_has_no_submit_no_return_or_cash_mutation", backend_enforcement = "PENDING PR307", status = "PASS" });
        }
        finally
        {
            await using var db = Db();
            await db.ChayAsync("UPDATE danh_muc SET khong_doi_tra=FALSE WHERE id=(SELECT danh_muc_id FROM san_pham WHERE id=@id)", default, ("@id", productId));
        }
    }

    private static async Task SubmitReturnPreviewFrontendAsync(IPage page)
    {
        await page.Locator("input[name='Request.Lines[0].Quantity']").FillAsync("1");
        await page.Locator("select[name='Request.Lines[0].Reason']").SelectOptionAsync("LOI_SAN_PHAM");
        await page.Locator("input[name='Request.Lines[0].Condition']").FillAsync("Nguyên hộp — dữ liệu mô phỏng UI");
        var response = await page.RunAndWaitForResponseAsync(
            async () => await page.Locator("form[action='/Returns/Preview'] button[type=submit]").ClickAsync(),
            r => new Uri(r.Url).AbsolutePath == "/Returns/Preview" && r.Request.Method == "POST");
        Assert.Equal(200, response.Status);
        await page.GetByRole(AriaRole.Heading, new() { Name = "Xác nhận trả hàng", Exact = true }).WaitForAsync();
        Assert.Equal("/Returns/Preview", new Uri(page.Url).AbsolutePath);
    }

    private async Task CheckFrontendConfirmationAsync(IPage page, long productId, string evidence, List<object> observations)
    {
        await page.GotoAsync("/Kho/Nguong");
        await page.SetViewportSizeAsync(360, 900);
        await page.Locator("select[name='productIds']").SelectOptionAsync(productId.ToString());
        await page.Locator("input[name='threshold']").FillAsync("99");
        var submit = page.Locator("form[data-confirm] button[type=submit]");
        await submit.ClickAsync();
        var dialog = page.Locator("#sm-confirm-dialog");
        Assert.True(await dialog.IsVisibleAsync());
        await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, "confirmation-360.png"), FullPage = true });
        await dialog.Locator("button[value=cancel]").ClickAsync();
        Assert.False(await dialog.IsVisibleAsync());
        await submit.ClickAsync();
        await page.Keyboard.PressAsync("Escape");
        Assert.False(await dialog.IsVisibleAsync());
        await page.WaitForFunctionAsync("() => document.activeElement === document.querySelector('form[data-confirm] button[type=submit]')");
        await using (var db = Db())
            Assert.Equal(20, (await db.TonKhos.SingleAsync(x => x.SanPhamId == productId)).NguongToiThieu);
        observations.Add(new { check = "confirmation_cancel_escape_focus_no_mutation", status = "PASS" });
        await submit.ClickAsync();
        await dialog.Locator("button[value=confirm]").ClickAsync();
        await page.Locator("[data-ui-notice='success']").WaitForAsync();
        Assert.Contains("1 sản phẩm", await page.Locator("[data-ui-notice='success']").InnerTextAsync());
        await using (var db = Db())
        {
            Assert.Equal(99, (await db.TonKhos.SingleAsync(x => x.SanPhamId == productId)).NguongToiThieu);
            Assert.Equal(1, await db.TonKhos.CountAsync(x => x.NguongToiThieu == 99));
        }
        observations.Add(new { check = "confirmation_accept_real_antiforgery_post_selected_product_only", status = "PASS" });
    }
}
