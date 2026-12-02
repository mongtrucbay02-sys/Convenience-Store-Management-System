using System.Diagnostics;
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
        DateTimeOffset? checkoutStartedAtUtc = null;
        DateTimeOffset? receiptVisibleAtUtc = null;
        DateTimeOffset? checkoutEndedAtUtc = null;
        double? checkoutToReceiptMilliseconds = null;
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
            var added = await page.RunAndWaitForResponseAsync(
                () => page.Locator(".pos-product form[action*='/Pos/Add'] button[type=submit]").First.ClickAsync(),
                response => response.Request.Method == "POST" && new Uri(response.Url).AbsolutePath == "/Pos/Add");
            Assert.Equal(200, added.Status);
            Assert.Contains("application/json", added.Headers["content-type"]);
            await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 1 sản phẩm");

            await page.GotoAsync("/Pos/Checkout");
            Assert.Contains("Thanh toán", await page.TitleAsync());
            await page.GotoAsync("/Pos/Cash");
            await page.Locator("#cashReceived").FillAsync("100000");
            await page.Locator("#confirmCashButton").ClickAsync();
            var finalSubmit = page.Locator("#completeOrderButton");
            await finalSubmit.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await finalSubmit.ScrollIntoViewIfNeededAsync();
            // POS-05 tender validation above is preparation. Measure the final
            // POS-07 submit through receipt visibility and two animation-frame
            // callbacks, allowing a rendering opportunity. Includes Playwright/
            // runner overhead; one sample is not a load benchmark or an
            // NFR-HN-02 acceptance decision.
            checkoutStartedAtUtc = DateTimeOffset.UtcNow;
            var checkoutStartedTimestamp = Stopwatch.GetTimestamp();
            await finalSubmit.ClickAsync();
            await page.WaitForURLAsync("**/Pos/Receipt*");
            await page.Locator(".receipt-page").WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await page.Locator("#receipt-print-area").WaitForAsync(new() { State = WaitForSelectorState.Visible });
            receiptVisibleAtUtc = DateTimeOffset.UtcNow;
            await page.EvaluateAsync<bool>("() => new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(() => resolve(true))))");
            checkoutToReceiptMilliseconds = Stopwatch.GetElapsedTime(checkoutStartedTimestamp).TotalMilliseconds;
            checkoutEndedAtUtc = DateTimeOffset.UtcNow;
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
                    checkoutReceiptMeasurement = new
                    {
                        requirement = "NFR-HN-02",
                        status = checkoutToReceiptMilliseconds.HasValue
                            ? "MEASURED_SINGLE_BROWSER_SAMPLE_NOT_ACCEPTANCE" : "NOT_COMPLETED",
                        sampleCount = checkoutToReceiptMilliseconds.HasValue ? 1 : 0,
                        milliseconds = checkoutToReceiptMilliseconds,
                        startedAtUtc = checkoutStartedAtUtc,
                        receiptVisibleAtUtc,
                        endedAtUtc = checkoutEndedAtUtc,
                        startEvent = "Immediately before Playwright ClickAsync on visible/scrolled #completeOrderButton; submits POST /Pos/CompleteOrder.",
                        endEvent = "Receipt visible at .receipt-page and #receipt-print-area after /Pos/Receipt navigation, then two nested requestAnimationFrame callbacks return.",
                        animationFrameCallbacks = 2,
                        clock = "Test-runner monotonic Stopwatch; UTC timestamps are diagnostic markers.",
                        includesAutomationOverhead = true,
                        excluded = "Tender validation via #confirmCashButton, screenshot capture and subsequent database reconciliation are outside the timed interval.",
                        limits = "One sample per browser on a one-product disposable fixture, not the SRS staging dataset/load or loyalty acceptance. Two animation-frame callbacks allow a rendering opportunity but do not prove physical screen paint or printer output. No threshold or full HN-02 PASS is asserted."
                    },
                    scope = "POS happy path and POS width checks; physical printing and whole-application compatibility require separate acceptance."
                }, new JsonSerializerOptions { WriteIndented = true }));
            await context.Tracing.StopAsync(new() { Path = Path.Combine(evidence, $"{browserTarget}-pos-trace.zip") });
        }
    }
}
