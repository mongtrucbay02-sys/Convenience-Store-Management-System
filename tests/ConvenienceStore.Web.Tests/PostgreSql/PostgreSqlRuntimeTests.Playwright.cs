using System.Net;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// Issue #244 / NFR-TC: real browser channels, isolated loopback PG17.
// Run only from the dedicated qa-browser-e2e workflow, never shared Supabase.
public sealed partial class PostgreSqlRuntimeTests
{
    [Theory]
    [InlineData("chromium")]
    [InlineData("chrome")]
    [InlineData("msedge")]
    [InlineData("firefox")]
    [Trait("Category", "BrowserE2E")]
    public async Task PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation(string browserTarget)
    {
        var product = await Product(stock: 20);
        var address = await StartWeb();
        var evidence = Path.Combine(Environment.GetEnvironmentVariable("GITHUB_WORKSPACE") ?? Directory.GetCurrentDirectory(), "artifacts", "browser-e2e");
        Directory.CreateDirectory(evidence);
        using var playwright = await Playwright.CreateAsync();
        var browserType = browserTarget == "firefox" ? playwright.Firefox : playwright.Chromium;
        // An explicit local Chromium binary supports offline developer smoke checks.
        // Never use it for branded Chrome/Edge/Firefox acceptance or as an automatic fallback.
        var localChromium = browserTarget == "chromium"
            ? Environment.GetEnvironmentVariable("QA_CHROMIUM_EXECUTABLE") : null;
        await using var browser = await browserType.LaunchAsync(new()
        {
            Headless = true,
            Channel = browserTarget is "chrome" or "msedge" ? browserTarget : null,
            ExecutablePath = string.IsNullOrWhiteSpace(localChromium) ? null : localChromium,
            Args = browserTarget == "firefox" ? [] : ["--no-sandbox"]
        });
        await using var context = await browser.NewContextAsync(new()
        {
            BaseURL = address.ToString(),
            ViewportSize = new() { Width = 1366, Height = 900 }
        });
        await context.Tracing.StartAsync(new()
        {
            Screenshots = true, Snapshots = true, Sources = true
        });
        var page = await context.NewPageAsync();
        var viewportResults = new List<object>();
        var completed = false;
        try
        {
            // Authenticate through the actual browser form; no injected authentication cookie.
            await page.GotoAsync("/login.html");
            await page.Locator("#username").FillAsync("pg_cashier");
            await page.Locator("#password").FillAsync(Password);
            await page.Locator("#loginForm button[type=submit]").ClickAsync();
            await page.WaitForURLAsync("**/Home/Workspace");
            // NFR-TC-01: check the retained POS surface at the SRS width boundaries
            // and the proposed desktop optimization width. This is not whole-app UAT.
            foreach (var width in new[] { 360, 1366, 1920 })
            {
                await page.SetViewportSizeAsync(width, 900);
                await page.GotoAsync("/Pos");
                var documentWidth = await page.EvaluateAsync<int>("document.documentElement.scrollWidth");
                var viewportWidth = await page.EvaluateAsync<int>("document.documentElement.clientWidth");
                var add = page.Locator(".pos-product form[action*='/Pos/Add'] button[type=submit]").First;
                await add.ScrollIntoViewIfNeededAsync();
                var bounds = await add.BoundingBoxAsync();
                viewportResults.Add(new { width, viewportWidth, documentWidth,
                    addVisible = await add.IsVisibleAsync(), button = bounds });
                await page.ScreenshotAsync(new()
                {
                    Path = Path.Combine(evidence, $"{browserTarget}-pos-{width}.png"), FullPage = true
                });
                Assert.True(documentWidth <= viewportWidth + 1,
                    $"POS page overflows the {width}px viewport: document={documentWidth}, viewport={viewportWidth}.");
                Assert.True(await add.IsVisibleAsync(), "The product action must remain usable.");
                Assert.NotNull(bounds);
                Assert.True(bounds!.X >= -1 && bounds.X + bounds.Width <= viewportWidth + 1,
                    $"POS add action is clipped horizontally at {width}px.");
            }
            await page.SetViewportSizeAsync(1366, 900);
            await page.GotoAsync("/Pos");
            Assert.Contains("Quầy bán hàng", await page.TitleAsync());
            await page.Locator(".pos-product form[action*='/Pos/Add'] button[type=submit]").First.ClickAsync();
            await page.WaitForURLAsync("**/Pos");
            Assert.Contains("Giỏ hàng: 1 sản phẩm", await page.Locator(".pos-cart-badge").InnerTextAsync());

            await page.GotoAsync("/Pos/Checkout");
            Assert.Contains("Thanh toán", await page.TitleAsync());
            await page.GotoAsync("/Pos/Cash");
            await page.Locator("#cashReceived").FillAsync("100000");
            await page.Locator("#confirmCashButton").ClickAsync();
            await page.Locator("#completeOrderButton").ClickAsync();
            await page.WaitForURLAsync("**/Pos/Receipt*");
            await page.Locator(".receipt-page").WaitForAsync();
            Assert.Contains("Hóa đơn thanh toán", await page.TitleAsync());
            await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, $"{browserTarget}-pos-receipt.png"), FullPage = true });

            await using var db = Db();
            Assert.Single(await db.HoaDons.ToListAsync());
            Assert.Equal(19, (await db.TonKhos.SingleAsync()).SoLuongTon);
            Assert.Single(await db.GiaoDichTienMats.ToListAsync());
            Assert.Equal(1020000, (await db.QuyTienMats.SingleAsync()).SoDu);
            completed = true;
        }
        catch
        {
            try
            {
                await page.ScreenshotAsync(new() { Path = Path.Combine(evidence, $"{browserTarget}-pos-failure.png"), FullPage = true });
            }
            catch { /* preserve original failure */ }
            throw;
        }
        finally
        {
            await File.WriteAllTextAsync(Path.Combine(evidence, $"{browserTarget}-compatibility.json"),
                JsonSerializer.Serialize(new
                {
                    browserTarget,
                    explicitLocalChromium = !string.IsNullOrWhiteSpace(localChromium),
                    browserVersion = browser.Version,
                    playwrightVersion = typeof(IPlaywright).Assembly.GetName().Version?.ToString(),
                    os = RuntimeInformation.OSDescription,
                    architecture = RuntimeInformation.OSArchitecture.ToString(),
                    completed,
                    viewportResults,
                    scope = "POS happy path and POS width checks; physical printing and whole-application compatibility require separate acceptance."
                }, new JsonSerializerOptions { WriteIndented = true }));
            await context.Tracing.StopAsync(new() { Path = Path.Combine(evidence, $"{browserTarget}-pos-trace.zip") });
        }
    }
}
