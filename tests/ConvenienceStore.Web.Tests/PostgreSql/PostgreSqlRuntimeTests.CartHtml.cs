
using Microsoft.Playwright;

namespace ConvenienceStore.Web.Tests.PostgreSql;

public sealed partial class PostgreSqlRuntimeTests
{
    [Fact, Trait("Category", "BrowserE2E")]
    public async Task PosCartHtml_QuantityValidationAndLostResponseRecoveryPreserveCommittedCart()
    {
        await Product(stock: 20);
        var address = await StartWeb();
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new()
        {
            Headless = true, ExecutablePath = Environment.GetEnvironmentVariable("QA_CHROMIUM_EXECUTABLE")
        });
        var page = await browser.NewPageAsync();
        await page.GotoAsync(new Uri(address, "/login.html").ToString());
        await page.Locator("#username").FillAsync("pg_cashier");
        await page.Locator("#password").FillAsync(Password);
        await page.Locator("#loginForm button[type=submit]").ClickAsync();
        await page.WaitForURLAsync("**/Home/Workspace");
        await page.GotoAsync(new Uri(address, "/Pos?search=PG01").ToString());
        await page.EvaluateAsync("window.__cartDocument = 'retained'; document.querySelector('.pos-products').dataset.retained='yes'");

        async Task<string> Submit(string action, Func<Task> click)
        {
            var response = await page.RunAndWaitForResponseAsync(click,
                r => r.Request.Method == "POST" && new Uri(r.Url).AbsolutePath == "/Pos/" + action);
            Assert.Equal(200, response.Status);
            Assert.Contains("text/html", response.Headers["content-type"]);
            Assert.Null(response.Request.RedirectedFrom);
            var html = await response.TextAsync();
            Assert.Contains("data-pos-cart", html);
            Assert.DoesNotContain("pos-products", html);
            return html;
        }
        var added = await Submit("Add", () => page.Locator("form[action='/Pos/Add'] button").First.ClickAsync());


        await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 1 sản phẩm");
        var originalTotal = await page.Locator(".pos-grand-total").InnerTextAsync();

        await page.Locator(".pos-qty").FillAsync("999999");
        var rejected = await Submit("Update", () => page.Locator(".pos-qty").EvaluateAsync("e => e.form.requestSubmit()"));
        Assert.Contains("Chỉ còn", System.Net.WebUtility.HtmlDecode(rejected));
        await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 1 sản phẩm");
        await Assertions.Expect(page.Locator(".pos-grand-total")).ToHaveTextAsync(originalTotal);
        await Assertions.Expect(page.Locator("[data-pos-cart] .alert")).ToContainTextAsync("Chỉ còn");
        var increased = await Submit("Update", () => page.GetByRole(AriaRole.Button, new() { Name = "Tăng số lượng Sữa tươi", Exact = true }).ClickAsync());

        await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 2 sản phẩm");
        await Submit("Remove", () => page.Locator("form[action='/Pos/Remove'] button").ClickAsync());
        await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 0 sản phẩm");
        Assert.True(await page.EvaluateAsync<bool>("window.__cartDocument === 'retained' && document.querySelector('.pos-products').dataset.retained === 'yes'"));

        // Commit succeeds, but the client loses the response. Never silently resend Add.
        var committed = false;
        await page.RouteAsync("**/Pos/Add", async route =>
        {
            var response = await route.FetchAsync();
            committed = response.Status == 200;
            await route.AbortAsync();
        });
        await page.Locator("form[action='/Pos/Add'] button").First.ClickAsync();
        var recovery = page.GetByRole(AriaRole.Link, new() { Name = "Kiểm tra giỏ hàng", Exact = true });
        await Assertions.Expect(recovery).ToBeVisibleAsync();
        Assert.True(committed);
        Assert.Equal("?search=PG01", new Uri(page.Url).Query);
        await recovery.ClickAsync();
        await page.WaitForURLAsync(new Uri(address, "/Pos").ToString());
        await Assertions.Expect(page.Locator(".pos-cart-badge")).ToHaveTextAsync("Giỏ hàng: 1 sản phẩm");
        Assert.False(await page.EvaluateAsync<bool>("window.__cartDocument === 'retained'"));
    }
}
