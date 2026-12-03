# 10 — Báo cáo cuối kỳ

Khu vực tổng hợp: không tạo nội dung mới, mà trích từ `00`–`09`.

| Tài liệu | Nội dung |
|---|---|
| [bao-cao-cuoi-ky.md](bao-cao-cuoi-ky.md) | Nội dung báo cáo dạng Markdown theo 5 mục gợi ý của giảng viên, **dùng để lưu và truy vết** (link tới tài liệu nguồn, issue, PR). Không thay thế bản nộp |
| [Bao-cao-cuoi-ky_Nhom7_ban-tong-hop_PhamGiaThang_02-12-2026.docx](Bao-cao-cuoi-ky_Nhom7_ban-tong-hop_PhamGiaThang_02-12-2026.docx), [.pdf](Bao-cao-cuoi-ky_Nhom7_ban-tong-hop_PhamGiaThang_02-12-2026.pdf) | **Bản nộp báo cáo cuối kỳ** – xuất từ Google Docs của nhóm, cập nhật đến 02/12/2026 (quyết định của #5 ngày 02/12). #1 Phạm Gia Thăng tổng hợp và viết theo phân công ([issue #257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257)). Đủ 5 mục theo gợi ý của giảng viên; phần từng module soạn từ tài liệu của người phụ trách và do người đó kiểm tra. Số liệu chốt tại tag `v1.0.0`; thay đổi sau tag ghi riêng |
| [slides/](slides/) | **Bộ slide bảo vệ 04/12/2026** ([.pptx](slides/Slide-bao-ve_Nhom7_ban-tong-hop_PhamGiaThang_03-12-2026.pptx), [.pdf](slides/Slide-bao-ve_Nhom7_ban-tong-hop_PhamGiaThang_03-12-2026.pdf)): 32 slide, khoảng 15 phút, 7 phần theo người trình bày, có ghi chú người nói; số liệu chốt tại tag `v1.0.0`, khớp báo cáo bản in. #1 tổng hợp; phần 2–6 soạn từ báo cáo, người trình bày từng phần kiểm tra. Bản cũ: slide tổng quan – phân tích (#1), slide kiểm thử – triển khai (#4) |
| [drafts/](drafts/) | Phần viết riêng của từng thành viên: phân tích thiết kế (#1), SP – NH – KHO (#2), POS – DT (#3), kiểm thử – triển khai (#4), khảo sát – giao diện (#6) |
| [assets/](assets/) | Ảnh repo GitHub cho mục 3.1 (`github/`), ảnh giao diện thật (`ui/`), sơ đồ kiến trúc/ERD/màn hình POS – DT (`pos-dt-240/`) |
| [cau-hoi-du-kien.md](cau-hoi-du-kien.md) | Câu hỏi vấn đáp dự kiến và cách trả lời |
| [doi-chieu-rubric-INFO2005.md](doi-chieu-rubric-INFO2005.md) | Đối chiếu báo cáo, slide, repo với rubric |
| [checklist-nop-cuoi-ky.md](checklist-nop-cuoi-ky.md) | Checklist nộp bài |

## Cấu trúc báo cáo ↔ nguồn

| Mục báo cáo | Nguồn trong repo | Tiêu chí rubric |
|---|---|---|
| 1. Giới thiệu (lý do, vision, ý nghĩa) | `01-survey`, `02-product-definition` | P.2 |
| 2. Phân tích & thiết kế (persona, story, backlog, AC; FR/NFR; kiến trúc, CSDL; thiết kế & lập trình; chất lượng & vận hành) | `02`, `03`, `04`, `05`, `06` | P.2, P.3, P.4 – 20% |
| 3. GitHub & AI (issues, commits, milestones, releases, README; nhật ký AI; phân công) | `00-project-management`, `09-ai-usage`, GitHub | P.1, P.5 – 20% |
| 4. Liên hệ lý thuyết (khái niệm – quyết định – minh chứng – phản biện) | Toàn repo | P.1–P.5 – 30% |
| 5. Kết quả (MVP, đánh giá, hạn chế, hướng phát triển) | `06-testing`, `08-validation`, Release | 30% |

## Trước khi nộp

- [x] Chèn ảnh chụp repo (Issues, Milestones, một PR có review + checks, Releases) vào mục 3.1.
- [ ] Chèn ảnh demo vào mục 5.1 (có sẵn trong `assets/ui`).
- [ ] Mỗi thành viên rà lại dòng của mình ở mục 3.3 và nhật ký AI.
- [x] Release `v1.0.0` đã tạo trên GitHub; số liệu test trong mục 5.2 lấy từ lượt CI của commit được gắn tag.
