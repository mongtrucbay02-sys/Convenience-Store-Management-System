# Hồ sơ thiết kế D5 V2 — Dừng tích điểm và bảo toàn lịch sử

**Trạng thái:** Đề xuất thiết kế đã chỉnh sửa (REMEDIATED DESIGN PROPOSAL) / Chưa áp dụng (NOT APPLIED) / Chờ người có thẩm quyền phê duyệt (HUMAN APPROVAL REQUIRED).
Issue liên quan: #293, #257, #266, #305. Phụ trách: Yến. Chỉ thiết kế, không tạo migration hay thay đổi môi trường live. Baseline lịch sử: develop f102268690e5ae22a571c71e9c4a887ab2258ca9; PR #305 tại 8284f5450a38454cb6202f9b2a5d2f6c0ead447c. Nhánh tài liệu đã đồng bộ develop b3159dd817cd17b0a67c9f93a713def62429344a tại merge commit 467f0d08a5e85e261d7b68e327d3caff41c00c94. Không thay baseline JSON/checksum. Snapshot phụ thuộc tại review B03.9: #305 HEAD 05a38051a3834c32765d7864b3e85afccbe3ffb7 (OPEN, không draft, chưa merge); #301 HEAD 50fa5ac4eae87381d58fa7ebf619a8f0f8429676 (OPEN, Markdown scope, Word/PDF chưa đồng bộ). Chưa audit đầy đủ B02 hoặc xác nhận KH-06 đã tắt live.

## Thứ tự đọc
- [D5-01 — Đường cơ sở thực tế](D5-01-baseline.md)
- [D5-02 — Hợp đồng bảo mật](D5-02-security-contract-v2.md)
- [D5-03 — Ma trận ACL](D5-03-acl-matrix.csv)
- [D5-04 — Thiết kế RLS](D5-04-rls-design.md)
- [D5-05 — Bất biến và nghiệm thu](D5-05-invariants.md)
- [D5-06 — Hợp đồng hoàn tác](D5-06-rollback-contract.md)
- [D5-07 — Hồ sơ quyết định và findings](D5-07-design-decision-record.md)

## Các điều kiện chuyển giai đoạn
D5-B01 đã lưu bằng chứng. B02 chờ bằng chứng độc lập về sửa backend theo hướng fail-closed và seed. B03.7 đã review tại 178ad271; B03.7.1 đã chuẩn bị tài liệu sửa findings; B03.9 đồng bộ develop và làm rõ RV01/RV02/RV05/RV06/RV07, chờ review độc lập đúng HEAD cuối. Đề xuất A+B2 có điều kiện, B1/B3 HOLD. B04 chờ script triển khai và assertions; B05 chờ kiểm thử cô lập bằng đúng role; B06 chờ sao lưu/khôi phục và phê duyệt; B07 chờ triển khai live; B08 chờ nghiệm thu. Không đóng #293/#266. Theo baseline đã lưu, KH-06 trên live vẫn bật.

## Yêu cầu review
Yến (tác giả): ACL/RLS, danh tính triển khai và giải trình; Trung: review độc lập và quyết định design/merge, phối hợp Hoài về POS/DT và seed/repair; Huy: kiểm thử cô lập, sao lưu/khôi phục; Thăng: SRS và phạm vi phát hành; Trang: UI. Chưa có xác nhận độc lập; không tự approve. Merge tài liệu không cấp quyền rollout. Đây là đề xuất phối hợp, không thay đổi assignee của issue.

Tài liệu tham khảo: [RLS PostgreSQL 17](https://www.postgresql.org/docs/17/ddl-rowsecurity.html), [CREATE POLICY](https://www.postgresql.org/docs/17/sql-createpolicy.html), [Quyền truy cập](https://www.postgresql.org/docs/17/ddl-priv.html), [Khóa tường minh](https://www.postgresql.org/docs/17/explicit-locking.html), [RLS Supabase](https://supabase.com/docs/guides/database/postgres/row-level-security). Thiết kế có AI hỗ trợ; ghi nhật ký theo quy định repository trước merge.

## Cách đọc ma trận ACL
CSV giữ nguyên tên cột và mã trạng thái kỹ thuật để truy vết: `as_is_direct_acl` là quyền cấp trực tiếp hiện tại; `as_is_effective_acl` là quyền hiệu lực hiện tại (NOT_VERIFIED: chưa xác minh đầy đủ trong baseline đã lưu); `target_effective_acl_A_B2` là quyền hiệu lực mục tiêu A+B2; `decision` là quyết định; `verification_status` là trạng thái kiểm chứng. KEEP: giữ nguyên; B1_HOLD_KEEP: hoãn B1; A_REQUIRED_B2_CONDITIONAL: A bắt buộc, B2 có điều kiện; DIRECT_MATCH_EFFECTIVE_PENDING: quyền trực tiếp khớp, chờ kiểm chứng quyền hiệu lực; NONE: không có quyền trực tiếp. B04 phải hiện thực hóa assertions; B05 phải chứng minh hành vi. Bản sửa này không đồng nghĩa phê duyệt phạm vi hoặc triển khai live.
