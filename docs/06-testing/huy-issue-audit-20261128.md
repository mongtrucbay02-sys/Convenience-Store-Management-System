# Audit 28 issue được giao cho Huy — cập nhật 29/11/2026

Bản audit này cập nhật sau khi [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) được [Yến APPROVED, review 6099635757](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099635757) và Trung merge vào `develop` lúc **29/11/2026 10:14:23 UTC+7**. Đây là inventory công việc/bằng chứng cho tài khoản `tahuy280726-blip`, không thay [test plan](test-plan.md), [QA report](test-reports/2026-11-27-qa-regression.md) hoặc quyết định nghiệm thu hệ thống. Checkbox chỉ phản ánh đúng yêu cầu có evidence; không tính CI xanh hoặc hợp nhất backlog là hoàn thành toàn issue.

**Trạng thái hiện hành: 28 issue nguồn = 21 issue CLOSED với lý do `not_planned` để hợp nhất + 7 issue OPEN: #44, #103, #242, #244, #245, #264, #265.** Các mục đóng để hợp nhất không được tính là PASS hoặc hoàn thành toàn bộ yêu cầu. Công việc bổ sung theo từng tuần được ghi ở [báo cáo hoàn thành theo tuần ngày 29/11](huy-weekly-completion-20261129.md).

## 1. Mốc bằng chứng sử dụng

**Mốc hiện hành đã xác minh:** merge/source/checkout đều là `b3159dd817cd17b0a67c9f93a713def62429344a`. Hai run đều là **push trên `develop`, attempt 1**:

| Bằng chứng sau merge | Kết quả | Artifact ZIP / SHA-256 |
|---|---|---|
| [SmartMart CI 46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132) | **904/904 PASS, 0 FAIL/SKIP/error/timeout** | [15292424460](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132/artifacts/15292424460); `9cd1d0c707c9eefed4a8d5f4295ab9e1e4fdf424009cc1b0ecd3c2992bee38ca` |
| [Browser POS 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163) | **1/1 PASS, 0 FAIL/SKIP/error/timeout**; Chromium happy path | [15293625219](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163/artifacts/15293625219); `61287fd76c08a20879e2cbbccf7dd0fae3de79ab94c477a4b537f5b7e503c4b1` |

Đã kiểm hai ZIP, TRX, provenance và SHA-256 của **6 payload trong hai manifest**. 904 tên test regression là duy nhất; browser tách riêng. Review/merge của PR304 đã hoàn tất, nhưng 904 test không đồng nghĩa 27 Must hay 28 issue được nghiệm thu.

