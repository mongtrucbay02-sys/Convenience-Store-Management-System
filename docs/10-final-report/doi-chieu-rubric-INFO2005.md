# Đối chiếu báo cáo, slide, repo với tiêu chí chấm INFO2005 (F303-R06)

Soạn 02/12/2026 · #1 Phạm Gia Thăng. Trả lời F303-R06 trong review PR #303.

**Nguồn tiêu chí.** Thư mục tài liệu chung của nhóm, `00_Hoc-phan/`. Các tệp này **không** đưa lên repo vì là tài liệu học phần của giảng viên; dưới đây chỉ tóm tắt.
- `Rubric INFO2005 Công nghệ phần mềm CMCU.docx` (GV phụ trách Trương Anh Hoàng): ma trận nội dung kiểm tra, rubric chấm, yêu cầu chủ đề, gợi ý nội dung báo cáo. Có 3 ảnh chụp cùng nội dung.
- `Project Guidelines-vi.docx`: hướng dẫn dùng AI agent và 12 câu hỏi bảo vệ bắt buộc.
- `Output standard.txt`: mọi đầu ra (thư mục Git, issue, tài liệu, báo cáo) phải thể hiện được các tiêu chí trong hai bảng của rubric.

Bảng này là **đối chiếu của nhóm**, không phải tự chấm điểm. Trạng thái tính tại `develop` `94e59cf` và bản Google Docs ngày 02/12.

## 1. Rubric chấm (100%)

