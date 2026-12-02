# 04 — Thiết kế hệ thống

> **Trục chính:** 01 Khảo sát → 02 Định nghĩa sản phẩm → 03 Yêu cầu → **04 Thiết kế** → 05 Hiện thực → 06 Kiểm thử → 07 Triển khai → 08 Nghiệm thu

## Mục đích
Mô tả **hệ thống được thiết kế ra sao** để đáp ứng yêu cầu ở `03`: kiến trúc, cơ sở dữ liệu, hợp đồng API và giao diện.

## Đầu vào → Đầu ra
- **Đầu vào:** SRS, Use Case, MoSCoW, NFR trong `03-requirements/`.
- **Đầu ra cho `05`:** ERD + từ điển dữ liệu, OpenAPI, bản thiết kế UI mà lập trình viên làm theo.

## Cấu trúc thư mục

```
04-system-design/
├── architecture/        Kiến trúc tổng thể, sơ đồ thành phần, quyết định thiết kế (ADR)
├── database/            ERD, từ điển dữ liệu, ghi chú thiết kế — mỗi nhóm module một thư mục con
├── api/                 Hợp đồng API (OpenAPI + đặc tả Markdown)
└── ui/                  Thiết kế giao diện (Figma/SVG)
```

## Hiện trạng kiến trúc và CSDL (cập nhật 30/11, 02/12/2026 – F302-R02, R12, R17 → R19, R22; `develop` `94e59cf`)

**Kiến trúc đang chạy.** Một ứng dụng ASP.NET Core (.NET 10), dạng **modular monolith** – không phải microservices:
- Module nằm trong `src/ConvenienceStore.Web/Modules/`.
- Giao diện chủ yếu là trang Razor MVC (ADR-002), kèm một số REST API (xem `api/DOI-CHIEU-API-CODE_30-11-2026.md`, 57 thao tác).
- Nghiệp vụ nằm ở các lớp dịch vụ.
- Truy cập dữ liệu: EF Core + Npgsql, một `CuaHangDbContext`.
- CSDL: PostgreSQL 17, schema `smartmart`, đặt trên Supabase (ADR-003).

Các sơ đồ sequence (ví dụ KHO-04, NH-06) đã đổi nhãn CSDL sang PostgreSQL. Đổi nhãn không tự chứng minh mọi bước khớp code.

**CSDL – nguồn hiện hành:**

