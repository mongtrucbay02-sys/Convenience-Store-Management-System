# 07 — Triển khai

| Tài liệu | Nội dung |
|---|---|
| [deployment-guide.md](deployment-guide.md) | Hướng dẫn chạy/triển khai ứng dụng với Supabase |
| [postgresql-publish.md](postgresql-publish.md) | `dotnet publish` và cấu hình runtime PostgreSQL |
| [backup-restore.md](backup-restore.md) | Sao lưu và khôi phục CSDL |
| [loyalty-freeze-rollout-20261129.md](loyalty-freeze-rollout-20261129.md) | Kịch bản SQL đóng băng điều chỉnh điểm thủ công (KH-08); test đọc khối SQL trong tệp này |

## Phát hành

Bản phát hành được tạo tự động bởi [`release.yml`](../../.github/workflows/release.yml) khi đẩy tag `vX.Y.Z` lên `main`: build Release, `dotnet publish`, đóng gói `smartmart-vX.Y.Z.zip` và tạo GitHub Release (quy trình ở [00 §3.3](../00-project-management/README.md#33-release)).

Hiện trạng: ứng dụng chạy bằng `dotnet run` hoặc gói publish, kết nối Supabase qua biến môi trường; **chưa có bản web công khai HTTPS** (quyết định ở #257, issue #242 không thực hiện trong phạm vi môn học).
