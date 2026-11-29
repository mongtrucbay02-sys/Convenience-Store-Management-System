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

Test tự động chạy trên CI: mỗi PR, GitHub Actions dựng PostgreSQL 17 tạm, chạy toàn bộ test rồi xóa. Không cần chạy `dotnet test` trên máy và không bao giờ trỏ test vào Supabase dùng chung.

## Chạy và đọc kết quả QA trên PR

Mở PR vào `develop`, vào tab **Checks**, chọn workflow và mở job tương ứng. Mỗi kết quả chỉ có giá trị với source SHA đã chạy; khi đẩy commit mới phải xem lại các checks của commit đó. Tài liệu tổng hợp: [QA acceptance](docs/06-testing/qa-acceptance-status-20261128.md) và [rolling regression report](docs/06-testing/test-reports/2026-11-27-qa-regression.md).

| Workflow | Phạm vi | Artifact cần xem |
|---|---|---|
| SmartMart CI | Build/publish, kiểm tra runtime PostgreSQL, unit/integration/HTTP; loại riêng BrowserE2E và NFRBench | `test-results-<run>-<attempt>`: TRX, provenance và SHA256SUMS |
| QA POS browser E2E | Chromium thật: đăng nhập thu ngân → thêm hàng → thanh toán tiền mặt → hóa đơn; đối chiếu kho/quỹ/CSDL trên PG17 tạm | `browser-pos-e2e-<run>-<attempt>`: `browser.trx`, `pos-trace.zip`, `pos-receipt.png` |
| QA ACL RLS fixture isolation | ACL-A riêng, RLS-B riêng, hai thứ tự A→B/B→A và lỗi cố ý ở chuẩn bị/dọn dẹp fixture | Ba artifact `rv304-isolation-*`: TRX có output và kết quả kiểm tra không còn DB/role sau teardown |
| QA NFR isolated benchmark | Đo HTTP proxy trên 1.000 sản phẩm/10.000 hóa đơn giả lập; 5 phiên đăng nhập | `nfr-1000-10000-<run>-<attempt>`: JSON số đo và TRX |
| QA isolated backup rehearsal | Dump/checksum/restore PostgreSQL 17: mẫu synthetic và schema baseline + reference rows | `qa-backup-rehearsal`, `qa-full-schema-rehearsal` |
| DB schema and secret guard | Kiểm tra phạm vi file schema và file `.env` được commit | Job log |

### Browser E2E (#244)

[Workflow](.github/workflows/qa-browser-e2e.yml) tự chạy khi có PR; CI cài .NET 10, Chromium và thư viện hệ điều hành, dựng PostgreSQL 17 loopback rồi chạy lệnh sau trong môi trường đó:

```bash
dotnet test tests/ConvenienceStore.Web.Tests/ConvenienceStore.Web.Tests.csproj \
  --configuration Release --no-build --no-restore \
  --filter "Category=BrowserE2E" \
  --results-directory artifacts/browser-e2e \
  --logger "trx;LogFileName=browser.trx"
```

Đọc `browser.trx` để xác nhận test được thực thi và không fail/skip, xem ảnh hóa đơn và trace để kiểm tra các bước giao diện. Nếu lỗi, artifact có thể chứa `pos-failure.png`; đối chiếu log và TRX trước khi kết luận. Các workflow QA checkout trực tiếp source HEAD; `provenance.json` ghi source HEAD, checkout thực tế và base để truy vết; `SHA256SUMS.txt` dùng để đối chiếu các file trong artifact.

Ca browser hiện tại là **một luồng POS thành công**. Nghiệm thu lỗi/đổi trả/phân quyền bằng browser, cấu hình bắt buộc check trước deploy và nghiệm thu HTTPS vẫn theo các issue riêng. Benchmark HTTP chưa chứng minh toàn bộ NFR của SRS; backup dùng `--no-owner --no-acl`, chỉ nghiệm thu schema baseline/reference, không chứng minh khôi phục ACL/ownership/dữ liệu demo đầy đủ.

