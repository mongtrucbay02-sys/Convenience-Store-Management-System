# 07 — Triển khai

> 01 Khảo sát → 02 Định nghĩa sản phẩm → 03 Yêu cầu → 04 Thiết kế → 05 Hiện thực → 06 Kiểm thử → **07 Triển khai** → 08 Nghiệm thu

## Mục đích và trạng thái

Hướng dẫn đưa runtime **ASP.NET Core MVC/Razor .NET 10 + PostgreSQL 17/Npgsql** lên môi trường chạy và lưu bằng chứng từng lần phát hành. Các runbook đã có; **chưa xác nhận deployment HTTPS/staging/production hoặc clean-checkout handoff thành công**.

Đầu vào là build đã kiểm thử tại release SHA, cấu hình được owner duyệt, schema adoption và backup/recovery phù hợp. Đầu ra nghiệm thu gồm URL chạy thực, release/config revision, kết quả smoke/UAT, rollback plan và tài khoản demo chuyển qua kênh được duyệt.

## Tài liệu hiện có

| Tài liệu | Nội dung | Phạm vi trạng thái |
|---|---|---|
| [Deployment guide](deployment-guide.md) | Build/publish, cấu hình, reverse proxy HTTPS, smoke và rollback | Đã có quy trình; deployment thực chưa xác minh |
| [PostgreSQL publish](postgresql-publish.md) | Publish và mốc bàn giao runtime | Có bằng chứng lịch sử được ghi ngày trong tài liệu; không thay final deployment evidence |
| [Baseline/migrations](../db/POSTGRESQL-MIGRATIONS.md) | PostgreSQL-only, runtime role và adoption schema hiện có | Không auto-apply baseline lên Supabase đang có dữ liệu; cần owner review |
| [Backup/restore](backup-restore.md) | pg_dump, checksum, restore cô lập và đối soát | Baseline schema + reference rehearsal PASS tại `9460e39`; trigger/schema/seed correction đã kiểm tra; demo/owner/ACL/full recovery chưa nghiệm thu |
| [Dữ liệu demo và cổng gói ứng viên](demo-data-and-candidate-gate.md) | Tool PG17 tạo 100 sản phẩm/120 hóa đơn, BC-02/03/06, dump/restore và job package phụ thuộc browser/regression/demo PASS | Dữ liệu giả lập; c4efad30 đã xác minh seed/restore31 bảng và gói candidate cũ; [index](../06-testing/test-reports/evidence/README.md). Runner ownership/policy remediation cần CI mới; package chưa thay CD/HTTPS hoặc quyền release |
| [Supabase read-only smoke](supabase-smoke-ci.md) | SELECT/EF, role guard, PostgreSQL TLS VerifyFull | Dùng bằng chứng có ngày/SHA trong report; không thay nghiệp vụ ghi, web HTTPS hoặc deploy |
| [Runtime setup](../05-implementation/setup/postgresql-runtime-setup.md) | Cấu hình PostgreSQL/Supabase | Biến runtime `ConnectionStrings__CuaHang`; không đưa credential vào Git |
| [QA acceptance status](../06-testing/qa-acceptance-status-20261128.md) | Implementation evidence, lịch sử và merge/release gates | PR304 đã merge b315; PR308 có snapshot c4efad30: 7 workflow PASS, 11 ZIP được kiểm; remediation HEAD/review riêng, system release HOLD |

Chưa có các tài liệu độc lập `environments.md`, `configuration.md`, `rollback.md` hoặc thư mục release notes trong snapshot đã rà soát; phần cấu hình/rollback hiện nằm trong guide. Hướng dẫn MySQL cũ được lưu tại `docs/archive/mysql-runtime/`, không phải runtime triển khai hiện tại. Không dùng `ConnectionStrings__DefaultConnection` hoặc tên database Aiven MySQL làm cấu hình PostgreSQL.

## Bằng chứng cần hoàn tất khi bàn giao

- [ ] Thành viên chưa tham gia triển khai chạy được hệ thống theo guide từ checkout sạch và ghi SHA/môi trường/kết quả.
- [ ] Có URL HTTPS, certificate/redirect/cookie/config evidence và smoke/UAT trên staging được duyệt.
- [ ] Required checks, môi trường/approvals và browser-before-deploy gate được owner cấu hình/xác minh.
- [ ] Có backup/recovery phù hợp dữ liệu demo/release và schema adoption được phê duyệt.
- [ ] Có release notes và kế hoạch rollback gắn phiên bản phát hành.

CI xanh hoặc việc có runbook không tự hoàn tất các checkbox trên.
