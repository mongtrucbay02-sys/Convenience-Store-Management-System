# Đối chiếu tài liệu API với code (cập nhật 30/11/2026)

Rà soát lần đầu 28/11/2026, sửa lại 30/11/2026 (F302-R08 → R10), **cập nhật 02/12/2026** (F302-R20) · #1 Phạm Gia Thăng (phần tài liệu API theo phân công của #5).

- **Code đối chiếu:** `develop` `94e59cf` (02/12, sau #305, #306, #310): 50 tệp controller, **57 thao tác**. Kết quả giống hệt tại `b3159dd` và `cc20336` (không thêm, không bớt thao tác nào).
- **Cách đếm:** liệt kê mọi controller có `[Route("api/...")]` (kể cả phần `partial` `AccountsController.QuanTri.cs`), ghép route lớp với từng `[HttpGet/Post/Put/Patch/Delete]`. Phần `partial` lấy route của lớp chính.
- **Cách so với tài liệu:** đường dẫn đầy đủ = `servers.url` + `paths` (ví dụ `servers.url: /api` + `/reports/dashboard` = `/api/reports/dashboard`). So khớp theo **đường dẫn + phương thức**. Lược đồ dữ liệu, mã lỗi và quyền chưa đối chiếu từng trường.
- Chưa chạy trình kiểm tra cú pháp OpenAPI. Bảng này không phải nghiệm thu API.

**Sửa so với bản 28/11.** Bản 28/11 ghi "36 thao tác" và cho rằng SP-01 → 06 chỉ làm bằng trang MVC. Đếm lại từ code: **57 thao tác**. Bản cũ sót:
- 11 thao tác `/api/v1/products`;
- 6 thao tác ghi/xóa/ẩn danh mục;
- các thao tác `PUT/lock/unlock/reset-password` tài khoản nằm ở tệp `partial`.

Bản cũ cũng đánh dấu sai (❌) `GET /api/reports/dashboard` và các API khuyến mãi là "thiếu tiền tố `/api`", vì không cộng `servers.url`.

## 1. Thao tác API có trong code (57)

| Nhóm | Thao tác trong code | Số | Tài liệu | Khớp đường dẫn + phương thức |
| --- | --- | --- | --- | --- |
| AUTH | `POST /api/v1/auth/login`, `logout`, `change-password` | 3 | `openapi-auth.yaml` | ✅ |
| AUTH | `GET, POST /api/v1/accounts`; `GET, PUT /api/v1/accounts/{id}`; `POST …/{id}/lock`, `unlock`, `reset-password`; `PUT …/{id}/role`; `GET /api/v1/roles` | 9 | `openapi-auth.yaml` | ✅ |
| SP | `GET /api/v1/categories` | 1 | `sp-07-categories.md`, `products.md` | ✅ |
| SP | `POST /api/v1/categories`; `GET, PUT, DELETE /api/v1/categories/{id}`; `GET …/{id}/removal`; `POST …/{id}/hide` | 6 | `products.md` (SP-08, SP-09) | ✅ |
| SP | `GET, POST /api/v1/products`; `GET, PUT, DELETE /api/v1/products/{id}`; `POST …/{id}/image`; `GET, POST …/{id}/prices`; `GET …/prices/{priceId}`; `POST …/prices/{priceId}/cancel`; `GET …/{id}/lifecycle`; `POST …/{id}/discontinue`, `reactivate` | 13 | `products.md` (SP-01 → 06) | ✅ |
| POS | `GET /api/v1/invoices/{id}`, `GET /api/v1/invoices/{id}/print` | 2 | `pos-dt.openapi.yaml` (`servers.url: /api/v1`) | ✅ đường dẫn + phương thức. Tệp là thiết kế giai đoạn 3; nội dung phản hồi chưa đối chiếu |
| DT | `GET /api/v1/returns/invoice-lookup` | 1 | `returns-lookup.openapi.yaml` | ✅ |
| DT | `GET /api/v1/returns/{id}`, `POST /api/v1/returns` | 2 | `pos-dt.openapi.yaml`; `POST` còn có ở `returns.md` | ✅ đường dẫn + phương thức (thiết kế giai đoạn 3) |
| DT | `POST /api/v1/returns/preview`, `GET /api/v1/returns/invoices/{invoiceId}` | 2 | Không có | ❌ chưa có tài liệu |
| BC | `GET /api/reports/dashboard`, `purchases`, `gross-profit` | 3 | `openapi-report-customer-promotion.yaml` (`servers.url: /api`) | ✅ đường dẫn (tệp là thiết kế lịch sử, xem mục 3) |
| BC | `GET /api/reports/revenue`, `products`, `categories`, `cashiers`, `inventory` | 5 | Không có | ❌ thiết kế cũ dùng `revenue-by-time`, `revenue-by-product`; chưa có tài liệu cho `categories`, `cashiers`, `inventory` |
| BC | `GET /api/reports/returns`, `customers`, `promotions` | 3 | `week8-reports-promotions.openapi.json` | ✅ |
| KM | `GET, POST /api/promotions`; `GET, PATCH /api/promotions/{id}`; `PUT /api/promotions/{id}/status` | 5 | `openapi-report-customer-promotion.yaml` (`servers.url: /api`) | ✅ đường dẫn; nội dung chưa đối chiếu |
| KM | `GET /api/promotions/{id}/usage`, `DELETE /api/promotions/{id}` | 2 | `week8-reports-promotions.openapi.json` | ✅ (thiết kế cũ ghi `…/usages`, khác tên) |
| | **Tổng** | **57** | | **50 ✅ · 7 ❌** (5 BC, 2 DT) |

✅ ở đây chỉ nghĩa là **khớp đường dẫn + phương thức**. Chưa đối chiếu lược đồ, mã trạng thái và quyền. Bản 30/11 xếp 6 thao tác POS/DT vào "⚠️ cần đối chiếu"; ngày 02/12 đã đối chiếu từng thao tác như hai dòng DT ở trên.

Quy ước tiền tố: AUTH, SP, POS, DT dùng `/api/v1`; BC và KM dùng `/api` (không có `v1`). Đây là lệch so với `API_CONVENTIONS.md`, nhưng không phải lỗi đường dẫn trong tài liệu.

## 2. Tài liệu mô tả thao tác không có trong code

| Tệp | Thao tác không có trong code | Ghi chú |
| --- | --- | --- |
| `openapi-auth.yaml` | `GET /me`, `PUT /me` (AUTH-04) | **AUTH-04 CUT, không thuộc bản nộp** – #5 quyết định chính thức ngày 30/11 tại [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7284174177). Giữ mô tả làm thiết kế lịch sử, không hiện thực |
| `pos-dt.openapi.yaml`, `sales.md`, `returns.md` | Giỏ hàng `/api/v1/carts…`; `GET /invoices`; `POST /invoices/{id}/cancel`; `GET /returns`; `/returns/{id}/exchange`, `refund`, `process-stock`, `approve`, `print`; `/return-policies…` | POS và phần lớn DT làm bằng trang Razor MVC (ADR-002); `POS08-mvc-contract.md` mô tả đúng POS-08. DT-03, DT-06, DT-08 đã cắt (#257). PR #307 (OPEN, chưa gộp) đề xuất chặn phiếu cần duyệt bằng mã 422 trước khi ghi; chỉ ghi vào tài liệu sau khi #307 được gộp |
| `openapi-report-customer-promotion.yaml` | `/customers…`, `/customers/{id}/point-adjustments`, `/loyalty-settings…`, `/promotions/evaluate`, `/promotions/{id}/usages` (code dùng `/usage`), tên báo cáo cũ `revenue-by-time`, `revenue-by-product` | Thiết kế lịch sử (mục 3). Khách hàng làm bằng MVC; KH-07 cắt, KH-08 khóa, KH-06 tạm tắt theo #257 |

## 3. Trạng thái các tệp API

| Tệp | Trạng thái |
| --- | --- |
| `openapi-auth.yaml` | Hợp đồng hiện hành cho 12 thao tác AUTH; `/me` là thiết kế AUTH-04 đã cắt |
| `products.md`, `sp-07-categories.md` | Hợp đồng hiện hành cho 20 thao tác SP (REST). Một số màn hình SP còn có trang MVC riêng |
| `returns-lookup.openapi.yaml`, `returns.md` | Hiện hành một phần cho DT |
| `week8-reports-promotions.openapi.json` | Hiện hành cho 5 thao tác BC/KM tuần 8 |
| `openapi-report-customer-promotion.yaml` | **HISTORICAL DESIGN – không phải hợp đồng API hiện hành** (F302-R09). Bản nháp giai đoạn 3 (#5, 23/10), được khôi phục ngày 28/11 sau khi bị hỏng ở commit `12b6415`. Giữ nguyên nội dung lịch sử, không dùng làm căn cứ kích hoạt lại endpoint |
| `pos-dt.openapi.yaml`, `sales.md` | Thiết kế giai đoạn 3 khi còn định làm SPA; không mô tả hệ thống hiện tại |

## 4. Đề nghị (không tự sửa – thuộc chủ tài liệu)

| Việc | Người |
| --- | --- |
| Viết tài liệu cho 5 API BC ở mục 1 dòng ❌ (`revenue`, `products`, `categories`, `cashiers`, `inventory`) | #5 |
| Bổ sung tài liệu `POST /api/v1/returns/preview`, `GET /api/v1/returns/invoices/{invoiceId}` | #3 |
| Ghi đầu `pos-dt.openapi.yaml`, `sales.md`: "thiết kế giai đoạn 3; POS hiện thực bằng MVC" | #3 |
| Thống nhất tiền tố `/api/v1` cho BC, KM (sau bảo vệ, vì đổi đường dẫn ảnh hưởng giao diện) | #5 |
