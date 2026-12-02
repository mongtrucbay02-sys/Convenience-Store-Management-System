# CI/CD trên GitHub Actions

| Workflow | Kích hoạt | Job | Mục đích |
|---|---|---|---|
| [`ci.yml`](../../.github/workflows/ci.yml) | Mọi PR; push `develop`, `main` | `Guard (.env, schema owner)` | Chặn commit `.env`; chỉ #2 được sửa `Data/Migrations`, `Data/Entities`, `CuaHangDbContext*`, `database/*.sql` |
| | | `Build & test (PostgreSQL 17)` | Restore, build Release, chạy toàn bộ test trừ `BrowserE2E`, `NFRBench`, `FrontendE2E`; tải TRX lên artifact |
| [`e2e.yml`](../../.github/workflows/e2e.yml) | PR vào `develop`/`main` | `Browser POS (Chromium, PostgreSQL 17)` | E2E bán hàng bằng Playwright; artifact gồm TRX, ảnh hóa đơn, trace |
| [`release.yml`](../../.github/workflows/release.yml) | Push tag `v*.*.*` | `release` | Publish, đóng gói zip, tạo GitHub Release |

## Đọc kết quả trên PR

1. Mở PR → tab **Checks**.
2. Đỏ ở `Guard`: xem log – thường do lỡ commit `.env` hoặc sửa file CSDL khi không phải người phụ trách.
3. Đỏ ở `Build & test`: mở bước *Test* để xem test lỗi; tải artifact `test-results-<run>` (TRX) nếu cần chi tiết.
4. Mỗi kết quả chỉ đúng cho commit đã chạy; đẩy commit mới thì xem lại lượt mới.

PostgreSQL trong CI là container tạm, tạo mới mỗi lượt và bị xóa sau khi chạy; không dùng Supabase.
