# SRS bản cuối – tổng hợp thay đổi so với SRS v1.0.3 (T9-02, issue #257)

Soạn 23/11/2026, cập nhật phạm vi 28/11/2026, remediation Markdown 29/11/2026, AUTH-04/C2 và Word/PDF 30/11/2026 · #1 Phạm Gia Thăng. Gộp mọi thay đổi đã ghi trong repo để sửa **một lần** tệp Word SRS v1.0.3 (thư mục tài liệu chung của nhóm, tuần 3) thành SRS bản cuối.

Nguồn:
- `docs/srs/SRS_v1.1_danh-sach-thay-doi.md` (PR #231) và `docs/srs/SRS_v1.2_danh-sach-thay-doi.md`.
- `docs/03-requirements/cash-promotion-change-proposal-20261123.md` (PR #232).
- ADR-002 (PR #231) và ADR-003 (PR #281).
- Kết quả X1 → X10 đăng ở issue #257 ngày 27/11.

Đối chiếu code tại `develop` `b3159dd` (29/11/2026): CI 904/904 (run 46219441132), E2E Chromium 1/1 (run 46219441163). Phạm vi theo quyết định của #5 ngày 28/11 ở #257 (đồng ý cùng #3; #5 xác nhận phương án đóng băng tích điểm). Ngày 30/11, #5 quyết định qua tin nhắn nhóm: **cắt AUTH-04**; **triển khai web HTTPS để sau** (#242) – cần ghi lại tại #257 để truy vết.

Cột "Trạng thái":
- **Đã chốt**: có quyết định. Gồm các mục X1 → X10 không bị phản đối trước 20:00 ngày 25/11.
- **Đã cài đặt**: có code trên `develop`.
- **Chờ quyết định**: đã hỏi nhóm ở #257, chưa có trả lời. SRS chưa sửa mục này.
- **Cắt / Tạm tắt / Khóa**: đã chốt ở #257 ngày 28/11. Không ghi "đạt" cho các use case này; phần tạm tắt, khóa chưa nghiệm thu.
- **Đề xuất**: #1 đề xuất theo hiện trạng code, **chưa được #5 duyệt**. Không dùng làm bằng chứng nghiệm thu.

Sửa ngày 28/11 theo review của #2 ở PR #301 (SRS-R01 → R10). Mục nào còn "chờ quyết định" hoặc "đề xuất" thì chờ #5 chốt ở #257.

## 1. Thay đổi bắt buộc (SRS v1.0.3 đang ghi khác sản phẩm)

| Mã | Mục SRS | Sửa thành | Nguồn | Trạng thái |
| --- | --- | --- | --- | --- |
| C1 | 2.4, 2.5, 7.2 vấn đề 3 | Giao diện ASP.NET Core MVC (Razor) + Bootstrap, jQuery; trang đăng nhập HTML gọi REST. Tham chiếu ADR-002 | v1.2 | Đã cài đặt; **Đã chốt** (X1) |
| C2 | 2.4 (triển khai) | Ghi đúng hiện trạng triển khai tại thời điểm nộp. Đến 30/11: **chưa có bản web trực tuyến HTTPS**; ứng dụng chạy bằng `dotnet run`, kết nối CSDL qua biến môi trường. #242 (deploy HTTPS) đóng "not planned" 24/11, **mở lại 27/11** | v1.2; #242 | **Hoãn** – #5 quyết định 30/11: triển khai web để sau, chưa có hạn chót. Đến khi có bản trực tuyến, SRS ghi "chưa có"; NFR-BM-09 chưa kiểm chứng |
| C3 / S5 | 3.4 AUTH-07 | AUTH-07 chỉ sửa họ tên, SĐT, email; đổi vai trò qua AUTH-10 | v1.1, v1.2 | Đã cài đặt |
| C4 | KH-01 | Tìm theo SĐT hoặc tên; mã khách là id nội bộ dạng `KH000012` | v1.2 | **Đã chốt** (X2) |
| C5 | 6.x, POS-09 | Đơn hủy lưu trong `gio_hang` (`DA_HUY`), không bảng riêng | v1.2 | Đã cài đặt |
| C6 | 4.x, 7.1 | Endpoint tra cứu hóa đơn cho DT-01 dùng quyền `DOI_TRA` | v1.2 | **Đã chốt** (X2) |
| S1 | 1.1, bảng module | KHO-01, 06, 07 thuộc #2; dự phòng #1 ↔ #2 (thực tế phần NH/KHO trên `develop` do #5 làm, PR #222) | v1.1 | Cập nhật theo thực tế |
| S4 | 2.4, 2.5, 6 (môi trường, ràng buộc, CSDL) | **PostgreSQL 17**, schema `smartmart`, truy cập bằng EF Core 10 + Npgsql; không còn MySQL. CI dựng PostgreSQL 17 tạm cho mỗi PR. CSDL dùng chung là Supabase. **Yêu cầu kiến trúc:** backend chạy bằng vai trò riêng `smartmart_backend` (RLS, không BYPASSRLS), không dùng `postgres`, không dùng Supabase Auth | ADR-003; #286; #293; PR #300 | CSDL đích: **Đã chốt** (ADR-003, #281 đã merge); tích hợp PostgreSQL/Npgsql và baseline vào develop ngày 24/11 (#286 đã merge). **Chưa nghiệm thu đầy đủ điều kiện ADR-003 mục 4**, quyền ghi `smartmart_backend` và triển khai Supabase; #293 OPEN. #300 đã merge tài liệu contract ở trạng thái PROPOSED / REVIEW REQUIRED (13 findings, gồm WR-06–10); #306 đang review thiết kế D5 V2, chưa áp quyền hoặc migration. |

## 2. Quy tắc bổ sung đã chốt khi lập trình

| Mã | Mục SRS | Nội dung | Trạng thái |
| --- | --- | --- | --- |
| S2 | 2.4, 6 | Lược đồ: migration `PostgreSqlBaseline` (#286) trên PostgreSQL 17: 31 bảng, 3 view. `schema_v1.sql` (MySQL, 18/10) giữ làm lịch sử | **Đã tích hợp cấu trúc** (#286). Có biên bản duyệt bổ sung về cấu trúc ngày 28/11 do #1 lập tại #302 (OPEN, chưa merge); chưa xác nhận hoàn tất duyệt độc lập và toàn bộ gate Database. Smoke **đọc** trên Supabase đã có bằng chứng; **ghi nghiệp vụ chưa nghiệm thu (#293)**. |
| S3 | AUTH, 6 | Admin đầu tiên tạo khi khởi động từ biến môi trường, bắt buộc đổi mật khẩu | Đã cài đặt |
| S6–S9 | AUTH-01 → 03, 06, 10, NFR-BM | Phiên `phien_dang_nhap`, cookie `cs_session` 30 phút; CSRF `X-XSRF-TOKEN`; 27 mã quyền; `403 PHAI_DOI_MAT_KHAU` | Đã cài đặt |
| S10–S11 | AUTH-08, 09 | Khóa hủy mọi phiên, không khóa Admin cuối; mở khóa gỡ cả khóa tạm; đặt lại mật khẩu trả một lần, bắt buộc đổi | Đã cài đặt |
| B1 | KH-01 | Tổng chi tiêu = hóa đơn đã thanh toán − tiền hoàn phiếu trả hoàn tất | **Đã chốt** (X2) |
| B2 | BR-KH-01 | Thu ngân thấy SĐT đã che; Admin thấy đủ | **Đã chốt** (X2) |
| B3 → B6 | KM-02, POS-04, POS-07 | Giá trị % nguyên 1–100; giảm tối đa theo đơn vị; hòa thì chọn chương trình kết thúc sớm hơn; tính lại khuyến mãi khi hoàn tất | **Đã chốt** (X2) |
| B7, B8 | DT-01, DT-02 | Hạn đổi trả theo chính sách hiệu lực, giờ Việt Nam; ngưỡng 500.000 đ trên tổng tiền hoàn | **Đã chốt** (X2) |
| B9 | Dịch vụ kho | `TRA_HANG`, `HUY_HOA_DON`; giá vốn bình quân làm tròn 2 chữ số | Đã cài đặt |
| CP-01 | POS-12 | Hủy hóa đơn tiền mặt ghi chi quỹ = tiền khách đưa − tiền thừa, cùng giao tác với hoàn kho, thu hồi điểm, lịch sử hoàn | Đã cài đặt; **Đã chốt** (X3) |
| CP-02 | POS-12 | Mỗi hóa đơn chỉ hủy/hoàn một lần; lịch sử chi không sửa/xóa | Đã cài đặt; **Đã chốt** (X3) |
| CP-03 | (mới) Quỹ tiền mặt | Admin chốt số dư mở quỹ một lần bằng số thực đếm; hệ thống lưu trước/sau/chênh lệch | Đã cài đặt; **Đã chốt** (X3) |
| CP-04 | KM-02, KM-03 | Ảnh khuyến mãi: URL HTTP/HTTPS ≤ 2048 ký tự, lưu xuống CSDL | Đã cài đặt; **Đã chốt** (X3) |
| R3 | POS-12 | Hủy hóa đơn bị từ chối (`QUY_KHONG_DU`) khi quỹ không đủ, kể cả khi chưa chốt số dư mở. Admin chốt số dư mở trước demo | Đã cài đặt; **Đã chốt** (X4) |

**Quy tắc nghiệp vụ giữ theo SRS (SRS-R08):** SP-06 (xóa hẳn sản phẩm chưa phát sinh giao dịch), NH-03 (xóa NCC chưa có phiếu nhập), NH-05 (sửa dòng phiếu nháp), KH-04 (xóa khách chưa có hóa đơn, có rồi thì ẩn và xóa thông tin cá nhân). Lỗi quyền ghi trên Supabase (PR #300) phải sửa ở code và cấu hình quyền, **không sửa SRS để hợp với lỗi**.

**Chờ duyệt, chưa đưa vào SRS (SRS-R07):** đề xuất REC-D01 → D07 ngày 28/11 của #2 ở PR #300 (cách tính dashboard theo giá trị hàng trả/đổi – BR-BC-02; mở quỹ – CP-03/R3; kiểm kê dữ liệu đếm cũ – KHO-04). Đây là baseline kỹ thuật đề xuất, chưa được #5 duyệt. Điểm nào làm đổi yêu cầu thì phải qua quy trình thay đổi yêu cầu (`CONTRIBUTING.md`); điểm nào chỉ sửa cách cài đặt thì không đổi SRS.

### Trạng thái duyệt Database (SRS-R13, đối chiếu 29/11/2026)

| Hạng mục | Trạng thái | Nguồn |
| --- | --- | --- |
| Quyết định PostgreSQL 17/Supabase, EF Core + Npgsql | ACCEPTED — quyết định kiến trúc, không phải nghiệm thu triển khai | [ADR-003](../adr/ADR-003-chuyen-csdl-postgresql-supabase.md), [#281](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/281) đã merge |
| Runtime PostgreSQL và migration `20261124050401_PostgreSqlBaseline` | INTEGRATED — #286 đã merge vào develop; 31 bảng/3 view theo baseline và evidence hiện có | [#286](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/286) |
| Biên bản duyệt cấu trúc theo 5 tiêu chí | DOCUMENTED / REVIEW PENDING — #1 đã lập biên bản ngày 28/11, kết luận duyệt bổ sung về cấu trúc có ghi chú; #302 OPEN/unmerged, chưa xác nhận phê duyệt độc lập. T8-02 mục 7 còn câu mâu thuẫn cần #302 đồng bộ | [Biên bản tại HEAD #302](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/6cf0f937bb4848392416d60d03a457f35fa78da2/docs/quan-ly/T9-duyet-csdl-PostgreSqlBaseline_28-11-2026.md), [#302](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/302) |
| ERD/Data Dictionary, PK/FK/CHECK/trigger | Có baseline và hồ sơ đối chiếu; chốt tài liệu 31 bảng, rà constraint nghiệp vụ và đồng bộ EF migration còn cần xác nhận. Không suy ra catalog live đầy đủ từ smoke đọc | #286, #302, #293 |
| CI PostgreSQL 17 cô lập | PASS tổng thể 904/904 tại develop b3159dd; không thay thế exact-role business write acceptance | [Run 46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132) |
| Live smoke, mapping | Có evidence đọc 31 bảng/3 view, TLS VerifyFull, role smartmart_backend, writes=0; không phải bằng chứng ghi | [#293](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/293) |
| ACL/RLS, WR-06–10, D1–D7 | PROPOSED / REVIEW REQUIRED — #300 đã merge tài liệu, 13 findings; remediation và xác minh quyền ghi theo TO-BE chưa hoàn tất | [#300](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/300), #293 |
| Loyalty D5 V2 | DESIGN REVIEW PENDING — #306 OPEN; Core A đề xuất, B2 có điều kiện, B1/B3 HOLD; KH-06 live chưa tắt theo baseline | [#306](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/306) |
| Migration/adoption/rollback và backup/restore | Chưa nghiệm thu triển khai live; baseline Down cố ý không hỗ trợ, cần phương án khôi phục đã duyệt. Quyền baseline rộng hơn quyền live; không tự chạy baseline trên Supabase hiện hữu. Migration qua pipeline có approval, deployment role riêng; không chạy khi ứng dụng khởi động | ADR-003 mục 4, #293, #242, #264 |

Kết luận: quyết định kiến trúc đã chốt, tích hợp code/migration đã merge, nhưng duyệt cấu trúc độc lập và nghiệm thu Database/runtime/release là các gate riêng. Không đánh dấu ADR-003 mục 4 hoàn tất chỉ vì CI xanh hoặc PR tài liệu đã merge. Không sửa yêu cầu nghiệp vụ để hợp thức hóa lỗi quyền. Release Gate: HOLD.

## 3. Phạm vi use case

Use case cắt được SRS ghi "Không thuộc bản nộp" kèm lý do (thiếu thời gian, mức Could).

| Use case | Issue | MoSCoW | Code trên `develop` | Quyết định |
| --- | --- | --- | --- | --- |
| BC-09, BC-10, BC-11 | #248 → #250 | Could | Có (#275, #289) | **Giữ** (#5 rút khỏi danh sách cắt, 23/11) |
| KM-05, KM-06 | #247, #246 | Could | Có (#275, #289) | **Giữ** (#5, 23/11) |
| DT-07 Danh sách phiếu đổi trả | #237 | Should | Có (#287) | **Giữ** (X8) |
| NH-09 Lịch sử nhập theo NCC | #146 | Could | Có (#294, 26/11; 31 test `SupplierPurchaseHistoryTests`) | **Giữ** – đã chốt 28/11 (#5, #3; #257) |
| DT-03 Đổi hàng | #238 | Could | Có code ở PR #291 (chưa gộp) | **Cắt – không thuộc bản nộp.** Chốt 28/11 (#5, #3; #257); #238 đóng "not planned". Không gộp nguyên trạng #291; chỉ tách phần DT-07 và sửa lỗi còn cần |
| DT-06 Duyệt đổi trả ngoại lệ | #239 | Could | Có code ở PR #291 (chưa gộp) | **Cắt – không thuộc bản nộp.** Chốt 28/11; #239 đóng "not planned" |
| AUTH-04 Xem/cập nhật hồ sơ cá nhân | #110 | Could | **Không** (issue đóng 04/11 chỉ kèm tệp giao diện; `GET/PUT /api/v1/me` không có trong code) | **Cắt – không thuộc bản nộp.** #5 quyết định 30/11 (tin nhắn nhóm; cần ghi lại tại #257). Phát hiện khi đối chiếu API ngày 28/11 |
| DT-08 Cấu hình chính sách đổi trả | #253 | Could | Không (đổi trả vẫn dùng bảng `chinh_sach_doi_tra`, chỉ thiếu màn hình chỉnh) | **Cắt** (X7; #253 đóng "not planned" 26/11) |
| KH-07 Cấu hình quy tắc tích điểm | #189 | Could | Không có màn hình cấu hình | **Cắt – không thuộc bản nộp.** Chốt 28/11; #189 đóng "not planned" |
| KH-06 Tích điểm tự động khi thanh toán | #186 | Should | Có (POS-07 cộng điểm theo `quy_tac_tich_diem`) | **Tạm tắt (DISABLED / FREEZE)** – chốt 28/11: hóa đơn mới sau mốc tắt không cộng điểm; giữ nguyên điểm và lịch sử đã có, vẫn thu hồi hợp lệ khi hủy/trả. **Việc tắt chưa áp dụng và chưa nghiệm thu** |
| KH-08 Điều chỉnh điểm thủ công | #187 | Could | Có | **Khóa (LOCKED / FREEZE)** – chốt 28/11: chặn ở máy chủ, không chỉ ẩn giao diện; code ở PR #305 (OPEN, không draft, chưa gộp). **Chưa nghiệm thu** |
| AI-01 Gợi ý số lượng nhập | – | – | Không | **Cắt**, giữ thiết kế ở ADR-001 mục 3.11 (X9) |

Tham khảo: [báo cáo module tuần 8](../05-implementation/week8-bc-kh-km-report.md), [NH-09](../05-implementation/NH09.md), [ma trận nghiệm thu cuối](../06-testing/test-reports/final-acceptance-matrix.md).

## 4. Yêu cầu phi chức năng cần ghi đúng hiện trạng

| Mã | Nội dung | Ghi vào SRS cuối |
| --- | --- | --- |
| NFR-BM-09 | Bản triển khai trực tuyến dùng HTTPS | **Chưa kiểm chứng**: chưa có bản web trực tuyến (#242 mở; #5 quyết định 30/11 triển khai sau). Lưu ý: đây là HTTPS giữa trình duyệt và web; khác với TLS `VerifyFull` giữa backend và Supabase (#286, #298), phần này đã có |
| NFR-HN-01 → 05 | Thời gian phản hồi ≤ 1–3 giây, ≥ 5 người dùng đồng thời (dữ liệu mẫu 1.000 sản phẩm, 10.000 hóa đơn) | **ĐÃ ĐO HTTP PROXY — CHƯA NGHIỆM THU SRS.** #304 đã merge; #308 mở rộng benchmark (OPEN/unmerged); không nạp workload lên Supabase chung. Xem đối chiếu HN-01–05 bên dưới; #176 còn mở |
| NFR kiểm thử | Test tự động | Tại `b3159dd` (29/11): **904/904** test trên PostgreSQL 17 cô lập (CI run 46219441132); **E2E Chromium 1/1** – đăng nhập, thêm hàng, thanh toán tiền mặt, hóa đơn, đối chiếu tồn và quỹ (run 46219441163). Có thêm diễn tập sao lưu/khôi phục schema và đo hiệu năng proxy HTTP (#4, PR #304). CI dùng quyền rộng hơn Supabase, nên **không chứng minh quyền ghi trên Supabase** |

### Đối chiếu NFR-HN-01–05 (SRS-R14)

| Mã | Ngưỡng giữ nguyên | Bằng chứng proxy | Giới hạn |
| --- | --- | --- | --- |
| HN-01 | ≤ 1 giây | GET search submit | Chưa đo keypress→gợi ý render |
| HN-02 | ≤ 2 giây | POST checkout; receipt browser mẫu nhỏ | Chưa đủ luồng hiển thị, scope freeze và staging |
| HN-03 | ≤ 3 giây | Dashboard; BC-02/03 API/HTML tháng | BC-01 monthly contract, render và staging chưa nghiệm thu |
| HN-04 | ≤ 2 giây/trang | AUTH-05 API; SP-01/NH-07/POS-10 HTML trang 1/2 | AUTH-05 UI, browser render và staging chưa nghiệm thu |
| HN-05 | ≥ 5 người (3 TN/1 NK/1 AD), vẫn đạt HN-01–04 | 5 phiên GET và mixed workload | Chưa đủ toàn bộ HN, runtime role và quy tắc nghiệm thu |

Chi tiết p50/p95/max theo đúng snapshot 5325248f và c4efad30, source SHA/run/artifact và ngưỡng nằm tại [ma trận 27 Must, mục 2](../03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md). #304 final HEAD 045d9f7: run 46174763297, 1/1 benchmark; #308 HEAD `cb1ed502f48042aacb64915bfeb08c283b21532f`: [run 46257583423](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46257583423) SUCCESS, QA báo 1/1, 740 mẫu + 75 warm-up / 33 nhóm, chưa merge. Không gán số đo snapshot cũ cho SHA mới. Dataset 1.000 sản phẩm/10.000 hóa đơn synthetic trên PG17 cô lập (fixture login postgres), không đại diện runtime role/mạng/thiết bị staging. Theo [nfr-verification.md](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/cb1ed502f48042aacb64915bfeb08c283b21532f/docs/06-testing/nfr-verification.md) và [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264), cả 5 HN vẫn NOT FINAL SRS ACCEPTANCE; Release Gate HOLD. Số liệu dẫn báo cáo QA, chưa rehash raw artifact trong lượt này.

## 5. Ba điểm AUTH từ issue #5 (đã chốt 23/11, `docs/quan-ly/quyet-dinh-AUTH-01-06-09.md`, PR #271)

| Vấn đề | Trạng thái |
| --- | --- |
| AUTH-06: SĐT tài khoản bắt buộc hay không | **Đã chốt 23/11:** không bắt buộc; sửa đặc tả AUTH-06 bước 2 |
| AUTH-09: đặt lại mật khẩu khi đang khóa tạm có gỡ khóa tạm không | **Đã chốt 23/11:** gỡ khóa tạm, bộ đếm về 0; khóa do Admin vẫn phải mở trước; sửa E1 đặc tả AUTH-09 |
| AUTH-01: thứ tự kiểm tra khóa tạm và mật khẩu | **Đã chốt 23/11:** khóa tạm kiểm trước mật khẩu; sửa bước 4–5 đặc tả AUTH-01, đóng vấn đề mở số 8 |

### Nhật ký đồng bộ tài liệu PR #301 (SRS-R15, 29/11/2026)

Baseline code đã tích hợp: `b3159dd817cd17b0a67c9f93a713def62429344a`; 904/904 regression và Chromium 1/1 thuộc baseline đó. Snapshot Word/PDF ngày 29/11 đã tồn tại trước remediation R11–R15; chưa xác minh đồng nhất với Markdown mới (R16). HEAD hiện hành xem trực tiếp tại [PR #301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/301); không dùng SHA của snapshot cũ làm HEAD hiện tại.

| PR liên quan | HEAD tại thời điểm đối chiếu | Trạng thái | Phạm vi/giới hạn |
| --- | --- | --- | --- |
| #305 | `05a38051a3834c32765d7864b3e85afccbe3ffb7` | OPEN, không draft, chưa merge | Khóa KH-08 ở backend; không xác nhận KH-06 đã tắt live |
| #306 | `e9ad521f4cd94bd057794e5b2c10797410b407a2` | OPEN, không draft, chưa merge | D5 V2 đang review thiết kế; chưa áp ACL/RLS |
| #307 | `8861eff8fdeef535e507a36c41899d3597d73444` | OPEN, không draft, chưa merge | Remediation POS/DT theo scope CUT; chưa nghiệm thu tích hợp |
| #308 | `cb1ed502f48042aacb64915bfeb08c283b21532f` | OPEN, không draft, chưa merge | QA báo 915/915, browser 4/4 tại nhánh QA riêng; không thay số liệu develop hoặc release acceptance |

| Finding | Commit remediation Markdown | Trạng thái |
| --- | --- | --- |
| R11 | `640f66a70eae9d3672602e622c269c270a07c1a6` | Đã sửa HTTPS; #242 OPEN/reopened |
| R12 | `775283a55e9203bec32e463ebc8792ff4a116b2a` | Đã ánh xạ 27 Must tới phương thức test; chưa xác minh mọi tiêu chí/actor/TRX |
| R13 | `36f77043c138216825301f7cc403fb7d6a31c4d5` | Đã phân biệt kiến trúc, tích hợp, duyệt cấu trúc và nghiệm thu DB |
| R14 | `20b80e21ba7237a5c889d6d42ba3bb1882b1fb48`, `a57ca30c756255e77731775f0722cd8448f6cf04` | Đã đồng bộ HTTP proxy, giữ ngưỡng và giới hạn nghiệm thu |
| R15 | Commit cập nhật mục này | Đồng bộ metadata và PR body; chờ review độc lập |
| R16 | Commit Word/PDF ngày 30/11 (`SRS_ban-cuoi_du-thao_30-11-2026`) | Đã đồng bộ Word theo dõi thay đổi với Markdown: phạm vi 3.2 (AUTH-04 cắt, #242 hoãn), tiêu đề AUTH-04, mục 2.4 và bảng 7.4 (C2 HTTPS, trạng thái CSDL theo R13, NFR-HN đo proxy chưa nghiệm thu theo R14); xuất lại PDF hiển thị thay đổi. Chờ review |

Các thay đổi R11–R15 được thực hiện với hỗ trợ ChatGPT; đây là nhật ký remediation tại PR, không thay thế xác nhận cá nhân hoặc nhật ký AI chung của nhóm. Không tự approve, không merge, không thay đổi phạm vi đã chốt. Merge Gate chờ review, Release Gate HOLD.

## 6. Việc còn lại để ra SRS bản cuối

1. ~~Đọc phản hồi X1 → X10 sau 20:00 25/11~~: không có phản đối; kết quả đã đăng ở #257 ngày 27/11.
2. ~~Chờ #5 chốt phạm vi~~: #5 chốt ngày 28/11 ở #257 – giữ NH-09, BC-09/10/11, KM-05/06; cắt DT-03, DT-06, KH-07; KH-06 tạm tắt, KH-08 khóa (chưa nghiệm thu). ~~Còn chờ AUTH-04 và C2~~: #5 quyết định 30/11 – **AUTH-04 cắt**, **C2 triển khai web để sau** (#242 mở).
2a. Ma trận 27 use case Must, issue, test và ngưỡng NFR chính thức: `docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md`.
3. #1 sửa tệp Word theo mục 1–5 (bật theo dõi thay đổi), kèm bản PDF hiển thị các thay đổi để review: `docs/srs/SRS_ban-cuoi_du-thao_30-11-2026.docx` và `.pdf`. Sau khi #5 chốt: chấp nhận thay đổi, xuất PDF bản cuối.
