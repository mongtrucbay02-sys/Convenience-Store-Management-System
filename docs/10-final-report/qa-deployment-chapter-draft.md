# Chương kiểm thử và triển khai — bàn giao #245

**Đã có DOCX thực tế:** [qa-deployment-huy-2026-11-29.docx](qa-deployment-huy-2026-11-29.docx). **PPTX:** [qa-deployment-huy-2026-11-29.pptx](slides/qa-deployment-huy-2026-11-29.pptx).

Nguồn evidence của DOCX/PPTX được giữ tại develop `b3159dd817cd17b0a67c9f93a713def62429344a` (**904/904 + Chromium 1/1**), theo đề nghị Thăng cập nhật số liệu sau merge PR308. Lượt R1 chỉ sửa citation/hyperlink SRS trong DOCX và speaker notes slide 5/7 sang bản dự thảo 29/11 tại `ecc72e4`, đồng nhất với Markdown [S1] và mapping. [Comparison](../06-testing/test-cases/srs-reference-review-20261129.json) xác nhận 27 Must/BM/HN/TC không đổi tiêu chí. [Evidence c4](../06-testing/test-reports/evidence/README.md) được lưu riêng, chưa chép số liệu vào Office hoặc nhận CI cho HEAD remediation mới. PR304 đã merge; Release HOLD và [RV308-08 human review](../06-testing/pr308-remediation-handoff-20261129.md#5-rv308-08--review-tài-liệu-và-xác-nhận-cá-nhân) vẫn PENDING.

SMART MART
KIỂM THỬ VÀ TRIỂN KHAI

Phần ghép báo cáo cuối kỳ · Nhóm 7 · #4 Tạ Quang Huy

Ngày cập nhật: 29/11/2026 (UTC+7) · Issues #245, #265

## 2.5.1. Kiểm thử và triển khai

Phần này tổng hợp đóng góp QA/DevOps của Huy tại mốc develop b3159dd8 sau merge PR #304. Hai workflow push develop đã chạy và artifact đã được đối chiếu: regression 904/904, browser POS 1/1. Yến phê duyệt phạm vi PR tại HEAD 045d9f7c; Trung merge lúc 10:14:23 ngày 29/11/2026 (UTC+7). [S2–S4]

Kết luận có phạm vi: đóng góp QA của PR #304 đã được review và tích hợp; Release Gate của hệ thống vẫn HOLD. Số test xanh không thay việc nghiệm thu từng yêu cầu Must, kiểm thử NFR đầy đủ, UAT hoặc xác nhận môi trường trực tuyến. Tài liệu này là bản bàn giao để Thăng/Yến review, không phải chữ ký nghiệm thu thay reviewer. [S10–S13]

### a. Chiến lược và môi trường

Các lớp kiểm thử gồm unit, tích hợp PostgreSQL, HTTP, trình duyệt; bổ sung benchmark HTTP và rehearsal sao lưu/phục hồi. Đối tượng nghiệp vụ thuộc AUTH, SP, NH, KHO, POS, KH, KM, DT, BC. Ma trận 27 Must được đối chiếu SRS; một use case có thể cần nhiều test và nhiều loại bằng chứng. [S1, S7]

| Thành phần | Môi trường bằng chứng |
| --- | --- |
| CI và ứng dụng | GitHub Actions Ubuntu 24.04; .NET 10; ASP.NET Core MVC/Razor, EF Core/Npgsql. |
| Dữ liệu | PostgreSQL 17 cô lập; dữ liệu tổng hợp; fixture riêng. Không DML, reset, seed hay migration trên Supabase dùng chung. |
| Công cụ / định dạng | xUnit/TRX; Playwright Chromium; ZIP artifact; provenance và SHA-256. |
| Mốc tái lập | Source = checkout = b3159dd817cd17b0a67c9f93a713def62429344a cho hai lượt sau merge. |

## b. Kết quả sau merge và bằng chứng giao diện

| Suite / lượt chạy | Kết quả | Phạm vi chứng minh |
| --- | --- | --- |
| SmartMart CI / 46219441132 · attempt 1 | 904/904 PASS / 0 fail, 0 skip | Unit/tích hợp/HTTP trong suite thường. Không cộng số này với số use case đã nghiệm thu. |
| POS browser / 46219441163 · attempt 1 | 1/1 PASS | Chromium: đăng nhập thu ngân → chọn hàng → thanh toán tiền mặt → receipt; có đối soát dữ liệu. |
| ZIP / manifest | 2 ZIP đã kiểm / 6/6 mục khớp | Đối chiếu payload checksum, provenance/source SHA và TRX; hash ZIP ở phụ lục. |

Hai lượt chạy này phát sinh từ push develop sau merge; không gán các kết quả benchmark hay isolation chạy ở commit trước cho b3159dd8. Browser và NFR là suite riêng, không nằm trong số 904. Dedicated isolation chạy lại các case con, không tăng tổng regression. [S3–S6]

Hình 2.5.1-1. Receipt thật từ artifact browser run 46219441163: bán 1 hộp sữa, tổng 20.000 đ, khách đưa 100.000 đ, tiền thừa 80.000 đ. Tài khoản và dữ liệu là fixture test. [S4]

Ảnh xác nhận màn hình thanh toán trong luồng được chạy. Ảnh không xác nhận in K80 trên thiết bị thật, mọi trình duyệt hỗ trợ, luồng âm hoặc đổi trả.

## c. Hiệu năng — NFR-HN-01 đến NFR-HN-05

Tiêu chí SRS đo trên staging với 1.000 sản phẩm, 10.000 hóa đơn trong sáu tháng. Benchmark hiện chạy trên CI/loopback: 30 mẫu mỗi proxy, 30 vòng × 5 phiên đăng nhập riêng (3 thu ngân, 1 kho, 1 Admin). Checkout đối soát thêm 30 hóa đơn và giảm tồn tương ứng. [S1, S6]

| ID / ngưỡng SRS | Evidence đã có | Phần phải đo để nghiệm thu |
| --- | --- | --- |
| HN-01 ≤ 1 giây | HTTP tìm sản phẩm POS. | Từ gõ phím đến gợi ý render; mạng/thiết bị staging. |
| HN-02 ≤ 2 giây | POST CompleteOrder; kiểm response, hóa đơn và tồn. | Toàn bộ thao tác thanh toán và receipt hoàn tất trên browser. |
| HN-03 ≤ 3 giây | GET Dashboard. | BC-01–03, khoảng một tháng, đúng số liệu và render. |
| HN-04 ≤ 2 giây/trang | GET Kho là proxy tham khảo. | AUTH-05, SP-01, NH-07, POS-10; trang đầu/sau và page size thật. |
| HN-05 ≥ 5 người | 150 requests từ 5 phiên; chạy đồng thời theo vòng. | Workload hỗn hợp theo vai trò, vẫn đạt HN-01–04 trên staging. |

Kết quả quan sát lịch sử (millisecond), source 5325248, run 46165517092; giữ nguyên nguồn, không trình bày thành số đo của b3159dd8. [S6]

| HTTP proxy | Mẫu | p50 | p95 | Max |
| --- | --- | --- | --- | --- |
| POS search | 30 | 105,4 | 131,3 | 140,7 |
| Checkout POST | 30 | 62,9 | 78,2 | 109,3 |
| Dashboard | 30 | 33,5 | 48,1 | 48,6 |
| Kho | 30 | 24,3 | 33,2 | 34,7 |
| 5 phiên gộp | 150 | 171,4 | 217,0 | 233,0 |

Lượt benchmark sau sửa RV304 tại 9460e39, run 46174016720, hoàn thành 1/1 và tạo raw evidence. Trạng thái là MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE. Chưa có dòng HN nào được kết luận đạt toàn bộ SRS; cần chốt quy tắc thống kê, ghi cả lỗi/max, cấu hình máy, cache, dataset và đường mạng. [S6]

## d. Bảo mật — NFR-BM-01 đến NFR-BM-09

Bảng dưới tách yêu cầu gốc và mức bằng chứng đang có. Có test liên quan không đồng nghĩa đã review toàn bộ đường vào ứng dụng hay TO-BE ACL/RLS. Web HTTPS và PostgreSQL TLS VerifyFull là hai tiêu chí ở hai lớp khác nhau. [S1, S6, S11]

| ID / yêu cầu gốc | Bằng chứng và việc còn thiếu |
| --- | --- |
| BM-01 · Băm mật khẩu | Test tạo tài khoản kiểm mật khẩu đã băm và verify được. Cần đối chiếu cấu hình/cách lưu cuối; không thay audit secrets. |
| BM-02 · ≥ 8 ký tự, có chữ và số, khác mật khẩu hiện tại | Cần map các ca hợp lệ/không hợp lệ và đổi mật khẩu vào đúng tiêu chí; không đánh PASS toàn tiêu chí chỉ từ hash test. |
| BM-03 · Sai 5 lần, khóa 15 phút | Cần evidence lần thứ 6 bị chặn kể cả đúng mật khẩu và tự mở sau 15 phút theo thời gian kiểm soát. |
| BM-04 · Idle 30 phút | Có test XacThucPhien_Qua30PhutKhongThaoTac_HetPhien_VaHuyPhien và logout hủy phiên; cần kiểm đủ entry points. |
| BM-05 · Server kiểm mọi request | Có role-denial HTTP và probes PostgreSQL AS-IS. Chưa thay ma trận quyền mọi module, WR-06–10 hoặc TO-BE. |
| BM-06 · Lỗi login không lộ tên/mật khẩu sai | Cần đối chiếu response và thông điệp của cả hai trường hợp trên cùng giao diện/API. |
| BM-07 · Giấu giá vốn; che số điện thoại | Cần kiểm payload trả về TN/NK và giao diện, gồm truy cập trực tiếp; không chỉ ẩn một cột UI. |
| BM-08 · Mật khẩu tạm hiện một lần | Cần evidence đặt lại, hiển thị lần đầu và mở lại không còn giá trị; kiểm cả response. |
| BM-09 · Web trực tuyến dùng HTTPS | Chưa có URL triển khai và kiểm chứng web TLS/redirect/cookie. DB TLS VerifyFull không chứng minh BM-09. |

CSRF, SQL parameterization, rollback và concurrency có probes riêng trong regression. Đây là bằng chứng hành vi đã test, chưa phải pentest hay chứng nhận an toàn toàn hệ thống. Lịch sử secrets, xác nhận xoay Admin và release security giữ gate riêng. [S6, S11]

## e. Tương thích và độ tin cậy của fixture

### NFR-TC: ba tiêu chí gốc

| ID / SRS | Mức bằng chứng tại mốc báo cáo | Điều kiện còn lại |
| --- | --- | --- |
| TC-01 · Responsive; 360–1920 px; POS tối ưu ≥ 1366 px | Responsive đã chốt; các kích thước là đề xuất trong SRS. Browser CI chỉ chứng minh viewport đã chạy. | Chốt ma trận viewport, chạy tác vụ cùng dữ liệu, lưu ảnh/trace và lỗi layout. |
| TC-02 · Chrome, Edge, Firefox bản mới nhất | Chromium CI 1/1; không coi Chromium là cả Chrome, Edge và Firefox. | Ghi version/OS thực tế, chạy cả 3 browser và lưu lỗi/ảnh. |
| TC-03 · Máy trạm chỉ cần browser và driver máy in | Kiến trúc web phù hợp định hướng; chưa có clean-client/printer evidence. | Chạy trên máy trạm sạch; xác minh không cần runtime khác; in hoặc PDF K80 theo kịch bản được duyệt. |

Tại mốc b3159dd8, không tiêu chí TC nào được gắn full acceptance chỉ vì một Chromium happy path đạt. Gói tương thích bổ sung phải ghi HEAD và run riêng sau khi được chạy. [S1, S4, S6]

### Isolation, fault injection và cleanup

RV304-05 có evidence implementation 9460e39, run 46174016819: lớp A 2/2, lớp B 5/5; order/fault 15/15. Hai thứ tự A→B và B→A đều đối chiếu 33 baseline checks, fingerprint không đổi; 15 kiểm tra trước và 15 kiểm tra sau cleanup sạch, không còn DB/role dư. [S5, S14]

Các lớp security dùng LOGIN PostgreSQL thật trong service cô lập để quan sát AS-IS grants và denied writes. Fixture nghiệp vụ dùng admin test riêng. Việc tách chúng giúp phát hiện nhiễm trạng thái giữa test; kết quả không được suy thành quyền ghi của runtime TO-BE hoặc Supabase dùng chung. [S5–S7]

Bàn giao gồm TRX, log thứ tự chạy, fault-stage/cleanup và checksum/provenance ở PR #304. Reviewer kiểm mối nối: source SHA → run/attempt → artifact ID → SHA-256 ZIP → manifest payload → kết quả từng case. [S14]

## f. CI, triển khai và sao lưu/phục hồi

### CI và điểm chặn phát hành

CI restore/build/test chạy trên môi trường cô lập, xuất TRX và artifact; browser workflow lưu ảnh và chứng cứ dữ liệu. Sau merge, hai push develop run xanh tại b3159dd8. Nhánh tài liệu/test bổ sung về sau phải dùng evidence theo HEAD mới nếu source hoặc develop thay đổi. [S3–S5]

Luồng dự kiến: trình duyệt → reverse proxy HTTPS → ASP.NET Core .NET 10 → PostgreSQL 17/Supabase qua backend role và TLS. Chủ triển khai chuẩn bị host/domain, secret qua biến môi trường, publish, smoke và rollback theo runbook. [S8]

| Lớp | Kiểm tra bắt buộc khi triển khai |
| --- | --- |
| Máy trạm / web | URL HTTPS hoạt động; redirect/cookie; role login; màn hình và in K80. |
| Ứng dụng | Cấu hình production; process/health/log; clean checkout; đúng source SHA; smoke luồng lõi. |
| Cơ sở dữ liệu | TLS VerifyFull; quyền thực tế theo role; schema adoption được owner duyệt; không tự áp baseline lên schema đang có. |
| Phát hành / rollback | Required checks và người phê duyệt; backup trước thay đổi; điều kiện rollback; đối soát sau phục hồi. |

CI xanh không tạo staging và không chứng minh đã triển khai thành công. Tại mốc báo cáo chưa có bằng chứng đầy đủ về URL HTTPS, smoke/UAT, rollback thực tế hoặc deploy gate cưỡng chế. #242 tiếp tục theo dõi. [S8]

### Sao lưu và phục hồi

Rehearsal đã dùng pg_dump custom, checksum và restore trên PostgreSQL 17 mới; so sánh baseline/reference 31 bảng, 3 view và số dòng tham chiếu. Đây là baseline schema + reference rehearsal; không phải phục hồi production/demo đầy đủ. [S9]

Restore với --no-owner --no-acl chưa kiểm owner/ACL/global runtime role/TO-BE; chưa xác nhận toàn bộ giá trị giao dịch, RPO/RTO. Dump chứa dữ liệu thật không được đưa vào repo công khai. Rehearsal demo mở rộng phải dùng dữ liệu synthetic, ghi digest, fixture revision và kết quả độc lập ở run mới. [S9]

## g. Bàn giao, giới hạn và đóng góp vào báo cáo

| Hạng mục | Trạng thái và người xử lý tiếp |
| --- | --- |
| Đóng góp PR #304 | Yến review; Trung merge. Hai suite push develop được kiểm lại. #264 tiếp tục theo dõi acceptance hệ thống. |
| 27 Must / SRS | Thăng đối chiếu yêu cầu chính thức, ma trận và acceptance từng UC; số 904 không thay 27 quyết định này. |
| Database / Security | Yến xác minh evidence độc lập, TO-BE/WR-06–10 và các gate #293. Thiết kế PR #306 không chứng minh rollout. |
| Scope loyalty | KH-07, DT-03/06 CUT; KH-06 DISABLED/FREEZE, KH-08 LOCKED/FREEZE theo #257. Backend PR #305 chưa thay nghiệm thu rollout KH-06. |
| NFR / UAT / triển khai | Huy bổ sung phép đo đúng tiêu chí và evidence; owner triển khai xác nhận HTTPS, smoke, recovery. Release Gate: HOLD. |
| Báo cáo / slide | Bản DOCX và PPTX sẵn để ghép; chờ Thăng review nội dung, Yến kiểm số liệu và Trang xác nhận mẫu slide dùng chung. |

### Nội dung cho mục 3.3 — đóng góp cá nhân

Phần việc của #4 Tạ Quang Huy: chuẩn hóa test plan và ma trận, bổ sung regression/HTTP/browser, xử lý các yêu cầu RV304, bàn giao TRX/ZIP và checksum, cập nhật tài liệu NFR, triển khai/backup và chương báo cáo QA/DevOps. Chỉ ghi “đã nghiệm thu” cho phạm vi có quyết định reviewer; không ghi release hoàn tất. [S2, S5, S7–S9]

### Gợi ý điền mục 3.2 — nhật ký sử dụng AI

Phiên hỗ trợ ngày 29/11/2026 dùng ChatGPT để rà soát công việc theo issue, đối chiếu yêu cầu với evidence và biên soạn chương/slide từ nguồn repository. Nội dung được kiểm lại bằng source SHA, TRX, manifest và ảnh thật. Các kết luận vượt evidence (full NFR, rollout TO-BE, release) được loại bỏ. Đây là bản ghi hoạt động hỗ trợ trong phiên này; Huy tự xác nhận công cụ, phần đã trực tiếp kiểm tra, điều chỉnh và quyết định cá nhân trước khi đưa vào nhật ký chính thức.

Không điền thay tự đánh giá, thời lượng hay cam kết cá nhân của Huy và các thành viên. Giữ cấu trúc 5 chương của báo cáo #303; ghép phần này vào 2.5.1 và dùng hai đoạn trên đúng vị trí 3.2/3.3. [S12]

## Phụ lục. Nguồn và checksum bàn giao

Mốc bằng chứng: source/checkout b3159dd817cd17b0a67c9f93a713def62429344a. Trạng thái tài liệu: bản bàn giao để review, 29/11/2026. Tham chiếu [S1]–[S14] là nguồn được dẫn trong nội dung.

[S1] [SRS bản cuối dự thảo29/11, PR #301, ecc72e4; mục5 kế thừa tiêu chí v1.0.3](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ecc72e43b37bd02a49f1105783c2d6a07a65c26b/docs/srs/SRS_ban-cuoi_du-thao_29-11-2026.docx)

[S2] [PR #304; phê duyệt của Yến và lịch sử merge](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304)

[S3] [SmartMart CI sau merge — run 46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132)

[S4] [POS browser sau merge — run 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163)

[S5] [Báo cáo QA và handoff PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/06-testing/test-reports/2026-11-27-qa-regression.md)

[S6] [NFR verification: workload, kết quả HTTP và giới hạn](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/06-testing/nfr-verification.md)

[S7] [Test Plan và quy tắc phân loại evidence](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/06-testing/test-plan.md)

[S8] [Hướng dẫn triển khai và rollback](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/07-deployment/deployment-guide.md)

[S9] [Runbook backup/restore và phạm vi rehearsal](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/07-deployment/backup-restore.md)

[S10] [Quyết định scope hệ thống #257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257)

[S11] [Gate Database/Security #293](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/293)

[S12] [Mẫu báo cáo và slide PR #303, 53b9ad3](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/303)

[S13] [Theo dõi nghiệm thu QA #264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264)

[S14] [Handoff evidence tại HEAD 045d9f7c](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#issuecomment-7243945961)

### SHA-256 hai ZIP sau merge

Regression · artifact 15292424460 · 235.578 bytes

9cd1d0c707c9eefed4a8d5f4295ab9e1e4fdf424009cc1b0ecd3c2992bee38ca

ZIP: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132/artifacts/15292424460

Browser · artifact 15293625219 · 4.340.374 bytes

61287fd76c08a20879e2cbbccf7dd0fae3de79ab94c477a4b537f5b7e503c4b1

ZIP: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163/artifacts/15293625219

Mẫu DOCX/PPTX: PR #303 commit 53b9ad362f9615e96031ebacc4e68c47597081c4. Chương giữ A4, Times New Roman 13 và heading của báo cáo. Slide theo theme Smart Mart hiện có; chưa xác minh đây là mẫu riêng do Trang bàn giao ở #265. Thăng/Trang xác nhận trước khi ghép và đóng checklist. [S12]