**Mốc lịch sử:** correction source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065` có [CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725) 904/904 và [artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350), cùng browser/NFR/restore/guard/isolation theo [QA status](qa-acceptance-status-20261128.md). HEAD trước merge `045d9f7c8966684fd494c16de856d664d95ec266` giữ bảng final-head riêng trong PR304. Không gán lại các kết quả lịch sử này cho `b3159dd8` hay revision mới.

Nhánh bổ sung `qa/huy-weekly-completion-20261129` **chưa có CI hoàn tất ở HEAD mới** tại thời điểm cập nhật. Các test, browser target, demo tool/gate và tài liệu bổ sung được theo dõi trong [báo cáo tuần](huy-weekly-completion-20261129.md); không suy đoán PASS từ baseline. Bảng không tự thay assignee/hạn/điểm công hoặc tạo lại các mốc sprint đã qua.

## 2. Đối chiếu từng issue

| Issue nguồn | Trạng thái 29/11 | Theo dõi tại | Đã có / phần còn thiếu |
|---|---|---|---|
| [#13](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13) | CLOSED / not_planned | #254 | Bàn giao thiết kế UI cần Trang xác nhận file/quyết định; chưa có evidence đủ để ghi hoàn thành |
| [#14](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/14) | CLOSED / not_planned | #242 | CI build/test/publish đã có PASS; required checks và gate deployment cần owner xác minh/cấu hình |
| [#15](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/15) | CLOSED / not_planned | #264 | Canonical test plan đã có; review/acceptance cuối còn thiếu |
| [#16](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/16) | CLOSED / not_planned | #264 | Nhánh bổ sung có mapping 27 Must → criteria/actor/method/result đúng baseline; per-UC review còn mở; không xác nhận hồi tố mốc tuần 4 |
| [#17](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/17) | CLOSED / not_planned | #293 | Migration/adoption/rollback cần owner duyệt; baseline rehearsal không chứng minh TO-BE migration |
| [#39](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/39) | CLOSED / not_planned | #257 | Issues/PR tracking đã có; GitHub Projects và yêu cầu scope/tracking của issue cần xác nhận, không dựng lịch sử hồi tố |
| [#40](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/40) | CLOSED / not_planned | #264 | CI/synthetic fixtures có evidence; seed demo cuối #103 chưa nghiệm thu |
| [#41](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/41) | CLOSED / not_planned | #264 | Đã có bug template và quy định target sửa lỗi nặng trong hai ngày ở plan; áp dụng nhãn/severity/SLA thực tế và Trung review còn cần xác nhận |
| [#42](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/42) | CLOSED / not_planned | #264 | AUTH/SP/NH/POS có test; mapping official UC/actor/method/result được bổ sung; per-UC reviewer và CI cho test mới còn mở |
| [#43](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/43) | CLOSED / not_planned | #264 | API AUTH/SP có test và TRX; cần gắn từng yêu cầu với evidence đúng SHA, không dùng tổng suite thay coverage |
| [#44](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/44) | OPEN | #242 | Guard/role/session/CSRF probes có; secret-history audit, runtime TLS/config và bootstrap exact-role còn gate |
| [#76](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/76) | CLOSED / not_planned | #257 | Runtime .NET 10 MVC/Razor + Npgsql/PG17 theo ADR-002/003; ADR-001 React/MySQL là lịch sử; nhóm cần thống nhất tài liệu |
| [#101](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/101) | CLOSED / not_planned | #264 | Baseline schema/reference PG17 restore hiện đã PASS; không xác nhận backup/milestone sprint 2 hồi tố hoặc demo/ACL/owner recovery |
| [#102](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/102) | CLOSED / not_planned | #264 | Có regression NH-KHO-POS/stock/concurrency; per-case giá vốn/thẻ kho/defect và exact-role acceptance cần đối chiếu |
| [#103](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/103) | OPEN | #103 | Fixture thường/NFR seed đã có; tool demo 100 SP/5 NCC/60 ngày và restore được bổ sung trên nhánh mới, cần CI đúng HEAD và Trung xác minh BC-02/03/06 |
| [#104](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/104) | CLOSED / not_planned | #264 | NH-04/POS-02 HTTP đã PASS trong baseline b3159dd8; NH-03 và role âm bổ sung cần CI đúng HEAD; official acceptance còn mở |
| [#115](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/115) | CLOSED / not_planned | #257 | Không tạo tag/biên bản demo sprint 2 hồi tố; seed và bàn giao hiện tại theo #103 |
| [#151](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/151) | CLOSED / not_planned | #264 | Regression hiện tại theo #264, staging theo #242; không gán current PASS cho nghiệm thu giữa kỳ cũ |
| [#164](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/164) | CLOSED / not_planned | #257 | Các mốc báo cáo giữa kỳ/sprint/tag cần evidence lịch sử hoặc quyết định scope; không tự tái tạo |
| [#181](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/181) | CLOSED / not_planned | #264 | Đã có pg_dump/pg_restore baseline/reference cô lập; mysqldump và mốc cũ không tương đương runtime PG17; full recovery còn thiếu |
| [#182](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/182) | CLOSED / not_planned | #264 | KH/KM/DT/POS có regression từng phần; KH-08 code/CI riêng PR #305 chưa merge; KH-06 chưa tắt; LF-01…08 cuối chưa chạy |
| [#183](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/183) | CLOSED / not_planned | #264 | NFR HTTP đã có raw samples 1.000 SP/10.000 HĐ/5 phiên và basic security probes; full HN/BM/TC, UI latency/đúng endpoints và approved thresholds/convention chưa nghiệm thu |
| [#242](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/242) | OPEN | #242 | Deployment guide/README đã có; HTTPS/URL, clean deployment, required checks, secrets/config và schema adoption chưa được xác minh đầy đủ |
| [#243](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/243) | CLOSED / not_planned | #264 | DT/report được theo dõi hợp nhất; browser riêng #244; NOT PLANNED không có nghĩa test PASS |
| [#244](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/244) | OPEN | #244 | Chromium POS 1/1 sau merge đã PASS với TRX/trace/ảnh; bốn browser target và candidate gate mới chờ CI; negative/đổi trả/freeze và CD thực tế còn mở |
| [#245](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/245) | OPEN | #245 | Chương Markdown và bản DOCX QA/deploy được chuẩn bị trên nhánh bổ sung; bàn giao, gộp/review Word cuối chưa được xác nhận |
| [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264) | OPEN | #264 | PR304 đã approved/merged; regression 904/904 và browser 1/1 sau merge đã xác minh; nhánh bổ sung, per-UC/system acceptance vẫn cần CI/review riêng |
| [#265](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/265) | OPEN | #265 | Outline và bản PPTX QA/deploy được chuẩn bị trên nhánh bổ sung; còn bàn giao/review và tích hợp deck cuối theo scope #257, mẫu #6 |


## 3. Công việc tiếp theo sau merge PR304

1. Duy trì evidence sau merge ở #264: `b3159dd8`, regression 904/904, browser 1/1, provenance/manifest/checksum đúng artifact. RV304-01…06 đã được chấp thuận; không sửa lại nếu không phát hiện lỗi mới.
2. Hoàn tất CI/review cho nhánh bổ sung theo [báo cáo tuần](huy-weekly-completion-20261129.md), gồm test NH-03/role âm, mapping 27 Must, browser compatibility, demo/restore và candidate gate; không lấy PASS của SHA cũ thay kết quả mới.
3. Bàn giao tài liệu DOCX/PPTX và evidence mới; reviewer xác nhận đúng phạm vi. Browser POS, HTTP proxy NFR, synthetic demo/restore và policy gate đều giữ giới hạn tương ứng.
4. Theo dõi dependencies owner: WR-06–10/TO-BE/D1–D7, KH-06/freeze integration, CUT negative checks trên code đã tích hợp, BC reconciliation, NFR/UAT/full recovery, HTTPS/schema adoption và tích hợp tài liệu cuối.

Những dependency hệ thống không được tự gộp thành nhiệm vụ sửa backend của Huy trong PR QA. Chúng vẫn cần owner và acceptance riêng.

## 4. Lịch sử audit/review

- Audit gốc 28/11 ghi nhận 28 issue truy xuất ở trạng thái OPEN, một số reopened, trong khi comment của Yến ghi hợp nhất bằng NOT PLANNED. Đây là mốc quan sát lịch sử, đã được thay bằng inventory hiện hành 21 CLOSED/not_planned + 7 OPEN ở đầu tài liệu; không dùng 28 OPEN làm số việc còn mở hiện tại.
- [Yến QA-01…07](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092820134) và [REQUEST CHANGES](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092830408) là review trước; [Thăng QA-02/04](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6094976252) cung cấp 27 Must/NFR nguồn PR #301.
- PR #300 merge tài liệu security proposal, không tự nghiệm thu D1–D7/WR-06–10. Quyết định #257 về scope cũng không thay implementation proof.
- Các mốc suite 877/885 và synthetic-only backup được giữ trong rolling report. dd7/889 và 9460e39/904 là các mốc trước merge với evidence riêng. Tại mốc 9460e39 review còn chờ; Yến đã chấp thuận sau đó và Trung đã merge ngày 29/11. Không sửa ngược các kết quả lịch sử.

## 5. Gate và checklist

Checkbox yêu cầu đã có template/plan/test chỉ đánh dấu theo đúng evidence của phần đó; không đánh dấu ngược lịch sử, không ghi whole-feature PASS từ một probe. “Đã có quy định xử lý hai ngày” khác “mọi lỗi đã xử lý trong hai ngày”. Không dùng số checkbox để suy ra tỷ lệ hệ thống đạt release.

[QA status](qa-acceptance-status-20261128.md) ghi PR304 đã hoàn tất merge gate và kết quả sau merge; [báo cáo tuần](huy-weekly-completion-20261129.md) theo dõi nhánh bổ sung. **System Release Gate vẫn HOLD** theo các dependency nêu trên. Audit tài liệu này không tự đóng issue, merge PR, deploy hoặc ghi shared Supabase.
