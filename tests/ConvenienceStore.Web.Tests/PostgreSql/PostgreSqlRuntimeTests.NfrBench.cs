using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using ConvenienceStore.Web.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace ConvenienceStore.Web.Tests.PostgreSql;

// #183/#264: reproducible HTTP evidence from disposable loopback PG17 only.
// HTTP response/body timings are not keyboard-to-render, browser or staging acceptance.
public sealed partial class PostgreSqlRuntimeTests
{
    private sealed record NfrHttpSample(string Actor, string Role, string Operation, string Endpoint,
        int Round, bool Warmup, DateTimeOffset StartedAtUtc, double ElapsedMs, int? StatusCode,
        int PayloadBytes, bool Verified, string? ErrorType);

    [Fact]
    [Trait("Category", "NFRBench")]
    public async Task Nfr_HttpTimingsAtOfficialScale_ProduceRawEvidence()
    {
        const int sampleCount = 30, warmupCount = 5, mixedRounds = 10;
        var offset = TimeSpan.FromHours(7);
        var today = DateOnly.FromDateTime(DateTimeOffset.UtcNow.ToOffset(offset).DateTime);
        // Noon of yesterday in UTC+7 avoids a seed containing future transactions.
        var anchor = new DateTimeOffset(today.AddDays(-1).ToDateTime(new TimeOnly(12, 0)), offset).ToUniversalTime();
        var reportFrom = new DateOnly(today.Year, today.Month, 1).AddMonths(-1);
        var reportTo = reportFrom.AddMonths(1).AddDays(-1);
        var fromUtc = new DateTimeOffset(reportFrom.ToDateTime(TimeOnly.MinValue), offset).UtcDateTime;
        var toUtc = new DateTimeOffset(reportTo.AddDays(1).ToDateTime(TimeOnly.MinValue), offset).UtcDateTime;
        var rangeQuery = $"Period=custom&From={reportFrom:yyyy-MM-dd}&To={reportTo:yyyy-MM-dd}";
        var invoiceRange = $"fromDate={reportFrom:yyyy-MM-dd}&toDate={reportTo:yyyy-MM-dd}";
        var samples = new ConcurrentQueue<NfrHttpSample>();
        var records = new Dictionary<string, double[]>();
        var concurrentRounds = new List<double[]>();
        var clients = new List<HttpClient>();
        var completed = false;
        string? failureType = null, pgVersion = null, databaseLogin = null;
        long monthInvoices = 0, monthRevenue = 0;
        long[] monthInvoiceIds = [];
        var dir = Path.Combine(Environment.GetEnvironmentVariable("GITHUB_WORKSPACE")
            ?? Directory.GetCurrentDirectory(), "artifacts", "nfr");
        Directory.CreateDirectory(dir);

        async Task<double> TimedGet(HttpClient client, string path, string actor, string role,
            string operation, int round, Action<string>? validate = null, bool warmup = false)
        {
            var started = DateTimeOffset.UtcNow;
            var clock = Stopwatch.StartNew();
            int? status = null;
            var bytes = 0;
            try
            {
                using var response = await client.GetAsync(path);
                var payload = await response.Content.ReadAsStringAsync();
                clock.Stop();
                status = (int)response.StatusCode;
                bytes = Encoding.UTF8.GetByteCount(payload);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                Assert.NotEmpty(payload);
                validate?.Invoke(payload); // Correctness checks are outside the timing window.
                samples.Enqueue(new(actor, role, operation, path, round, warmup, started,
                    clock.Elapsed.TotalMilliseconds, status, bytes, true, null));
                return clock.Elapsed.TotalMilliseconds;
            }
            catch (Exception error)
            {
                clock.Stop();
                samples.Enqueue(new(actor, role, operation, path, round, warmup, started,
                    clock.Elapsed.TotalMilliseconds, status, bytes, false, error.GetType().Name));
                throw;
            }
        }

        async Task MeasureGet(HttpClient client, string path, string actor, string role,
            string operation, Action<string>? validate = null)
        {
            for (var i = 0; i < warmupCount; i++)
                await TimedGet(client, path, actor, role, operation, i, validate, warmup: true);
            var values = new List<double>();
            for (var i = 0; i < sampleCount; i++)
                values.Add(await TimedGet(client, path, actor, role, operation, i, validate));
            records[operation] = values.ToArray();
        }

        static string Token(string html)
        {
            var match = Regex.Match(html, @"name=""__RequestVerificationToken""[^>]*value=""([^""]+)""");
            Assert.True(match.Success, "Expected CSRF token in POS form.");
            return WebUtility.HtmlDecode(match.Groups[1].Value);
        }

        async Task<double> Checkout(HttpClient client, string actor, int productId,
            string operation, int round, bool readReceipt)
        {
            using var pos = await client.GetAsync("/Pos");
            Assert.Equal(HttpStatusCode.OK, pos.StatusCode);
            using (var add = await client.PostAsync("/Pos/Add", new FormUrlEncodedContent(
                new Dictionary<string, string> {
                    ["__RequestVerificationToken"] = Token(await pos.Content.ReadAsStringAsync()),
                    ["productId"] = productId.ToString(CultureInfo.InvariantCulture)
                })))
                Assert.Equal(HttpStatusCode.Redirect, add.StatusCode);
            using var cash = await client.GetAsync("/Pos/Cash");
            Assert.Equal(HttpStatusCode.OK, cash.StatusCode);
            var token = Token(await cash.Content.ReadAsStringAsync());
            var started = DateTimeOffset.UtcNow;
            var clock = Stopwatch.StartNew();
            int? status = null;
            string? receipt = null;
            try
            {
                using var complete = await client.PostAsync("/Pos/CompleteOrder",
                    new FormUrlEncodedContent(new Dictionary<string, string> {
                        ["__RequestVerificationToken"] = token, ["cashReceived"] = "20000"
                    }));
                clock.Stop();
                status = (int)complete.StatusCode;
                Assert.Equal(HttpStatusCode.Redirect, complete.StatusCode);
                receipt = complete.Headers.Location?.OriginalString;
                Assert.StartsWith("/Pos/Receipt", receipt);
                samples.Enqueue(new(actor, "TN", operation, "/Pos/CompleteOrder", round, false,
                    started, clock.Elapsed.TotalMilliseconds, status, 0, true, null));
            }
            catch (Exception error)
            {
                clock.Stop();
                samples.Enqueue(new(actor, "TN", operation, "/Pos/CompleteOrder", round, false,
                    started, clock.Elapsed.TotalMilliseconds, status, 0, false, error.GetType().Name));
                throw;
            }
            if (readReceipt)
                await TimedGet(client, receipt!, actor, "TN", "HN-05_receipt_http", round,
                    html => Assert.Contains("receipt-page", html));
            return clock.Elapsed.TotalMilliseconds;
        }

        void AssertReportJson(string payload, string code)
        {
            using var json = JsonDocument.Parse(payload);
            var root = json.RootElement;
            Assert.Equal(code, root.GetProperty("code").GetString());
            Assert.Equal(reportFrom.ToString("yyyy-MM-dd"), root.GetProperty("range").GetProperty("from").GetString());
            Assert.Equal(reportTo.ToString("yyyy-MM-dd"), root.GetProperty("range").GetProperty("to").GetString());
            Assert.Equal(JsonValueKind.Null, root.GetProperty("message").ValueKind);
            var metrics = root.GetProperty("metrics").EnumerateArray()
                .ToDictionary(x => x.GetProperty("label").GetString()!, x => x.GetProperty("value").GetInt64());
            Assert.Equal(monthInvoices, metrics[code == "BC-02" ? "Số hóa đơn" : "Số lượng bán"]);
            Assert.Equal(monthRevenue, metrics["Doanh thu gộp"]);
            Assert.Equal(0, metrics["Giảm trừ"]);
            Assert.Equal(monthRevenue, metrics["Doanh thu thuần"]);
            Assert.Contains(root.GetProperty("rows").EnumerateArray(), x => x.GetProperty("key").GetString() == "total");
        }

        void AssertReportHtml(string payload, string code)
        {
            var html = WebUtility.HtmlDecode(payload);
            Assert.Contains(code + " · Báo cáo", html);
            Assert.Contains($"value=\"{reportFrom:yyyy-MM-dd}\"", html);
            Assert.Contains($"value=\"{reportTo:yyyy-MM-dd}\"", html);
            var total = Regex.Match(html, @"<tr data-row-key=""total"">([\s\S]*?)</tr>");
            Assert.True(total.Success, "Expected the report total row, not an error or empty report.");
            var cells = Regex.Matches(total.Groups[1].Value, @"<td[^>]*>([\s\S]*?)</td>")
                .Select(m => Regex.Replace(m.Groups[1].Value, "<[^>]+>", "").Trim()).ToArray();
            Assert.Equal("Tổng cộng", cells[0]);
            Assert.Equal(monthInvoices.ToString(CultureInfo.InvariantCulture), cells[1]);
            Assert.Equal(monthRevenue.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫", cells[2]);
            Assert.Equal("0 ₫", cells[3]);
            Assert.Equal(monthRevenue.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫", cells[4]);
        }

        static void AssertLinkIds(string payload, string route, IEnumerable<long> expected)
        {
            var pattern = "href=\"" + Regex.Escape(route) + @"/(\d+)""";
            var actual = Regex.Matches(WebUtility.HtmlDecode(payload), pattern)
                .Select(m => long.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture)).ToArray();
            Assert.Equal(expected.ToArray(), actual);
        }

        void AssertAccounts(string payload, int page)
        {
            using var json = JsonDocument.Parse(payload);
            var root = json.RootElement;
            Assert.Equal(60, root.GetProperty("total").GetInt32());
            Assert.Equal(page, root.GetProperty("page").GetInt32());
            Assert.Equal(20, root.GetProperty("size").GetInt32());
            Assert.Equal(Enumerable.Range((page - 1) * 20 + 1, 20).Select(i => $"nfr_page_{i:D3}"),
                root.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("tenDangNhap").GetString()));
        }

        try
        {
            await using (var db = Db())
            {
                await db.ChayAsync("""
                    INSERT INTO danh_muc(ten) VALUES('NFR Synthetic');
                    INSERT INTO san_pham(ma,ten_san_pham,danh_muc_id,don_vi_tinh,nguoi_tao_id)
                    SELECT 'NFR-'||lpad(g::text,5,'0'),'NFR product '||g,
                           (SELECT id FROM danh_muc ORDER BY id LIMIT 1),'Hop',1
                    FROM generate_series(1,1000) AS g;
                    INSERT INTO ton_kho(san_pham_id,so_luong_ton,gia_von_binh_quan)
                    SELECT id,1000,5000 FROM san_pham;
                    INSERT INTO lich_su_gia(san_pham_id,gia_ban,hieu_luc_tu,nguoi_tao_id)
                    SELECT id,20000,NOW()-INTERVAL '1 year',1 FROM san_pham;
                    INSERT INTO tai_khoan(id,ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                    SELECT t.id,t.login,u.mat_khau_bam,t.label,t.role,FALSE
                    FROM (VALUES (3,'pg_cashier2','NFR cashier 2',2),
                                 (4,'pg_cashier3','NFR cashier 3',2),
                                 (5,'pg_warehouse','NFR warehouse',3)) t(id,login,label,role)
                    CROSS JOIN (SELECT mat_khau_bam FROM tai_khoan WHERE id=2) u;
                    INSERT INTO tai_khoan(id,ten_dang_nhap,mat_khau_bam,ho_ten,vai_tro_id,bat_buoc_doi_mk)
                    SELECT 1000+g,'nfr_page_'||lpad(g::text,3,'0'),u.mat_khau_bam,'NFR account '||g,2,FALSE
                    FROM generate_series(1,60) g
                    CROSS JOIN (SELECT mat_khau_bam FROM tai_khoan WHERE id=2) u;
                    SELECT setval('smartmart.tai_khoan_id_seq',(SELECT MAX(id) FROM tai_khoan));
                    INSERT INTO gio_hang(thu_ngan_id,trang_thai,hoan_tat_luc)
                    SELECT 2,'DA_HOAN_TAT',@anchor-(g%180)*INTERVAL '1 day'
                    FROM generate_series(1,10000) g;
                    INSERT INTO hoa_don(ma_hoa_don,gio_hang_id,thu_ngan_id,thanh_toan_luc,
                                         tong_tien_hang,tong_giam,tong_thanh_toan,tien_khach_dua,tien_thua)
                    SELECT 'HD-NFR-'||lpad(id::text,8,'0'),id,2,hoan_tat_luc,20000,0,20000,20000,0 FROM gio_hang;
                    INSERT INTO ct_hoa_don(hoa_don_id,san_pham_id,ten_san_pham,don_vi_tinh,
                                            so_luong,don_gia,giam_don_vi,gia_von)
                    SELECT id,(id%1000)+1,'NFR synthetic item','Hop',1,20000,0,5000 FROM hoa_don;
                    INSERT INTO nha_cung_cap(ma,ten,so_dien_thoai) VALUES ('NFR-SUP','NFR Synthetic Supplier','0900000001');
                    INSERT INTO phieu_nhap(ma_phieu,nha_cung_cap_id,ngay_nhap,tong_tien,nguoi_lap_id)
                    SELECT 'PN-NFR-'||lpad(g::text,5,'0'),(SELECT id FROM nha_cung_cap WHERE ma='NFR-SUP'),
                           @receiptDate,5000,5 FROM generate_series(1,101) g;
                    INSERT INTO ct_phieu_nhap(phieu_nhap_id,san_pham_id,ten_san_pham,don_vi_tinh,so_luong,gia_nhap)
                    SELECT id,1,'NFR product 1','Hop',1,5000 FROM phieu_nhap;
                    """, default, ("@anchor", anchor.UtcDateTime), ("@receiptDate", today.AddDays(-1)));
                Assert.Equal(1000, await db.SanPhams.CountAsync());
                Assert.Equal(10000, await db.HoaDons.CountAsync());
                Assert.Equal(65L, Convert.ToInt64(await db.DocMotGiaTriAsync("SELECT COUNT(*) FROM tai_khoan", default)));
                Assert.Equal(101L, Convert.ToInt64(await db.DocMotGiaTriAsync("SELECT COUNT(*) FROM phieu_nhap", default)));
                var month = db.HoaDons.Where(h => h.ThanhToanLuc >= fromUtc && h.ThanhToanLuc < toUtc);
                monthInvoices = await month.LongCountAsync();
                monthRevenue = await month.SumAsync(h => h.TongThanhToan);
                Assert.True(monthInvoices > 40, "Both invoice pages must have real seeded rows.");
                Assert.Equal(monthInvoices * 20000, monthRevenue);
                monthInvoiceIds = await month.OrderByDescending(h => h.ThanhToanLuc).ThenByDescending(h => h.Id)
                    .Take(40).Select(h => h.Id).ToArrayAsync();
                pgVersion = (string?)await db.DocMotGiaTriAsync("SELECT version()", default);
                databaseLogin = (string?)await db.DocMotGiaTriAsync("SELECT current_user", default);
            }

            var address = await StartWeb();
            async Task<HttpClient> Login(string username)
            {
                var client = new HttpClient(new HttpClientHandler {
                    CookieContainer = new CookieContainer(), AllowAutoRedirect = false
                }) { BaseAddress = address, Timeout = TimeSpan.FromSeconds(45) };
                clients.Add(client);
                using var response = await client.PostAsJsonAsync("/api/v1/auth/login",
                    new { tenDangNhap = username, matKhau = Password });
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                return client;
            }
            var cashier = await Login("pg_cashier");
            var cashier2 = await Login("pg_cashier2");
            var cashier3 = await Login("pg_cashier3");
            var warehouse = await Login("pg_warehouse");
            var admin = await Login("pg_admin");

            // Preserve historical endpoints/summary keys; report broader measurements separately.
            await MeasureGet(cashier, "/Pos?search=NFR-00001", "pg_cashier", "TN", "HN-01_search_http",
                html => Assert.Contains("NFR-00001", html));
            await MeasureGet(admin, "/Dashboard", "pg_admin", "AD", "HN-03_dashboard_http");
            await MeasureGet(admin, "/Kho?page=1", "pg_admin", "AD", "HN-04_inventory_page_http");

            foreach (var (code, action, api) in new[] {
                ("BC-02", "Revenue", "revenue"), ("BC-03", "Products", "products") })
            {
                await MeasureGet(admin, $"/api/reports/{api}?{rangeQuery}", "pg_admin", "AD",
                    $"HN-03_{code}_month_api", payload => AssertReportJson(payload, code));
                await MeasureGet(admin, $"/Reports/Reports/{action}?{rangeQuery}", "pg_admin", "AD",
                    $"HN-03_{code}_month_html", payload => AssertReportHtml(payload, code));
            }

            for (var page = 1; page <= 2; page++)
            {
                var current = page;
                await MeasureGet(admin, $"/api/v1/accounts?Page={page}&Size=20&Keyword=nfr_page_&Sort=tenDangNhap",
                    "pg_admin", "AD", $"HN-04_AUTH-05_page_{page}_api", payload => AssertAccounts(payload, current));
                await MeasureGet(warehouse, $"/Products?page={page}&size=20&sort=ma", "pg_warehouse", "NK",
                    $"HN-04_SP-01_page_{page}_html", payload => {
                        Assert.Contains($"Trang {current} · Tổng 1000", WebUtility.HtmlDecode(payload));
                        AssertLinkIds(payload, "/Products", Enumerable.Range((current - 1) * 20 + 1, 20).Select(x => (long)x));
                    });
                await MeasureGet(warehouse, $"/NhapHang?page={page}", "pg_warehouse", "NK",
                    $"HN-04_NH-07_page_{page}_html", payload =>
                        AssertLinkIds(payload, "/NhapHang", Enumerable.Range(1, 101).Reverse()
                            .Skip((current - 1) * 50).Take(50).Select(x => (long)x)));
                await MeasureGet(cashier, $"/Invoices?{invoiceRange}&page={page}", "pg_cashier", "TN",
                    $"HN-04_POS-10_page_{page}_html", payload => {
                        AssertLinkIds(payload, "/Invoices", monthInvoiceIds.Skip((current - 1) * 20).Take(20));
                        Assert.Contains($"Trang {current} /", WebUtility.HtmlDecode(payload));
                    });
            }

            // Historical five-GET workload, now retaining actor/endpoint/round for every sample.
            for (var i = 0; i < sampleCount; i++)
                concurrentRounds.Add(await Task.WhenAll(
                    TimedGet(cashier, "/Pos?search=NFR-00001", "pg_cashier", "TN", "HN-05_legacy_search_1", i),
                    TimedGet(cashier2, "/Pos?search=NFR-00002", "pg_cashier2", "TN", "HN-05_legacy_search_2", i),
                    TimedGet(cashier3, "/Pos?search=NFR-00003", "pg_cashier3", "TN", "HN-05_legacy_search_3", i),
                    TimedGet(warehouse, "/Kho?page=1", "pg_warehouse", "NK", "HN-05_legacy_inventory", i),
                    TimedGet(admin, "/Dashboard", "pg_admin", "AD", "HN-05_legacy_dashboard", i)));

            var checkoutTimes = new double[sampleCount];
            for (var i = 0; i < sampleCount; i++)
                checkoutTimes[i] = await Checkout(cashier, "pg_cashier", 1, "HN-02_checkout_http", i, false);
            records["HN-02_checkout_http"] = checkoutTimes;
            await using (var verify = Db())
            {
                Assert.Equal(10030, await verify.HoaDons.CountAsync());
                Assert.Equal(970, (await verify.TonKhos.SingleAsync(t => t.SanPhamId == 1)).SoLuongTon);
            }

            // Additional mixed workload. Guest cash sales are AS-IS; no loyalty/freeze acceptance.
            async Task CashierRound(HttpClient client, string actor, int productId, int round)
            {
                await TimedGet(client, $"/Pos?search=NFR-{productId:D5}", actor, "TN", "HN-05_mixed_search", round,
                    html => Assert.Contains($"NFR-{productId:D5}", html));
                await Checkout(client, actor, productId, "HN-05_mixed_checkout_http", round, true);
            }
            for (var i = 0; i < mixedRounds; i++)
            {
                var page = i % 2 + 1;
                var code = i % 2 == 0 ? "BC-02" : "BC-03";
                var action = i % 2 == 0 ? "Revenue" : "Products";
                await Task.WhenAll(
                    CashierRound(cashier, "pg_cashier", 1, i),
                    CashierRound(cashier2, "pg_cashier2", 2, i),
                    CashierRound(cashier3, "pg_cashier3", 3, i),
                    TimedGet(warehouse, $"/NhapHang?page={page}", "pg_warehouse", "NK", "HN-05_mixed_purchases", i,
                        html => AssertLinkIds(html, "/NhapHang", Enumerable.Range(1, 101).Reverse()
                            .Skip((page - 1) * 50).Take(50).Select(x => (long)x))),
                    TimedGet(admin, $"/Reports/Reports/{action}?{rangeQuery}", "pg_admin", "AD", $"HN-05_mixed_{code}", i,
                        html => AssertReportHtml(html, code)));
            }
            await using (var verify = Db())
            {
                Assert.Equal(10000 + sampleCount + 3 * mixedRounds, await verify.HoaDons.CountAsync());
                Assert.Equal(1000 - sampleCount - mixedRounds, (await verify.TonKhos.SingleAsync(t => t.SanPhamId == 1)).SoLuongTon);
                foreach (var id in new[] { 2, 3 })
                    Assert.Equal(1000 - mixedRounds, (await verify.TonKhos.SingleAsync(t => t.SanPhamId == id)).SoLuongTon);
                Assert.Equal(sampleCount + 3 * mixedRounds, await verify.GiaoDichTienMats.CountAsync());
                Assert.Equal(1000000 + (sampleCount + 3 * mixedRounds) * 20000, (await verify.QuyTienMats.SingleAsync()).SoDu);
            }
            completed = true;
        }
        catch (Exception error)
        {
            failureType = error.GetType().FullName;
            throw;
        }
        finally
        {
            try
            {
                foreach (var client in clients) client.Dispose();
                static object? Summary(IEnumerable<double> values)
                {
                    var samples = values.ToArray();
                    if (samples.Length == 0) return null;
                    var sorted = samples.OrderBy(x => x).ToArray();
                    return new { count = samples.Length, p50Ms = sorted[(int)Math.Ceiling(samples.Length * .5) - 1],
                        p95Ms = sorted[(int)Math.Ceiling(samples.Length * .95) - 1], maxMs = sorted[^1], samplesMs = samples };
                }
                object? Historical(string key) => records.TryGetValue(key, out var values) ? Summary(values) : null;
                static string? ProcValue(string path, string key)
                {
                    try
                    {
                        return File.Exists(path) ? File.ReadLines(path).FirstOrDefault(x =>
                            x.StartsWith(key + ":", StringComparison.Ordinal) || x.StartsWith(key + "\t", StringComparison.Ordinal))
                            ?.Split(':', 2).Last().Trim() : null;
                    }
                    catch (IOException) { return null; }
                    catch (UnauthorizedAccessException) { return null; }
                }
                var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
                var sourceFile = Path.Combine(root, "tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.NfrBench.cs");
                var measured = samples.Where(x => !x.Warmup).OrderBy(x => x.StartedAtUtc).ToArray();
                var stats = new {
                    status = "MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE",
                    completed, failureType,
                    source = "official SRS v1.0.3 PR301 HN-01..HN-05",
                    limitation = "isolated PG17, loopback HTTP; no keyboard-to-render/browser paint, staging network, TO-BE ACL, loyalty freeze or approved statistical SRS acceptance",
                    products = 1000, invoicesSeeded = 10000, months = 6, users = 5,
                    measuredAtUtc = DateTimeOffset.UtcNow,
                    HN01 = Historical("HN-01_search_http"), HN02 = Historical("HN-02_checkout_http"),
                    HN03 = Historical("HN-03_dashboard_http"), HN04 = Historical("HN-04_inventory_page_http"),
                    HN05 = concurrentRounds.SelectMany(x => x).ToArray(),
                    schemaVersion = 2,
                    additionalMeasurements = records.Where(x => x.Key.Contains("_month_") || x.Key.Contains("HN-04_") && x.Key != "HN-04_inventory_page_http")
                        .ToDictionary(x => x.Key, x => Summary(x.Value)),
                    perActorOperation = measured.GroupBy(x => new { x.Actor, x.Role, x.Operation })
                        .Select(g => new { g.Key.Actor, g.Key.Role, g.Key.Operation,
                            endpoints = g.Select(x => x.Endpoint).Distinct().ToArray(),
                            attempts = g.Count(), failures = g.Count(x => !x.Verified),
                            timings = Summary(g.Select(x => x.ElapsedMs)) }).ToArray(),
                    httpSamples = measured, warmupSamples = samples.Where(x => x.Warmup).ToArray(),
                    workload = new { warmupRequestsPerEndpoint = warmupCount, measuredRequestsPerEndpoint = sampleCount,
                        legacyConcurrentRounds = sampleCount, mixedConcurrentRounds = mixedRounds,
                        mixedActors = "3 cashier search/cash checkout/receipt, 1 warehouse receipt list, 1 admin BC-02/03 report",
                        checkoutPreparation = "POS/add/cash requests are outside checkout timing but remain part of concurrent load",
                        guestOnly = true, receiptIsHttpOnly = true },
                    dateRange = new { timezone = "UTC+7", seedAnchorUtc = anchor,
                        seededFromUtc = anchor.AddDays(-179), seededThroughUtc = anchor,
                        seededDays = 180, reportFrom, reportTo, reportFromInclusiveUtc = fromUtc, reportToExclusiveUtc = toUtc,
                        expectedMonthInvoices = monthInvoices, expectedMonthRevenue = monthRevenue,
                        monthlyCoverage = "BC-02/03 only; BC-01 controllers do not accept a monthly range",
                        legacyDashboardRange = "today only (/Dashboard)",
                        bc01ReportsDashboardRange = "today/yesterday and last 7 days (/Reports/Reports/Dashboard and /api/reports/dashboard)" },
                    seed = new { revision = "nfr-http-v2", accountsTotal = 65, paginationAccounts = 60, purchaseDrafts = 101,
                        purchasePageSize = 50, accountPageSize = 20, productPageSize = 20, invoicePageSize = 20,
                        synthetic = true, sharedSupabaseUsed = false },
                    environment = new { os = RuntimeInformation.OSDescription, architecture = RuntimeInformation.OSArchitecture.ToString(),
                        framework = RuntimeInformation.FrameworkDescription, logicalProcessors = Environment.ProcessorCount,
                        cpuModel = ProcValue("/proc/cpuinfo", "model name"), linuxMemTotal = ProcValue("/proc/meminfo", "MemTotal"),
                        gcTotalAvailableMemoryBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
                        processWorkingSetBytes = Environment.WorkingSet, postgresVersion = pgVersion, databaseLogin,
                        processMemoryScope = "test runner process, not application peak memory",
                        webHostingEnvironment = "Development (isolated runtime fixture)",
                        buildConfiguration = AppContext.BaseDirectory.Contains(Path.DirectorySeparatorChar + "Release" + Path.DirectorySeparatorChar) ? "Release" : "Debug",
                        databaseRoleScope = "fixture admin, not smartmart_backend TO-BE",
                        execution = string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GITHUB_RUN_ID")) ? "local" : "GitHub Actions",
                        sourceFileSha256 = File.Exists(sourceFile) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(sourceFile))).ToLowerInvariant() : null,
                        revisionEvidence = "Use workflow provenance.json; local uncommitted worktree requires separate attribution." },
                    actors = new[] { new { login = "pg_admin", role = "AD" }, new { login = "pg_warehouse", role = "NK" },
                        new { login = "pg_cashier", role = "TN" }, new { login = "pg_cashier2", role = "TN" }, new { login = "pg_cashier3", role = "TN" } }
                };
                await File.WriteAllTextAsync(Path.Combine(dir, "nfr-http-proxies.json"),
                    JsonSerializer.Serialize(stats, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch (Exception evidenceError) when (failureType is not null)
            {
                // Preserve the primary test failure if evidence storage is also unavailable.
                try { Console.Error.WriteLine("NFR evidence generation also failed: " + evidenceError.GetType().Name); }
                catch (IOException) { }
                catch (ObjectDisposedException) { }
            }
        }
    }
}
