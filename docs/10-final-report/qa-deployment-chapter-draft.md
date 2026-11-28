# Chương kiểm thử và triển khai — bản thảo #245

**Bản nội dung để ghép vào báo cáo cuối; chưa phải DOCX đã được nghiệm thu.** Số liệu dưới đây gắn với source/run cụ thể trước đợt sửa RV304. Bảng kết quả revision cuối trong [rolling QA report](../06-testing/test-reports/2026-11-27-qa-regression.md) và [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) được ưu tiên khi bàn giao.

## 1. Chiến lược và phạm vi

Smart Mart kiểm thử ở lớp unit, PostgreSQL integration, HTTP và browser; bổ sung benchmark HTTP và backup/restore rehearsal. [Test Plan](../06-testing/test-plan.md) là kế hoạch duy nhất của #264, gồm AUTH, SP, NH, KHO, POS, KH, KM, DT, BC. [Ma trận](../06-testing/test-cases/candidate-regression.md) đã dùng 27 ID Must do Thăng dẫn từ SRS v1.0.3 trong PR #301 tại `ff68536`; PR nguồn còn open/unmerged và per-UC acceptance chưa hoàn tất. Số test tự động không phải số UC đã nghiệm thu.

Theo [quyết định #257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563) và [lead agreement](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898), KH-06 DISABLED/FREEZE, KH-07 CUT, KH-08 LOCKED/FREEZE; giữ KH-01–05, NH-09, BC-09–11, KM-05/06 và lịch sử, cắt DT-03/06. Hóa đơn mới sau cutoff không cộng điểm; historical reversal hợp lệ trong luồng còn giữ vẫn cần atomic kho/quỹ/điểm. Giữ 31 bảng, không reset dữ liệu.

KH-08 đã có server/service lock và [CI 46160292820 PASS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160292820) ở Draft/unmerged [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305), head `62624297503554bb6e0b8247bccb6d9d8b8a5e41`. PR đó không triển khai KH-06. Vì chưa tích hợp/chấp thuận scope cuối, LF-01…08 chưa được ghi PASS.

## 2. Môi trường và kết quả tự động đã xác minh

GitHub Actions Ubuntu 24.04, .NET 10, EF Core/Npgsql, PostgreSQL 17 cô lập, xUnit/TRX và Playwright Chromium. Dữ liệu tổng hợp; không DML/seed/migration/load trên shared Supabase. Fixture nghiệp vụ dùng admin test riêng; real-login AS-IS ACL probes dùng PostgreSQL service/role riêng, không suy ra effective grants từ app login.

Source PR đã kiểm tra trước sửa RV304: `dd7d6214d66134da4712058edd806b73022cd346`; SmartMart CI merge checkout `a79cb75d1a9e673ad3dba73fc16481acf35c16a8` với develop `f102268690e5ae22a571c71e9c4a887ab2258ca9`.

| Phần | Kết quả có bằng chứng | Giới hạn cần nêu trong báo cáo |
|---|---|---|
| SmartMart CI | [46166373892](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892), 889/889 PASS, 0 FAIL/SKIP, 2 phút 6 giây; [TRX artifact 15272415158](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892/artifacts/15272415158) | Suite thường; chưa phải 27 Must acceptance |
| Bốn HTTP cases | NH-02, POS-02, KHO-01, NH-04 có named PASS trong TRX | Role âm/race và review từng UC còn thiếu; KHO negative assertion cần RV304 retest |
| Chromium POS | [46166373916](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373916), 1/1 PASS | Một happy path login → thêm hàng → tiền mặt → receipt; đối soát tồn/quỹ |
| HTTP benchmark | [46166373917](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373917), PASS tạo raw evidence | HTTP proxies, không full NFR-HN/BM/TC acceptance |
| Baseline restore | [46166373934](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373934), PASS | Baseline/reference counts, không demo/ACL/owner recovery |
| Schema/secret guard | [46166373922](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373922), PASS | Không thay audit lịch sử secret hoặc deployment TLS |

Browser/NFR là hai suite riêng, không nằm trong 889. Revision sửa review phải được chạy lại; tổng test có thể thay đổi khi thêm isolation/fault tests. Không thay tên SHA của run cũ để ghi revision mới PASS.

## 3. Kiểm thử phi chức năng

### 3.1. Hiệu năng và tải

[Benchmark](../06-testing/nfr-verification.md) đã tạo 1.000 sản phẩm, 10.000 hóa đơn synthetic trên 180 ngày, đo 30 requests/proxy và 30 vòng × 5 phiên (3 TN, 1 NK, 1 AD). Checkout kiểm tra thêm 30 hóa đơn và tồn giảm tương ứng. Raw JSON lưu p50/p95/max và samples, trạng thái `MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE`.

NFR-HN-01 cần từ thao tác gõ đến kết quả render ≤ 1 giây; HN-02 đến thanh toán hoàn tất ≤ 2 giây; HN-03 dashboard/báo cáo một tháng ≤ 3 giây; HN-04 các danh sách chỉ định ≤ 2 giây; HN-05 năm người đồng thời vẫn đáp ứng HN. Proxy hiện chỉ đo search/checkout HTTP, Dashboard GET và Kho GET. Vì chưa đo đầy đủ browser, BC-02/03, bốn danh sách SRS và deployment path, chưa kết luận đạt toàn bộ HN. Các số đo lịch sử cụ thể được giữ với đúng run/artifact trong tài liệu NFR, không trộn vào run mới.

### 3.2. Bảo mật, toàn vẹn và tương thích

Có test liên quan role denial, session expiry/logout, CSRF, password hashing, SQL parameterization và giao dịch/rollback/concurrency. Real-login security suite xác minh observed AS-IS grants và denied writes bằng `smartmart_backend`. Các probes không thay TO-BE ACL/RLS, WR-06–10 hoặc acceptance toàn bộ NFR-BM/TV/TT.

RV304-05 yêu cầu bằng chứng hai lớp ACL chạy riêng/đổi thứ tự, fault trong setup/cleanup, role an toàn và baseline không bị biến đổi, không dư DB/role. Cần ghi kết quả trên revision sửa trước khi reviewer chấp thuận contribution. NFR-SD/UAT, ma trận NFR-TC browser/OS/thiết bị và các tiêu chí BT/GH/PL cần criteria/evidence riêng; một Chromium CI không chứng minh toàn bộ tương thích.

Web HTTPS và PostgreSQL TLS VerifyFull là hai lớp khác nhau. Chưa có deployment evidence để ghi NFR-BM-09 hoặc toàn hệ thống đạt chỉ từ kết quả DB TLS.

## 4. Triển khai và kiểm soát phát hành

Kiến trúc triển khai dự kiến: browser → reverse proxy HTTPS → ASP.NET Core MVC/Razor .NET 10 → PostgreSQL 17/Supabase qua private backend role và TLS. [Deployment guide](../07-deployment/deployment-guide.md) có restore/publish/guard, cấu hình runtime, smoke và rollback. Không auto-apply initial baseline lên schema đang tồn tại; adoption #283 và migration do owner duyệt riêng.

CI browser đã có; chưa có bằng chứng required-check/deploy job cưỡng chế PASS trước triển khai. Host/domain, URL HTTPS, cấu hình/secret, clean-checkout handoff, smoke/UAT và rollback thực tế còn chờ xác minh. CI xanh không tự tạo staging.

## 5. Sao lưu và phục hồi

[Runbook](../07-deployment/backup-restore.md) dùng pg_dump custom, checksum, restore vào PG17 mới và đối soát. Rehearsal hiện đã phục hồi schema baseline check-in cùng reference seed, so sánh 31 bảng/3 view và số dòng tham chiếu.

Restore CI dùng `--no-owner --no-acl`; chưa kiểm owner/ACL/global runtime roles/TO-BE, toàn bộ giá trị/giao dịch demo hoặc RPO/RTO. Do đó chỉ mô tả là baseline schema + reference rehearsal PASS. Không viết “full production recovery đạt”, không dùng làm migration acceptance. Dữ liệu dump không được đưa vào repo/artifact công khai.

## 6. Hạn chế, reviewer và hai loại gate

[Review RV304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466) còn yêu cầu assertion, backup input triggers, comment CSRF, docs, isolation/fault proof và final-head CI. Merge QA chờ evidence đúng revision và independent review.

System release vẫn HOLD: SRS/27 Must acceptance, WR-06–10/TO-BE/D1–D7, KH-06/freeze cùng LF-01…08, browser negative/đổi trả, NFR/UAT, demo recovery, schema adoption/HTTPS và sign-off. F289-03/lịch sử danh mục phải được đối chiếu quyết định nguồn trước nghiệm thu liên quan. Những dependency ngoài scope QA được owner khác triển khai; merge đóng góp QA không tự release/migrate/đóng issue.

## 7. Mốc lịch sử để đọc đúng số liệu

Baseline 877 và lượt `baa30035` 885/885, 116 giây, 16 security cases là kết quả lịch sử. Initial source `5325248` có 888 PASS/1 FAIL vì positive assertion KHO chưa decode HTML; đã được fix và chạy xanh ở `9433da3a`/`dd7d6214`. Review RV304 tiếp tục yêu cầu sửa negative assertion. Các mốc này được giữ để truy vết, không phải kết quả revision sửa cuối hoặc báo cáo phát hành đã ký.
