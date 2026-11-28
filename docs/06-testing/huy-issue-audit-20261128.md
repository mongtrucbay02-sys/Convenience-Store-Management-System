# Audit 28 Issue được giao cho Huy

Bản audit được đối chiếu lại theo [review RV304-01…06 của Yến](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466). Đây là inventory công việc/bằng chứng cho tài khoản `tahuy280726-blip`, không thay [test plan](test-plan.md), [QA report](test-reports/2026-11-27-qa-regression.md) hoặc quyết định nghiệm thu. Checkbox chỉ phản ánh đúng yêu cầu có evidence; không tính CI xanh hoặc hợp nhất backlog là hoàn thành toàn issue.

## 1. Mốc bằng chứng sử dụng

Sau sửa RV304, implementation source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065` có [SmartMart CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725) **904/904 PASS, 0 FAIL/SKIP**, [TRX artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350). Browser 1/1, HTTP proxy NFR 1/1, baseline/reference restore, guard và isolation A2/B5/order-fault15 đều PASS. Tám ZIP đã đọc/kiểm checksum/provenance độc lập; run IDs/giới hạn ở [QA status](qa-acceptance-status-20261128.md).

Implementation 9460e39 đã có CI và isolation/fault/order proof; latest documentation/PR HEAD phải có checks riêng được ghi trong PR body, không suy đoán PASS của commit về sau. Mọi kết quả dưới đây có phạm vi; 904 test không đồng nghĩa 27 Must hay 28 issue được nghiệm thu. Bảng không tự thay trạng thái/assignee/hạn/điểm công hoặc tạo lại các mốc sprint đã qua.

## 2. Đối chiếu từng issue

| Issue nguồn | Theo dõi tại | Đã có / phần còn thiếu |
|---|---|---|
| [#13](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13) | #254 | Bàn giao thiết kế UI cần Trang xác nhận file/quyết định; chưa có evidence đủ để ghi hoàn thành |
| [#14](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/14) | #242 | CI build/test/publish đã có PASS; required checks và gate deployment cần owner xác minh/cấu hình |
| [#15](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/15) | #264 | Canonical test plan đã có; review/acceptance cuối còn thiếu |
| [#16](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/16) | #264 | 27 Must có nguồn PR #301; per-UC evidence chưa đủ; không xác nhận hồi tố mốc tuần 4 |
| [#17](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/17) | #293 | Migration/adoption/rollback cần owner duyệt; baseline rehearsal không chứng minh TO-BE migration |
| [#39](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/39) | #257 | Issues/PR tracking đã có; GitHub Projects và yêu cầu scope/tracking của issue cần xác nhận, không dựng lịch sử hồi tố |
| [#40](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/40) | #264 | CI/synthetic fixtures có evidence; seed demo cuối #103 chưa nghiệm thu |
| [#41](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/41) | #264 | Đã có bug template và quy định target sửa lỗi nặng trong hai ngày ở plan; áp dụng nhãn/severity/SLA thực tế và Trung review còn cần xác nhận |
| [#42](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/42) | #264 | AUTH/SP/NH/POS có test; cần official UC/actor/method/result và per-UC reviewer |
| [#43](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/43) | #264 | API AUTH/SP có test và TRX; cần gắn từng yêu cầu với evidence đúng SHA, không dùng tổng suite thay coverage |
| [#44](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/44) | #242 | Guard/role/session/CSRF probes có; secret-history audit, runtime TLS/config và bootstrap exact-role còn gate |
| [#76](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/76) | #257 | Runtime .NET 10 MVC/Razor + Npgsql/PG17 theo ADR-002/003; ADR-001 React/MySQL là lịch sử; nhóm cần thống nhất tài liệu |
| [#101](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/101) | #264 | Baseline schema/reference PG17 restore hiện đã PASS; không xác nhận backup/milestone sprint 2 hồi tố hoặc demo/ACL/owner recovery |
| [#102](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/102) | #264 | Có regression NH-KHO-POS/stock/concurrency; per-case giá vốn/thẻ kho/defect và exact-role acceptance cần đối chiếu |
| [#103](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/103) | #103 | Fixture thường và NFR seed có; checkbox lịch sử không thay demo seed cuối và đối soát BC-02/03/06 |
| [#104](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/104) | #264 | NH-04/POS-02 HTTP bổ sung đã PASS tại 9460e39; role âm/race/official acceptance còn thiếu |
| [#115](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/115) | #257 | Không tạo tag/biên bản demo sprint 2 hồi tố; seed và bàn giao hiện tại theo #103 |
| [#151](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/151) | #264 | Regression hiện tại theo #264, staging theo #242; không gán current PASS cho nghiệm thu giữa kỳ cũ |
| [#164](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/164) | #257 | Các mốc báo cáo giữa kỳ/sprint/tag cần evidence lịch sử hoặc quyết định scope; không tự tái tạo |
| [#181](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/181) | #264 | Đã có pg_dump/pg_restore baseline/reference cô lập; mysqldump và mốc cũ không tương đương runtime PG17; full recovery còn thiếu |
| [#182](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/182) | #264 | KH/KM/DT/POS có regression từng phần; KH-08 code/CI riêng PR #305 chưa merge; KH-06 chưa tắt; LF-01…08 cuối chưa chạy |
| [#183](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/183) | #264 | NFR HTTP đã có raw samples 1.000 SP/10.000 HĐ/5 phiên và basic security probes; full HN/BM/TC, UI latency/đúng endpoints và approved thresholds/convention chưa nghiệm thu |
| [#242](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/242) | #242 | Deployment guide/README đã có; HTTPS/URL, clean deployment, required checks, secrets/config và schema adoption chưa được xác minh đầy đủ |
| [#243](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/243) | #264 | DT/report được theo dõi hợp nhất; browser riêng #244; NOT PLANNED không có nghĩa test PASS |
| [#244](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/244) | #244 | Chromium thật một POS happy path đã PASS, có TRX/trace/ảnh và README hướng dẫn chạy/CI/artifacts; negative, đổi trả/freeze và enforce-before-deploy chưa hoàn tất |
| [#245](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/245) | #245 | Chương QA/deploy Markdown draft đã cập nhật; gộp/review Word cuối chưa được xác nhận |
| [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264) | #264 | Canonical plan/report, 27-ID crosswalk, HTTP/browser/NFR/restore contribution đã có; RV304 correction đã kiểm thử tại 9460e39; latest-head/reviewer decision và system acceptance còn gate riêng |
| [#265](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/265) | #265 | Outline QA/deploy là draft; cần chốt scope theo #257, mẫu #6 và bàn giao/review PPTX cuối; không suy ra hoàn thành từ outline |

## 3. Ưu tiên sửa trong contribution QA

1. Bàn giao RV304-01…06 cho reviewer: assertion KHO/comment CSRF, backup triggers, docs, A-only/B-only/reverse/fault proof đã có evidence ở 9460e39. Kiểm final documentation HEAD theo PR table rồi xin reviewer quyết định; không tự ghi APPROVED.
2. Duy trì 27-ID crosswalk và bốn HTTP case có actor/assertions, đồng thời giữ rõ negative/race/manual/per-UC review chưa hoàn tất.
3. Gắn đúng giới hạn browser một happy path, NFR HTTP proxies và baseline/reference restore; không để các dòng cũ “NOT RUN tất cả” lấn át kết quả đã có.
4. Báo dependencies owner: WR-06–10/TO-BE/D1–D7, KH-06/freeze integration, demo/BC reconciliation, NFR/UAT/full recovery, HTTPS/schema adoption và final DOCX/PPTX.

Những dependency hệ thống không được tự gộp thành nhiệm vụ sửa backend của Huy trong PR QA. Chúng vẫn cần owner và acceptance riêng.

## 4. Lịch sử audit/review

- Audit gốc 28/11 ghi nhận 28 issue truy xuất ở trạng thái OPEN, một số reopened, trong khi comment của Yến ghi hợp nhất bằng NOT PLANNED. Đây là mốc quan sát lịch sử; muốn đóng/mở lại cần đọc timeline và quyết định nhóm trưởng, không tự sửa hàng loạt.
- [Yến QA-01…07](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092820134) và [REQUEST CHANGES](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092830408) là review trước; [Thăng QA-02/04](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6094976252) cung cấp 27 Must/NFR nguồn PR #301.
- PR #300 merge tài liệu security proposal, không tự nghiệm thu D1–D7/WR-06–10. Quyết định #257 về scope cũng không thay implementation proof.
- Các mốc suite 877/885 và synthetic-only backup được giữ trong rolling report. dd7/889 cùng browser/NFR/baseline restore là baseline trước RV304; corrections ở 9460e39 đã được six-workflow verification, vẫn cần reviewer chấp thuận trước merge.

## 5. Gate và checklist

Checkbox yêu cầu đã có template/plan/test chỉ đánh dấu theo đúng evidence của phần đó; không đánh dấu ngược lịch sử, không ghi whole-feature PASS từ một probe. “Đã có quy định xử lý hai ngày” khác “mọi lỗi đã xử lý trong hai ngày”. Không dùng số checkbox để suy ra tỷ lệ hệ thống đạt release.

[QA status](qa-acceptance-status-20261128.md) theo dõi merge gate; final-head results ở report/PR body. System release vẫn HOLD theo các dependency nêu trên. Audit tài liệu này không tự đóng issue, merge PR, deploy hoặc ghi shared Supabase.