| Nội dung | Nguồn | Trạng thái |
|---|---|---|
| Cấu trúc 31 bảng, 3 view, ràng buộc, trigger | `src/ConvenienceStore.Web/Data/Migrations/Sql/PostgreSqlBaseline.sql` (#286), `tests/ConvenienceStore.Web.Tests/PostgreSql/supabase-schema-contract.json` | Hiện hành. Biên bản duyệt cấu trúc: `docs/quan-ly/T9-duyet-csdl-PostgreSqlBaseline_28-11-2026.md` |
| Ánh xạ thực thể ↔ bảng | `supabase-entity-mapping-20261123.md` | Hiện hành (đọc catalog) |
| CHECK bổ sung DB-05 | `database/db-05-business-check-constraints.md`; migration `20261129123820_AddBusinessCheckConstraints` (#310, đã gộp 01/12) | 6 CHECK; TO-BE 95 CHECK, 209 ràng buộc. Chưa áp dụng trên Supabase Live |
| Áp dụng baseline lên Supabase (DB-06) | ADR-003 mục 7.1 | **PENDING / HOLD** – chủ CSDL (#2) thiết kế, diễn tập |
| Quyền, RLS | `database/security-contract/` (#300, AS-IS); `security-contract/d5-loyalty-freeze/` (#306, đã gộp thiết kế 01/12: Core A và B2 có điều kiện, B1/B3 HOLD) | Thiết kế, **chưa áp dụng**, chờ người có thẩm quyền duyệt |
| **ERD và từ điển dữ liệu hợp nhất 31 bảng PostgreSQL** | Chưa có | **PENDING** – chủ tài liệu: chủ CSDL (#2), theo phân công của #5; #1 không tự thiết kế schema. Các ERD/từ điển theo module bên dưới viết cho MySQL (giai đoạn 3) cùng phần bổ sung 23/11; dùng để tham khảo, đối chiếu với baseline khi cần |

Schema contract JSON không thay cho ERD/từ điển dữ liệu đầy đủ.

## Tài liệu hiện có

| Tài liệu | Mô tả | Module |
|---|---|---|
| [`supabase-entity-mapping-20261123.md`](supabase-entity-mapping-20261123.md) | Ánh xạ 31 bảng Supabase từ catalog thật; chỉ đọc đã xác minh, chuyển SQL/E2E còn chờ | Toàn hệ thống |
| [`database/product-purchase/`](database/product-purchase/) | T3-09 — ERD, từ điển dữ liệu, ghi chú thiết kế Sản phẩm & Nhập hàng | SP, NH, KHO |
| [`database/invoice-returns/`](database/invoice-returns/) | Issue #9 — ERD (drawio/mmd/dot/svg), từ điển dữ liệu Hóa đơn & Đổi trả | POS, DT |
| [`database/reconciliation-20261123/`](database/reconciliation-20261123/) | Đối chiếu ba migration với schema/ERD/SRS; ERD bổ sung, từ điển và DDL tham chiếu **chờ duyệt** | POS, DT, BC, CSDL |
| [`database/cash-promotion-20261123.md`](database/cash-promotion-20261123.md) | Đề xuất sửa đồng bộ hủy hóa đơn/quỹ, chốt số dư và lưu ảnh KM; hai migration mới **chờ duyệt** | POS, DT, KM |
| [`database/customers-promotions/`](database/customers-promotions/README.md) | ERD KH/KM, quan hệ điểm và snapshot, phần thiết kế #251; đang review | KH, KM |
| [`sequences/kh06-bc08.md`](sequences/kh06-bc08.md) | Sequence KH-06/POS-07 và BC-08 theo mã thực tế; #252 | KH, POS, BC |
| [`api/week8-reports-promotions.md`](api/week8-reports-promotions.md) | Hợp đồng tuần 8 và OpenAPI JSON cho KM-05/06, BC-09..11 | KM, BC |
| [`api/pos-dt.openapi.yaml`](api/pos-dt.openapi.yaml) | T3-14 — OpenAPI POS và Đổi trả | POS, DT |
| [`api/openapi-report-customer-promotion.yaml`](api/openapi-report-customer-promotion.yaml) | OpenAPI Báo cáo, Khách hàng, Khuyến mãi – **thiết kế lịch sử, không phải hợp đồng hiện hành** | BC, KH, KM |
| [`api/products.md`](api/products.md) | Hợp đồng REST hiện hành SP (13 thao tác sản phẩm, 7 thao tác danh mục) | SP |
| [`api/DOI-CHIEU-API-CODE_30-11-2026.md`](api/DOI-CHIEU-API-CODE_30-11-2026.md) | Đối chiếu 57 thao tác API trong code với tài liệu | Toàn hệ thống |
| [`api/sales.md`](api/sales.md) | T3-14 — Bản gộp hợp đồng API POS + DT + phối hợp AUTH | POS, DT |
| [`api/returns.md`](api/returns.md) | T3-14 — Hợp đồng API Đổi trả | DT |
| [`api/PHOI_HOP_AUTH_POS03_POS04.md`](api/PHOI_HOP_AUTH_POS03_POS04.md) | Thống nhất POS-03/POS-04 với AUTH/KH/KM | POS, AUTH, KH, KM |
| [`ui/QuickMart_UI.zip`](ui/QuickMart_UI.zip) | Bộ SVG giao diện Figma (bản gốc + thư mục `Nang_Cap`) | Toàn hệ thống |

## Việc nên làm tiếp
- Thêm `architecture/overview.md` mô tả kiến trúc ASP.NET Core MVC theo module (`src/ConvenienceStore.Web/Modules/*`) và nguồn dữ liệu PostgreSQL 17 (ADR-003).
- `api/sales.md` hiện là bản gộp: chép lại nguyên văn `pos-dt.openapi.yaml` (không nằm trong khối code), `returns.md`, hợp đồng POS và `PHOI_HOP_AUTH_POS03_POS04.md`. Nên tách phần hợp đồng POS thành `api/pos.md` và bỏ phần trùng, để mỗi nội dung chỉ có một bản chính.
- Cân nhắc giải nén `ui/QuickMart_UI.zip` thành thư mục `ui/` để xem trực tiếp trên GitHub và review được thay đổi.
- Thêm `database/` cho các module còn thiếu (KH, KM, BC, AUTH) nếu có ERD riêng.

## Tiêu chí hoàn thành
- [ ] Mỗi mã chức năng MVP trong `03` có thiết kế tương ứng (bảng, endpoint, màn hình).
- [ ] Thay đổi CSDL đi kèm migration và được #1 duyệt (theo checklist PR).
