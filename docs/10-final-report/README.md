# 10 — Báo cáo cuối kỳ

## Bàn giao QA/DevOps của Huy — snapshot và review

Đã có [DOCX8 trang](qa-deployment-huy-2026-11-29.docx), [PPTX10 slide](slides/qa-deployment-huy-2026-11-29.pptx), [chương Markdown](qa-deployment-chapter-draft.md), [slide outline](qa-slide-outline.md) và [manifest](qa-deliverables-2026-11-29.json). Hai binary giữ số liệu **b3159dd8: 904/904 + Chromium1/1**, có render/layout verification nhưng **chưa human approval**. Thăng cập nhật số liệu sau merge/integration; Trang xác nhận template và native PowerPoint, Huy xác nhận nhật ký cá nhân.

[Nguồn SRS hiện hành ecc72e4 ngày 29/11](../06-testing/test-cases/srs-reference-review-20261129.json) đã được đối chiếu với revision ff68536 trước đó: 27 Must và BM/HN/TC không đổi tiêu chí. Citation/hyperlink trong DOCX và speaker notes PPTX đã chuyển sang ecc72e4; số liệu b315 giữ nguyên, hai file được render lại và manifest ghi hash mới. [Index c4efad30](../06-testing/test-reports/evidence/README.md) chứa evidence PR308 trước remediation; [RV308-08 handoff](../06-testing/pr308-remediation-handoff-20261129.md) ghi phần còn chờ. Release HOLD.

> Khu vực **tổng hợp**: không tạo nội dung mới, mà rút gọn và trích dẫn từ `00`–`09`.

## Mục đích
Nơi chứa báo cáo cuối kỳ, slide bảo vệ và phụ lục nộp kèm.

## Nội dung

| Tài liệu | Mô tả | Trạng thái |
|---|---|---|
| Báo cáo chung và chương QA | Bản nháp báo cáo trong thư mục; DOCX QA8 trang bàn giao riêng | Chưa chốt bản cuối hoặc phê duyệt nội dung |
| `slides/` | Slide thuyết trình bảo vệ | Có bản nháp chung và deck QA10 slide; chờ review/ghép bản cuối |
| `appendices/` | Phụ lục: ERD, OpenAPI, test report, biên bản nghiệm thu (liên kết hoặc bản xuất) | Chưa có |
| `demo.md` | Kịch bản demo và tài khoản demo | Chưa có |

## Dàn ý báo cáo — mỗi chương lấy từ một khu vực

| Chương | Nội dung | Nguồn |
|---|---|---|
| 1. Giới thiệu và quản lý dự án | Bối cảnh, thành viên, kế hoạch, cách làm việc | `00-project-management` |
| 2. Khảo sát hiện trạng | Quy trình hiện tại, vấn đề | `01-survey` |
| 3. Định nghĩa sản phẩm | Tầm nhìn, người dùng, phạm vi MVP | `02-product-definition` |
| 4. Đặc tả yêu cầu | Chức năng, phi chức năng, Use Case, MoSCoW | `03-requirements` |
| 5. Thiết kế hệ thống | Kiến trúc, CSDL, API, giao diện | `04-system-design` |
| 6. Hiện thực | Công nghệ, cấu trúc mã nguồn, module đã làm | `05-implementation` |
| 7. Kiểm thử | Chiến lược, kết quả, lỗi tồn đọng | `06-testing` |
| 8. Triển khai | Môi trường, cách triển khai | `07-deployment` |
| 9. Nghiệm thu và đánh giá | Kết quả UAT, mức đáp ứng so với khảo sát | `08-validation` |
| 10. Sử dụng AI | Phạm vi dùng AI, kiểm chứng, bài học | `09-ai-usage` |
| 11. Kết luận và hướng phát triển | Tổng kết, việc sau MVP | Tổng hợp |
| Phụ lục | Ma trận truy vết, ERD, OpenAPI | `00`, `04` |

## Tiêu chí hoàn thành
- [ ] Mọi số liệu/kết luận trong báo cáo dẫn được về tài liệu gốc trong `00`–`09`.
- [ ] Ma trận truy vết đầy đủ được đưa vào phụ lục.
