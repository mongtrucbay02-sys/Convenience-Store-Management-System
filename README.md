# Convenience Store Management System

Hệ thống quản lý cửa hàng tiện lợi — ASP.NET Core MVC (`src/ConvenienceStore.Web`), test tại `tests/ConvenienceStore.Web.Tests`.

## Tài liệu
Toàn bộ tài liệu dự án nằm trong [`docs/`](docs/README.md), tổ chức theo vòng đời `00` → `10`:

`01 Khảo sát → 02 Định nghĩa sản phẩm → 03 Yêu cầu → 04 Thiết kế → 05 Hiện thực → 06 Kiểm thử → 07 Triển khai → 08 Nghiệm thu`, cùng `00 Quản lý dự án` và `09 Sử dụng AI` xuyên suốt, tổng hợp vào `10 Báo cáo cuối kỳ`.

Quy trình thay đổi yêu cầu và danh sách người dự phòng: [`CONTRIBUTING.md`](CONTRIBUTING.md).

## Chạy thử
Runtime: .NET 10 MVC/Razor, EF Core/Npgsql, PostgreSQL 17. See [configuration and migrations](docs/db/POSTGRESQL-MIGRATIONS.md). Cấu hình kết nối: tạo `src/ConvenienceStore.Web/.env` theo `.env.example` ([`CONTRIBUTING.md`](CONTRIBUTING.md) mục 4.2).

```bash
dotnet build
dotnet run --project src/ConvenienceStore.Web
```

Test tự động chạy trên CI: GitHub Actions dựng PostgreSQL 17 tạm, chạy các bộ test theo phạm vi của từng workflow rồi dọn dẹp. Không cần chạy `dotnet test` trên máy và không bao giờ trỏ test vào Supabase dùng chung.

## Chạy và đọc kết quả QA trên PR

Mở PR vào `develop`, vào tab **Checks**, chọn workflow và mở job tương ứng. Mỗi kết quả chỉ có giá trị với source SHA đã chạy; khi đẩy commit mới phải xem lại các checks của commit đó. Tài liệu tổng hợp: [QA acceptance](docs/06-testing/qa-acceptance-status-20261128.md) và [rolling regression report](docs/06-testing/test-reports/2026-11-27-qa-regression.md).

| Workflow | Phạm vi | Artifact cần xem |
|---|---|---|
| SmartMart CI | Build/publish, kiểm tra runtime PostgreSQL, unit/integration/HTTP; loại riêng BrowserE2E và NFRBench | `test-results-<run>-<attempt>`: TRX, provenance và SHA256SUMS |
| QA POS browser E2E | Thiết kế hiện tại: Chromium, Chrome, Edge, Firefox; luồng POS thành công, kiểm tra chiều rộng 360/1366/1920 px và đối chiếu kho/quỹ/CSDL trên PG17 tạm | `browser-pos-e2e-<run>-<attempt>`: `browser.trx`, JSON/ảnh/trace riêng theo `<target>` (xem dưới) |
| QA ACL RLS fixture isolation | ACL-A riêng, RLS-B riêng, hai thứ tự A→B/B→A và lỗi cố ý ở chuẩn bị/dọn dẹp fixture | Ba artifact `rv304-isolation-*`: TRX có output và kết quả kiểm tra không còn DB/role sau teardown |
| QA NFR isolated benchmark | Đo HTTP proxy trên 1.000 sản phẩm/10.000 hóa đơn giả lập; 5 phiên đăng nhập | `nfr-1000-10000-<run>-<attempt>`: JSON số đo và TRX |
| QA isolated backup rehearsal | Dump/checksum/restore PostgreSQL 17: mẫu synthetic và schema baseline + reference rows | `qa-backup-rehearsal`, `qa-full-schema-rehearsal` |
| QA demo data and restore | Nạp dữ liệu demo giả lập trên PG17 trống, đối soát BC-02/03/06, dump/restore, nạp lặp và kiểm cleanup | `demo-seed-restore-<run>-<attempt>`: dump, JSON đối soát, log, provenance và checksum |
| QA release candidate gate | Chỉ tạo gói khi hồi quy, browser, demo và policy cùng thành công tại source SHA đang kiểm tra | `qa-candidate-<run>-<attempt>`: `app/`, `gates.json`, provenance và checksum; chưa deploy |
| DB schema and secret guard | Kiểm tra phạm vi file schema, chặn `.env` được commit và quét secret trong source HEAD/lịch sử đã fetch | `secret-audit-<run>-<attempt>`: báo cáo đã che giá trị, `summary.json`, provenance và checksum |

### Browser E2E (#244)

Evidence trên develop `b3159dd8` ([run 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163)) là mốc một Chromium. Bản mở rộng tại PR #308 source `139b28dd` đã có [browser run 46231442102](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442102) **4/4 PASS** cho `chromium`, `chrome`, `msedge`, `firefox`; Chrome/Edge dùng đúng channel. [Ledger](docs/06-testing/test-reports/evidence/pr308-139b28dd.json) ghi phiên bản, 12 quan sát viewport, hashes và provenance đã kiểm. **Mỗi HEAD sau đó cần CI riêng**; kết quả139b không bao gồm phép đo thời gian được thêm sau lượt này.

[Workflow](.github/workflows/qa-browser-e2e.yml) tự chạy khi có PR hoặc push vào `develop`, và được gọi lại trong cổng tạo gói ứng viên. CI build bằng .NET 10, cài browser cùng thư viện hệ điều hành bằng PowerShell:

