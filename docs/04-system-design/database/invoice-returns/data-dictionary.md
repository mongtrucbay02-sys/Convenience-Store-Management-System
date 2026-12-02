# Data Dictionary – ERD Hóa đơn / Đổi trả

## Bổ sung PostgreSQL DB-05 — 29/11/2026

Phần ERD MySQL bên dưới được giữ làm lịch sử. Các cột PostgreSQL hiện hữu sau đây
đều là bigint, NOT NULL. Đây là **TO-BE của migration**
`20261129123820_AddBusinessCheckConstraints`, chưa áp dụng trên Supabase Live.
Xem [báo cáo DB-05](../db-05-business-check-constraints.md) để phân biệt AS-IS/TO-BE.

| Bảng | CHECK bổ sung | Ý nghĩa |
|---|---|---|
| `ct_gio_hang` | `ck_ctgh_gia_hop_le`: `don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0` | Giá bán dương, bội100; giảm giá không âm |
| `ct_hoa_don` | `ck_cthd_gia_hop_le`: cùng biểu thức trên | Bảo vệ snapshot dòng hóa đơn khi INSERT |
| `ct_phieu_doi_tra` | `ck_ctdt_don_gia_thuc_tra`: `don_gia_thuc_tra >= 0` | Đơn giá thực trả0 được phép ở database; không tự mở rộng luồng trả hàng |

Giữ CHECK cũ về giảm giá không vượt đơn giá, bội100 của giảm giá, tham chiếu khuyến
mãi, số lượng dương; giữ generated columns và trigger append-only. Giảm100% có
thể cho thành tiền dòng0, nhưng đơn giá niêm yết vẫn phải dương. Không thay đổi
cột, FK, index, ACL/RLS hoặc trigger; không cập nhật lại lịch sử hóa đơn/đổi trả.

> **Tài liệu lịch sử (phần MySQL bên dưới).** Phần này ghi lại thời điểm hệ thống còn dùng MySQL (trước 24/11/2026). Từ PR #286 ứng dụng chạy PostgreSQL 17 (`docs/04-system-design/adr/ADR-003-chuyen-csdl-postgresql-supabase.md`); số liệu test, kiểu dữ liệu và câu lệnh MySQL trong tệp này không áp dụng cho bản hiện tại. *(Bổ sung 30/11/2026, F302-R03)* Ghi chú này chỉ áp dụng cho **kết quả chạy và chi tiết schema MySQL**. Yêu cầu nghiệp vụ và ca kiểm thử trong tệp vẫn có thể còn hiệu lực; muốn dùng làm bằng chứng phải chạy lại trên PostgreSQL 17. Phần nào trong tệp đã có bằng chứng PostgreSQL thì ghi rõ commit/run tại phần đó. Mục "Bổ sung PostgreSQL DB-05" phía trên là nội dung PostgreSQL hiện hành (TO-BE của migration, chưa áp dụng trên Supabase Live).

> Thiết kế đề xuất cho Issue #9; chưa phải schema đã được nhóm duyệt. Kiểu dữ liệu tham chiếu MySQL theo ERD sản phẩm/nhập hàng trong ảnh.

## USERS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `username` | `VARCHAR(100)` | UK |

## CUSTOMERS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `phone` | `VARCHAR(30)` | UK |

## PRODUCTS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `name` | `VARCHAR(200)` | — |

## INVOICES

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `invoice_code` | `VARCHAR(50)` | UK |
| `cashier_id` | `BIGINT UNSIGNED` | FK USERS |
| `customer_id` | `BIGINT UNSIGNED NULL` | FK CUSTOMERS |
| `subtotal` | `BIGINT UNSIGNED` | — |
| `discount_total` | `BIGINT UNSIGNED` | — |
| `total_amount` | `BIGINT UNSIGNED` | — |
| `status` | `VARCHAR(20)` | — |
| `created_at` | `DATETIME(6)` | — |

## INVOICE_DETAILS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `invoice_id` | `BIGINT UNSIGNED` | FK INVOICES |
| `product_id` | `BIGINT UNSIGNED` | FK PRODUCTS |
| `quantity` | `INT UNSIGNED` | — |
| `unit_price` | `BIGINT UNSIGNED` | — |
| `discount_amount` | `BIGINT UNSIGNED` | — |
| `line_total` | `BIGINT UNSIGNED` | — |

## CASH_TRANSACTIONS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `invoice_id` | `BIGINT UNSIGNED` | FK INVOICES |
| `return_id` | `BIGINT UNSIGNED NULL` | FK RETURNS |
| `transaction_type` | `VARCHAR(20)` | — |
| `amount` | `BIGINT UNSIGNED` | — |
| `cash_received` | `BIGINT UNSIGNED NULL` | — |
| `change_amount` | `BIGINT UNSIGNED NULL` | — |
| `created_at` | `DATETIME(6)` | — |

## RETURNS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `return_code` | `VARCHAR(50)` | UK |
| `invoice_id` | `BIGINT UNSIGNED` | FK INVOICES |
| `processed_by` | `BIGINT UNSIGNED` | FK USERS |
| `approved_by` | `BIGINT UNSIGNED NULL` | FK USERS |
| `return_type` | `VARCHAR(20)` | — |
| `status` | `VARCHAR(20)` | — |
| `reason` | `TEXT` | — |
| `refund_total` | `BIGINT UNSIGNED` | — |
| `created_at` | `DATETIME(6)` | — |

## RETURN_DETAILS

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `return_id` | `BIGINT UNSIGNED` | FK RETURNS |
| `invoice_detail_id` | `BIGINT UNSIGNED` | FK INVOICE_DETAILS |
| `quantity` | `INT UNSIGNED` | — |
| `refund_unit_price` | `BIGINT UNSIGNED` | — |
| `refund_amount` | `BIGINT UNSIGNED` | — |
| `disposition` | `VARCHAR(20)` | — |

## RETURN_POLICIES

| Cột | Kiểu dữ liệu | Ràng buộc |
|---|---|---|
| `id` | `BIGINT UNSIGNED` | PK |
| `name` | `VARCHAR(100)` | — |
| `return_window_days` | `INT UNSIGNED` | — |
| `approval_threshold` | `BIGINT UNSIGNED` | — |
| `is_active` | `BOOLEAN` | — |
| `effective_from` | `DATETIME(6)` | — |
