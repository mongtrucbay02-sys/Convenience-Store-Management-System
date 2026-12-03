# T9-03 – Checklist nghiệm thu hồ sơ, gắn tag bản cuối và nộp sản phẩm

Soạn 23/11/2026, kiểm tra lại 28/11, cập nhật trạng thái 30/11 và 02/12/2026 (F302-R13, R21, R24; `develop` `94e59cf`) · #1 Phạm Gia Thăng. Không đánh dấu CSDL, 27 Must hay phát hành là "đạt" chỉ vì có biên bản duyệt cấu trúc hoặc bảng ánh xạ test.
- Gắn tag và tạo Release do **#5 Trung** (admin GitHub, trưởng nhóm) thực hiện.
- #1 nghiệm thu hồ sơ hai lần: **trước** khi gắn tag (28/11, bảng dưới) và **sau** khi gắn tag (29/11, đối chiếu đúng commit của tag).
- Issue #258 (gắn tag, nộp) đã đóng "not planned"; checklist này thay cho issue đó.
- Bảo vệ ngày 04/12/2026.

Trạng thái: ✅ xong · ⏳ đang làm/chờ review · ❌ chưa có.

## 1. Điều kiện trước khi gắn tag (kiểm 28/11)

| Điều kiện | Trạng thái | Ghi chú |
| --- | --- | --- |
| #232, #270, #271, #230, #231, #272, #275 gộp | ✅ | |
| CSDL PostgreSQL 17 (ADR-003, #286); CI `develop` xanh | ✅ | **Hiện tại `94e59cf` (02/12): 979/979, E2E Chromium 1/1** (run 46729830591, 46729830585). Lịch sử: 904/904 tại `b3159dd` (29/11); 877/877 tại `cc20336` (26–27/11). Số của nhánh PR riêng (#307 982/982, #308 1011/1011, #309 979/979) không phải `develop` hay tag |
| Duyệt CSDL `PostgreSqlBaseline` | ⏳ | Có biên bản duyệt **cấu trúc** 28/11 (PR #302), chưa duyệt độc lập. DB-05 (#310, 6 CHECK) đã gộp, chưa áp dụng trên Supabase Live; DB-06 (áp dụng baseline lên Supabase) PENDING/HOLD. Không phải nghiệm thu CSDL hay phát hành |
| Phạm vi use case chốt trong SRS bản cuối | ⏳ | #5 chốt 28/11 (#257) và 30/11 ([#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7284174177)). Giữ: KH-01 → 05, NH-09, BC-09/10/11, KM-05/06, DT-02/07. Cắt: DT-03/06/08, KH-07, AUTH-04. KH-06 tạm tắt (freeze; chưa cutover trên Live). KH-08 khóa ở máy chủ (#305 đã gộp 01/12). Web HTTPS (#242) hoãn sang **sau** buổi bảo vệ; NFR-BM-09 chưa kiểm chứng. SRS PR #301 đang bị yêu cầu sửa (SRS-R17 → R23) |
| PR #291 → #307 (DT) | ⏳ | #291 đã đóng (lịch sử). #307 (OPEN, bị yêu cầu sửa) thay hướng cho DT-02/07. [DEC-307-01](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307#pullrequestreview-6139293245): kiểm kê 6 phiếu `CHO_DUYET` (giữ chỗ 6 đơn vị, dự kiến hoàn 133.000đ, sổ quỹ chưa ghi hoàn) – phương án PRESERVE & FREEZE **đang chờ chủ nghiệp vụ duyệt**; không tự đổi trạng thái, giải phóng giữ chỗ hay hoàn tiền |
| Đóng băng tính năng, sửa lỗi theo test report (#260, #262, #266) | ⏳ | |
| Ghi dữ liệu trên Supabase bằng `smartmart_backend`, luồng demo (#293, PR #300 WR-06 → 10) | ❌ | Chưa có nghiệm thu ghi bằng đúng vai trò. D5 V2 (#306) đã gộp **thiết kế** 01/12 – Core A và B2 có điều kiện, B1/B3 HOLD – **chưa áp dụng** |
| `develop` → `main` (PR #277), CI xanh trên `main` | ❌ | `main` thiếu khoảng 175 commit. Gộp bằng **"Create a merge commit"**, không squash |
| README ghi đúng cách chạy bản nộp | ✅ | `README.md`: .NET 10, PostgreSQL 17, `.env` theo `.env.example` |
| Tag bản lùi MySQL (ADR-003 mục 4) | ❌ | Tùy nhóm quyết định |

## 2. Gắn tag (do #5)

- Tag bản cuối trên `main`, ví dụ `v1.0-nop-cuoi-ky`, kèm GitHub Release: phạm vi đã làm, use case cắt, cách chạy, link báo cáo, slide, video.
- Rubric (Sử dụng GitHub, 20%) yêu cầu "có release gắn tag". Đến 30/11 repo **vẫn chưa có tag hay Release nào**.

## 3. Hồ sơ nộp (kiểm 28/11)

| Hạng mục | Người | Vị trí | Trạng thái |
| --- | --- | --- | --- |
| Báo cáo cuối kỳ | #1 tổng hợp | PR #303 → Google Docs | ⏳ Phần #1 xong; chương thành viên: Huy: PR #304 đã gộp, #308 đang review, Hoài có bản Word (PR #292), Trung có `week8-bc-kh-km-report.md`; Yến (#236), Trang (#254): báo cáo/bàn giao ở #309 đang review |
| SRS bản cuối (Word, PDF) | #1 | PR #301 | ⏳ Word/PDF `SRS_ban-cuoi_du-thao_30-11-2026` theo dõi thay đổi (R16); chờ review, sau đó chấp nhận thay đổi và xuất PDF bản cuối |
| Ma trận 27 Must, NFR chính thức | #1 | PR #301 | ✅ |
| Tài liệu CSDL (ADR-003, biên bản duyệt, đối chiếu Supabase) | #1 | PR #302 | ⏳ sửa F302-R01 → R15 (30/11) và R16 → R24 (02/12); chờ review lại. ERD/từ điển dữ liệu hợp nhất 31 bảng: PENDING (chủ CSDL #2) |
| Security contract | #2 | PR #300 | ⏳ đề xuất, D1 → D7 chờ duyệt |
| Test report cuối | #4 | PR #304 (#264), #308 | ⏳ #304 đã gộp 29/11; #308 (OPEN, bị yêu cầu sửa) – số liệu của nhánh, chưa phải `develop` |
| Mã nguồn theo tag | #5 | Release | ❌ |
| HDSD | #6 | #255 | ❌ issue đóng "not planned" – báo cáo mục 5.1 thay thế |
| Slide | #6 ghép | #268 | ✅ bộ slide bảo vệ 32 slide do #1 tổng hợp (03/12) ở `docs/10-final-report/slides/`; phần 2–6 chờ người trình bày kiểm tra |
| Video demo dự phòng | #6 | #269 (đóng "completed") | ❌ chưa thấy tệp trong repo hoặc thư mục chung |
| Nhật ký AI mọi thành viên | Mỗi người | `docs/09-ai-usage/ai-usage-log.md` | ⏳ chỉ có #1 (AI-001 → 007) và #5 (AI-TRUNG-001 → 005); thiếu #2, #3, #4, #6 |

## 4. Kiểm tra cuối (29/11, sau khi có tag)

- [ ] Mọi số liệu trong báo cáo và SRS khớp repo tại commit của tag (số test, số bảng, phạm vi use case)
- [ ] Báo cáo bỏ trang "Hướng dẫn ghép" và mọi khung vàng
- [ ] Tài liệu giả lập giữ nhãn SIMULATED
- [ ] Release có link tới báo cáo, slide, video
- [ ] Ngay trước bảo vệ: mở project Supabase (gói Free tự tạm dừng khi không có truy cập); sao lưu dữ liệu; Admin chốt số dư mở quỹ