```powershell
./tests/ConvenienceStore.Web.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium chrome msedge firefox
```

Sau đó, workflow dựng PostgreSQL 17 loopback và chạy:

```bash
dotnet test tests/ConvenienceStore.Web.Tests/ConvenienceStore.Web.Tests.csproj \
  --configuration Release --no-build --no-restore \
  --filter "Category=BrowserE2E" \
  --results-directory artifacts/browser-e2e \
  --logger "trx;LogFileName=browser.trx"
```

Đọc `browser.trx` để xác nhận đủ bốn target được thực thi và không fail/skip. Với mỗi `<target>` là `chromium`, `chrome`, `msedge` hoặc `firefox`, artifact dự kiến gồm:

- `<target>-compatibility.json`: phiên bản browser, môi trường, kết quả kiểm tra chiều rộng và cờ hoàn tất.
- `<target>-pos-360.png`, `<target>-pos-1366.png`, `<target>-pos-1920.png`: ảnh POS theo chiều rộng.
- `<target>-pos-receipt.png`, `<target>-pos-trace.zip`: hóa đơn và trace của luồng thanh toán.
- `<target>-pos-failure.png`: ảnh lỗi nếu test chụp được trước khi kết thúc.

Các workflow QA checkout trực tiếp source HEAD; `provenance.json` ghi source HEAD, checkout thực tế và base để truy vết; `SHA256SUMS.txt` dùng đối chiếu các file trong artifact. Kiểm tra TRX, JSON và log cùng nhau; riêng việc có ảnh/trace không chứng minh test đã thành công.

JSON của revision đo thời gian còn có `checkoutReceiptMeasurement`: một mẫu từ lần bấm hoàn tất đơn cuối cùng đến receipt hiển thị và hai callback animation-frame. Mẫu bao gồm overhead của tự động hóa, dùng fixture nhỏ; không phải benchmark tải lớn hoặc nghiệm thu đầy đủ HN-02.

Phạm vi tự động là **một luồng POS thành công chạy trên bốn browser** và kiểm tra chiều rộng trang POS. Nghiệm thu lỗi/đổi trả/phân quyền bằng browser, in vật lý và tương thích toàn ứng dụng vẫn cần bằng chứng riêng. Benchmark HTTP chưa chứng minh toàn bộ NFR của SRS.

### Dữ liệu demo, backup và gói ứng viên (#103, #242, #244)

Xem [runbook dữ liệu demo và cổng tạo gói](docs/07-deployment/demo-data-and-candidate-gate.md), [workflow demo](.github/workflows/qa-demo-rehearsal.yml) và [workflow candidate](.github/workflows/qa-release-candidate.yml). Từ checkout cần kiểm tra, với Git, .NET 10, Docker, Python 3 và Bash:

```bash
bash scripts/ci/run-demo-rehearsal.sh 2026-11-29 artifacts/demo-rehearsal
```

Runner chỉ tạo PostgreSQL 17 mới trong container, bind loopback, nạp dữ liệu giả lập vào CSDL trống, đối soát BC-02/03/06 rồi dump/restore và dọn dẹp. Chọn thư mục output mới cho mỗi lượt. Artifact bàn giao có `smartmart-demo-<ngay>-<SHA12>.dump`, `source.json`, `restored.json`, `repeat.json`, `result.json`, `cleanup.txt`, `provenance.json`, `dump-SHA256SUMS.txt` và `SHA256SUMS.txt`. Restore dùng `--no-owner --no-acl`; kết quả không thay thế nghiệm thu ownership/ACL hoặc Security Contract TO-BE. Trung còn phải xác nhận độc lập số liệu báo cáo.

Cổng candidate yêu cầu cả bốn job `regression`, `browser`, `demo`, `policy` thành công và kiểm tra đúng source SHA trước `dotnet publish`. Browser lỗi, bị hủy hoặc bị bỏ qua phải chặn tạo gói. Workflow **chỉ đóng gói**, giữ `release_gate: HOLD` và `deployed: false` trong `gates.json`. Online/HTTPS tại **#242** và tiêu chí **#244 “test lỗi thì không deploy” trên CD thực tế** vẫn chưa hoàn tất: cần pipeline triển khai được duyệt sử dụng cổng QA, bằng chứng fail/pass và cấu hình required checks phù hợp. Không tự chạy migration hoặc thay đổi dữ liệu trên Supabase dùng chung.

### Quét secret có thể chạy lại (#44)

[Script audit](scripts/ci/audit-secrets.sh) dùng [cấu hình Gitleaks](.gitleaks.toml) và chạy trong [DB schema and secret guard](.github/workflows/db-and-secret-guard.yml). Trên Linux x64, từ checkout đã fetch các refs cần kiểm tra:

```bash
bash scripts/ci/audit-secrets.sh artifacts/secret-audit
```

Script tải Gitleaks 8.30.1 đã ghim SHA-256, quét source đã commit tại HEAD và toàn bộ lịch sử của các refs đã fetch; báo cáo luôn che giá trị nhạy cảm. Đọc `history-redacted.json`, `current-redacted.json` và `summary.json` để đối chiếu source SHA, phạm vi, số finding và exit code. CI bổ sung provenance/checksum. Việc quét không bao gồm lịch sử đã xóa/không còn truy cập được trên remote, không kiểm tra cấu hình local chưa commit và không xác nhận đã đổi mật khẩu Admin thực tế.

