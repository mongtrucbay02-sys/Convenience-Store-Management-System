# database/

Script CSDL PostgreSQL 17 của SmartMart (schema `smartmart` trên Supabase). Thiết kế chi tiết (ERD, từ điển dữ liệu, ràng buộc, RLS) ở [docs/04-system-design/database](../docs/04-system-design/database/).

| Tệp | Nội dung | Ai dùng |
|---|---|---|
| `schema_postgresql.sql` | Toàn bộ cấu trúc: 31 bảng, 3 view, trigger, ràng buộc CHECK, chỉ mục | Test tích hợp dựng CSDL tạm; tool `DemoData` |
| `seed_postgresql_reference.sql` | Dữ liệu tham chiếu (vai trò, chính sách đổi trả, quy tắc tích điểm, quỹ tiền mặt) | Triển khai lần đầu; test |
| `security/observed-contract.json` | Ảnh chụp quyền (ACL) và chính sách RLS mong đợi của role `smartmart_backend` | Test bảo mật CSDL |

Quy tắc (xem [CONTRIBUTING.md](../CONTRIBUTING.md) mục 4):

- Chỉ người phụ trách CSDL (#2 Phan Hải Yến) được đổi cấu trúc; thay đổi đi qua migration EF Core trong `src/ConvenienceStore.Web/Data/Migrations` và cập nhật `schema_postgresql.sql` trong cùng PR. CI chặn PR của người khác sửa các tệp này.
- Không chạy script lên Supabase dùng chung khi chưa được duyệt; test tự động chỉ chạy trên PostgreSQL tạm của CI.
