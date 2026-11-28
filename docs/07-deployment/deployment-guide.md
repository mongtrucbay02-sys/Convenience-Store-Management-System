# Deployment guide — #242

**Đã có quy trình; deployment HTTPS/staging/production chưa được xác minh.** Tài liệu này không ghi nhận một lần triển khai đã hoàn thành.

## 1. Điều kiện đầu vào

Owner xác nhận host/domain, .NET 10 runtime, PostgreSQL 17 private backend login, secret manager, TLS, release SHA, schema/adoption plan và cửa sổ rollout. Xem [PostgreSQL migrations/adoption](../db/POSTGRESQL-MIGRATIONS.md), [publish guide](postgresql-publish.md) và [runtime setup](../05-implementation/setup/postgresql-runtime-setup.md).

Implementation sửa RV304 đã được kiểm tại source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`: [CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725) **904/904 PASS**, [artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350); browser/NFR/baseline restore/isolation/guard cũng PASS trong [QA status](../06-testing/qa-acceptance-status-20261128.md). Đây là evidence cho implementation SHA, không tự là release approval hoặc PASS của commit tài liệu về sau. Latest PR HEAD theo bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304); release candidate cần đúng source/checkout, artifact/checksum và reviewer.

## 2. Build và release

1. Tích hợp/review candidate, chạy SmartMart CI, schema/secret guard và các workflow QA liên quan trên chính revision đó; kiểm TRX, test totals và artifact. Browser [qa-browser-e2e.yml](../../.github/workflows/qa-browser-e2e.yml) đã tồn tại và chạy một happy path. Owner phải cấu hình/kiểm tra required checks và browser-before-deployment gate; chưa có bằng chứng deploy job đang cưỡng chế gate.
2. Có backup và restore evidence phù hợp dữ liệu release theo [runbook](backup-restore.md). Rehearsal baseline/reference không đủ thay demo/owner/ACL recovery. Supabase baseline adoption #283 cần approval; không apply initial baseline vào schema hiện có. Ứng dụng không auto-migrate; owner áp dụng migration đã duyệt theo kế hoạch riêng.
3. Từ checkout sạch đúng SHA, restore/publish Release và kiểm tra dependency/config output:

```sh
dotnet restore ConvenienceStoreManagement.slnx
dotnet publish src/ConvenienceStore.Web/ConvenienceStore.Web.csproj -c Release -o artifacts/publish --no-restore
pwsh -NoProfile -File scripts/ci/verify-postgresql-runtime.ps1 -PublishPath artifacts/publish
```

4. Đặt `ConnectionStrings__CuaHang` qua secret manager với backend role riêng, xác minh PostgreSQL TLS `VerifyFull`/CA/hostname theo hướng dẫn hiện tại. Đặt `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_URLS=http://127.0.0.1:5292`; không đưa secret vào Git hoặc `wwwroot`. Chạy `dotnet ConvenienceStore.Web.dll` dưới service account không đặc quyền/process manager.
5. Cấu hình reverse proxy với domain certificate hợp lệ, redirect HTTP → HTTPS, app port loopback, trusted forwarded headers và secure session cookies phù hợp hosting. Web HTTPS và PostgreSQL TLS là hai kiểm tra khác nhau. Không mở database cho browser.
6. Smoke/UAT trên staging được duyệt: login/session/role denial, POS, đổi trả trong scope, kho và reports; ghi URL, certificate/redirect, log, expected/actual, source/config SHA và reviewer. Kiểm thử freeze dựa trên code đã tích hợp, không dựa vào quyết định scope hoặc PR còn Draft. Chuyển tài khoản demo qua kênh được duyệt, không ghi mật khẩu công khai.
7. Chỉ bàn giao/phát hành sau khi tất cả release gates được owner/reviewer chấp thuận.

## 3. Rollback và bàn giao

Nếu lỗi ứng dụng, quay về publish artifact/config bất biến đã lưu của phiên bản trước; ghi thời điểm, SHA và smoke sau rollback. Rollback dữ liệu/migration chỉ theo kế hoạch owner đã duyệt và backup/recovery tương ứng, không tự reset schema.

Bằng chứng bàn giao phải gồm release/source/checkout SHA, artifact/checksum, deployment URL/môi trường, config revision đã redact, timestamps, smoke/UAT, backup/recovery, rollback rehearsal và reviewer. Thành viên chưa tham gia triển khai cần làm theo guide từ checkout sạch và ghi kết quả; tiêu chí này chưa được xác minh.

## 4. Gate còn mở

[QA acceptance status](../06-testing/qa-acceptance-status-20261128.md) là điểm đối chiếu merge RV304-01…06 và release. Corrections QA đã có CI tại 9460e39; latest-head checks và reviewer decision theo PR body; **release HOLD** chờ official Must/WR-06–10/TO-BE/freeze, NFR/UAT, demo recovery, schema adoption, required checks, host/DNS/HTTPS và sign-off. Runbook hoặc CI xanh không tự tạo staging, cho phép migration hay đóng issue.

Các mốc 877/885 PASS và publish/smoke cũ được giữ ở report có ngày/SHA; không dùng thay kết quả revision/deployment mới. Không có thao tác deploy hoặc ghi shared Supabase được thực hiện bởi tài liệu này.