| Tiêu chí | Trọng số | Mức Giỏi yêu cầu (tóm tắt) | Thể hiện ở đâu | Trạng thái 02/12 | Còn thiếu / người làm |
| --- | --- | --- | --- | --- | --- |
| Hình thức báo cáo | 10% | Đúng cấu trúc, định dạng, rõ ràng, không lỗi chính tả | Báo cáo theo đúng 5 mục gợi ý của giảng viên + tài liệu tham khảo | ⏳ | Xóa trang "Hướng dẫn rà soát", các dòng nền vàng, 3 chỗ "[Bổ sung]"; soát chính tả, cập nhật mục lục khi chốt (#1, mỗi thành viên phần mình) |
| Sử dụng GitHub (Issues, Commits, Milestones, Releases, README) | 20% | Issue/milestone đủ, có nhãn và phân công; commit đều; có PR/code review; **có release gắn tag**; README đầy đủ; có kiểm thử | Báo cáo mục 3.1; repo: 46 nhãn, 7 milestone, PR có review, CI 7 workflow, `README.md` | ⚠️ | **Chưa có tag/Release nào** – #5 gắn tag và tạo Release trước 04/12; #1 chụp ảnh repo (issue, milestone, PR có review, trang Releases) chèn vào mục 3.1 |
| Phân tích, thiết kế, kiến trúc, kiểm thử, đảm bảo chất lượng | 20% | Có vision, persona, user story, tiêu chí chấp nhận; giải thích kiến trúc (cloud/microservices/REST); có kiểm thử và báo cáo kiểm thử | Báo cáo 1.2, 2.1–2.5; SRS bản cuối (PR #301); ma trận 27 Must; ADR-001/002/003; test report (#304, #308) | ✅ nội dung / ⏳ review | #301, #302 đang được review; 27/27 Must là SOURCE-MAPPED, chưa ACCEPTED |
| Nội dung báo cáo / chất lượng sản phẩm | 30% | MVP chạy và demo được; liên hệ và phản biện lý thuyết; nhật ký AI (gợi ý – kiểm chứng – tự quyết) | Báo cáo 4 (bảng Sommerville 11 dòng, đủ 5 cột: khái niệm – quyết định – minh chứng – phản biện), 3.2 (nhật ký AI), 5 (kết quả, hạn chế, hướng phát triển); demo chạy trên máy nối Supabase | ⏳ | Ảnh màn hình bản demo (#1); nhật ký AI của mọi thành viên (mỗi người tự ghi); tính năng AI-01 chưa hiện thực – phải nêu rõ |
| Vấn đáp | 20% | Trả lời đúng; giải thích quyết định kỹ thuật và đóng góp cá nhân trên GitHub | `cau-hoi-du-kien.md` (18 câu) | ⏳ | Mỗi thành viên tự chuẩn bị phần mình; xem mục 4 |

## 2. Ma trận nội dung kiểm tra (CLO)

| Phần | CLO | Nội dung | Trọng số | Ở đâu trong báo cáo / slide |
| --- | --- | --- | --- | --- |
| P.1 | CLO1 | Vòng đời sản phẩm, agile, DevOps; tổ chức issue/milestone trên GitHub (Ch.1, 3, 9, 10) | 15% | Báo cáo 3.1, 4 (dòng 9–10); slide phần 5 (#5) |
| P.2 | CLO2 | Vision, persona, scenario, user story, backlog, tiêu chí chấp nhận (Ch.2, 3) | 20% | Báo cáo 1.2, 2.1, 2.2; slide 5–8 (#1) |
| P.3 | CLO3 | Kiến trúc: cloud, microservices, REST, ràng buộc công nghệ (Ch.4, 5, 6) | 15% | Báo cáo 2.3, 4 (dòng 3–5); slide 9–10 (#1) |
| P.4 | CLO4 | Bảo mật, lập trình tin cậy, kiểm thử, code review, quản lý mã nguồn, DevOps (Ch.7–10) | 20% | Báo cáo 2.5, 4 (dòng 6–10); slide phần 6 (#4) |
| P.5 | CLO5 | Làm việc nhóm, kế hoạch, MVP, báo cáo kỹ thuật, bảo vệ; dùng AI có trách nhiệm | 30% | Báo cáo 3.2, 3.3, 5; toàn bộ buổi bảo vệ |

## 3. Gợi ý nội dung báo cáo của giảng viên ↔ mục lục báo cáo

| Gợi ý | Mục trong báo cáo |
| --- | --- |
| 1. Giới thiệu: lý do, mục tiêu – phạm vi (vision), ý nghĩa | 1.1, 1.2, 1.3 |
| 2. Phân tích & thiết kế: persona, scenario, user story, backlog, tiêu chí chấp nhận; yêu cầu chức năng/phi chức năng; kiến trúc, CSDL, ưu nhược điểm công nghệ; thiết kế và lập trình; chất lượng và vận hành | 2.1.1–2.1.4; 2.2.1–2.2.4; 2.3.1–2.3.3; 2.4.1–2.4.6; 2.5 |
| 3. GitHub & AI: cách dùng Issues/Commits/Milestones/Releases/README (kèm ảnh repo); nhật ký AI; bảng phân công đối chiếu GitHub | 3.1 (**thiếu ảnh**), 3.2, 3.3 |
| 4. Liên hệ lý thuyết Sommerville (lý thuyết – áp dụng – phản biện) | 4 (11 dòng) |
| 5. Kết quả: MVP, đánh giá, hạn chế, hướng phát triển | 5.1–5.4 (5.1 **thiếu một số ảnh demo**) |
| Tài liệu tham khảo (Sommerville 2020, Sommerville 10th ed., Pressman 9th ed.) | Có đủ 3 tài liệu, thêm 3 nguồn khảo sát thị trường |

## 4. 12 câu hỏi bảo vệ bắt buộc (Project Guidelines) ↔ `cau-hoi-du-kien.md`

| Câu hỏi bắt buộc | Câu trong `cau-hoi-du-kien.md` |
| --- | --- |
| Làm lại từ phần mềm nào / giải quyết vấn đề gì | 1 |
| Vì sao chọn MVP này | 2 |
| Tính năng AI là gì | 13 – AI-01 chỉ có thiết kế (ADR-001 mục 3.11), chưa hiện thực; trả lời đúng hiện trạng |
| AI đã giúp việc gì ngoài viết code; prompt tốt nhất; AI tạo lỗi gì; phát hiện bằng cách nào | 14 |
| Có đọc diff không | 15 |
| Test nào chứng minh chức năng chạy đúng | 11 |
| Dữ liệu nào gửi vào AI model | 13 |
| **Người dùng kiểm soát được output AI không** | **Chưa có câu riêng** – cần bổ sung; vì AI-01 chưa hiện thực, trả lời theo thiết kế (người dùng xem, sửa hoặc bỏ gợi ý) và nói rõ chưa làm |
| Nếu bỏ AI, sản phẩm còn giá trị không | 18 |

## 5. Việc cần làm trước 04/12 theo tiêu chí

1. #5: gộp các PR đã duyệt, gắn tag bản cuối, tạo Release (tiêu chí GitHub 20%).
2. #1:
   - chèn ảnh repo (mục 3.1) và ảnh demo (mục 5.1);
   - xóa trang hướng dẫn và các dòng nền vàng;
   - cập nhật số liệu theo commit của tag;
   - xuất Google Docs ra Word/PDF, thay tệp trong PR #303.
3. Mỗi thành viên:
   - xác nhận phần của mình trong báo cáo;
   - ghi nhật ký AI;
   - chuẩn bị trả lời về đóng góp cá nhân trên GitHub (F303-R08).
4. Bổ sung câu hỏi "người dùng kiểm soát output AI" vào `cau-hoi-du-kien.md` (PR #302).
