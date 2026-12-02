# 04 — Thiết kế hệ thống

Hệ thống được thiết kế ra sao để đáp ứng yêu cầu ở [`03`](../03-requirements/README.md). Đầu ra là đầu vào cho lập trình ở `05`.

| Thư mục / tài liệu | Nội dung |
|---|---|
| [architecture.md](architecture.md) | **Kiến trúc tổng thể**: modular monolith, cấu trúc thư mục, danh sách module, quy ước, luồng POS-07, bảo mật, lý do không dùng microservices |
| [adr/](adr/) | Quyết định kiến trúc: ADR-001 tech stack · ADR-002 giao diện Razor MVC · ADR-003 PostgreSQL/Supabase |
| [database/](database/) | ERD và từ điển dữ liệu theo nhóm bảng (sản phẩm – nhập hàng, hóa đơn – đổi trả, khách hàng – khuyến mãi), ràng buộc nghiệp vụ DB-05, hợp đồng bảo mật (RLS/ACL), hướng dẫn migration PostgreSQL |
| [api/](api/) | Quy ước REST (`API_CONVENTIONS.md`), hợp đồng từng module (Markdown + OpenAPI), đối chiếu API ↔ code |
| [sequences/](sequences/) | Sequence diagram: POS-07 hoàn tất đơn, NH-06 xác nhận nhập kho, KHO-04 duyệt kiểm kê, KH-06/BC-08 |
| [ui/](ui/) | Mockup giao diện (Figma/SVG), hướng dẫn thiết kế |
| [supabase-entity-mapping-20261123.md](supabase-entity-mapping-20261123.md) | Ánh xạ entity C# ↔ 31 bảng Supabase |

Script CSDL thực thi (schema, seed) ở [`/database`](../../database/README.md). Mọi thay đổi cấu trúc CSDL chỉ do #2 thực hiện qua migration (CONTRIBUTING mục 4).
