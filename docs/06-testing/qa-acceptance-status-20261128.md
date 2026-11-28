# QA acceptance status — PR #304

Cập nhật theo [review RV304-01…06 của Yến](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466). Đích tích hợp: `develop`. PR vẫn Draft; **chờ CI trên revision sửa review và reviewer chấp thuận**.

## 1. Bằng chứng đã xác minh gần nhất, trước đợt sửa RV304

Source PR: `dd7d6214d66134da4712058edd806b73022cd346`. SmartMart CI kiểm thử merge checkout `a79cb75d1a9e673ad3dba73fc16481acf35c16a8`, tích hợp với `develop` `f102268690e5ae22a571c71e9c4a887ab2258ca9`. Phải giữ cả source SHA và checkout SHA khi đọc log; chúng không phải cùng định danh.

| Phần | Kết quả có bằng chứng | Giới hạn |
|---|---|---|
| SmartMart CI | [46166373892](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892): **889/889 PASS, 0 FAIL, 0 SKIP**, 2 phút 6 giây; [TRX artifact 15272415158](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892/artifacts/15272415158) | Bộ thường loại trừ `BrowserE2E`/`NFRBench`; số test không phải số UC đã nghiệm thu |
| Browser POS | [46166373916](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373916): **1/1 PASS**, Chromium thật | Một happy path login → thêm hàng → tiền mặt → hóa đơn, đối soát tồn/quỹ; chưa đủ negative, đổi trả hoặc freeze |
| NFR HTTP | [46166373917](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373917): **PASS lượt tạo số đo HTTP** trên 1.000 sản phẩm/10.000 hóa đơn, 5 phiên | `MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE`; chưa nghiệm thu thời gian hiển thị, mọi màn hình HN hay môi trường triển khai |
| Backup rehearsal | [46166373934](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373934): **PASS baseline schema + reference data** | Restore `--no-owner --no-acl`; đối chiếu 31 bảng/3 view và số dòng tham chiếu, chưa xác minh owner/ACL/role/TO-BE hoặc phục hồi bộ demo |
| Schema/secret guard | [46166373922](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373922): **PASS** | Không thay kiểm toán toàn bộ lịch sử secrets, TLS web hoặc xác nhận deploy |

Artifact TRX 15272415158 đã được tải/đối chiếu lại: ZIP 225.617 bytes, SHA256 `515599bcccb59f01d0d417fb39893160fb9a11c543820a14268d1c5aad9b9b8a`. Digest này thuộc run/source dd7 ở trên, không phải artifact của revision sửa.

Các kết quả trên **không xác nhận revision RV304 mới**. Bằng chứng cuối phải ghi source SHA, merge checkout, run/attempt, artifact, SHA256 và số test thực tế trong [báo cáo QA duy nhất](test-reports/2026-11-27-qa-regression.md) cùng bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304); không mặc định suite mới vẫn có 889 ca. Browser/NFR chạy trên fixture nghiệp vụ cô lập với tài khoản ứng dụng; bằng chứng ACL theo login PostgreSQL `smartmart_backend` thuộc suite security riêng.

## 2. Merge gate của đóng góp QA — RV304

| Yêu cầu review | Điều kiện đóng | Trạng thái tại bản sửa tài liệu |
|---|---|---|
| RV304-01 | Assertion KHO-01 chứng minh đúng cả hàng được giữ và hàng bị loại, nhất quán HTML decoding; có retest | Chờ xác minh patch bằng CI mới |
| RV304-02 | Backup workflow theo dõi file schema/reference seed đầu vào; ghi rõ baseline-only và giới hạn migration/ACL | Chờ xác minh workflow sửa và CI mới |
| RV304-03 | Comment CSRF mô tả đúng cashier đã đăng nhập nhưng thiếu token; expected không đổi thành unauthenticated | Chờ kiểm tra diff và CI mới |
| RV304-04 | PR body, status, report, matrix, browser/NFR/backup và chương/slide cùng phân biệt current/history/pending | Đã đối chiếu tài liệu; chờ reviewer kiểm tra |
| RV304-05 | Hai lớp ACL chạy riêng, đổi thứ tự, fault injection setup/cleanup; xác minh role, baseline ACL/RLS và không còn DB/role dư | Chờ evidence trên revision sửa; không miễn trừ ngầm |
| RV304-06 | Tích hợp develop mới nhất, CI liên quan xanh trên revision cuối, chain SHA/run/artifact/checksum đầy đủ | Chờ final-head CI và review độc lập |

Merge gate chỉ hoàn tất khi sáu yêu cầu được chứng minh hoặc reviewer chấp thuận rõ phần còn thiếu. Không dùng lịch sử 885/889 PASS để đóng gate mới.

## 3. Trạng thái theo issue và phần còn thiếu

| Issue | Đã có | Phần còn thiếu |
|---|---|---|
| #76 | ADR-003: PostgreSQL 17/Supabase; runtime .NET 10 MVC/Razor, EF/Npgsql, custom AUTH, GitHub Actions | Nhóm xác nhận tài liệu thống nhất; ADR-001 React/MySQL là lịch sử |
| #44 | Guard CI xanh, một số test role/session/CSRF/hash/SQL parameterization | Audit secrets history, TLS/config của deployment và nghiệm thu security đầy đủ |
| #103 | Fixture tổng hợp product/stock/price/cashier/quỹ; NFR có dataset riêng | Bộ demo cuối và đối soát BC-02/03/06 với owner; NFR seed không thay demo acceptance |
| #244 | Browser thật chạy được một POS happy path | Negative, đổi trả/freeze, rollout và chặn deployment bằng check được owner cấu hình |
| #264 | 889 ca thường, browser, HTTP proxy benchmark, baseline restore và 27-ID crosswalk đã có | RV304 merge gate; per-UC acceptance, WR-06–10/TO-BE, NFR/UAT, demo recovery, reviewer sign-off là gate hệ thống |
| #242 | Runbook/publish guide; main ruleset 25212210 có một approval, chặn xóa/non-fast-forward; không có required checks trong ruleset đã đọc | Required checks phải được owner xác minh/cấu hình; clean deployment, schema adoption, HTTPS và URL thực tế chưa được xác nhận |

## 4. Scope loyalty #257

Nguồn: [quyết định](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563), [Trung đồng ý](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898). Scope đã thống nhất; chưa đồng nghĩa code đã tích hợp/nghiệm thu.

| Scope | Thực trạng | Gate còn lại |
|---|---|---|
| KH-06 DISABLED/FREEZE | Chưa có bằng chứng triển khai tắt cộng điểm mới; PR #305 không bao gồm phần này | Triển khai owner + LF-01/02/05/06 |
| KH-07 CUT | Quyết định cắt scope | LF-04, đối chiếu SRS/UI cuối |
| KH-08 LOCKED/FREEZE | [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305) có khóa endpoint/service, kể cả Admin, trả 403 trước mutation; head `62624297503554bb6e0b8247bccb6d9d8b8a5e41`, [CI 46160292820 PASS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160292820); PR còn Draft, chưa merge | Review, tích hợp, UI và LF-03 trên candidate cuối |
| KH-01–05, NH-09, BC-09–11, KM-05/06 KEEP; DT-03/06 CUT | Scope đã đồng ý | Retained-flow regression, LF-07, trace SRS/UI |
| Dữ liệu/rollout | Giữ lịch sử/31 bảng; LF-01…08 **chưa chạy trên scope cuối tích hợp** | LF-08, D5 review, demo restore và owner approval |

AS-IS ACL và các test tích điểm lịch sử không chứng minh DISABLE/FREEZE. Không tính chức năng CUT/DISABLED là một active use case PASS.

## 5. Release gate của hệ thống

**HOLD:** cần SRS/27 Must được chấp thuận và evidence từng UC; backend WR-06–10, TO-BE ACL/RLS và D1–D7; freeze đã tích hợp cùng LF-01…08; browser negative/đổi trả; NFR/UAT đầy đủ; demo recovery/owner/ACL; schema adoption, HTTPS/staging, release SHA và sign-off. Những phụ thuộc này được theo dõi riêng, không yêu cầu Huy triển khai toàn bộ backend/security trong PR QA. Merge PR #304 không cho phép tự release, migration hoặc đóng issue.

Shared Supabase chỉ dành cho kiểm tra đọc được phê duyệt; không seed, DML, reset, migration, load test hoặc checkout. Không ghi credentials trong Git/artifact.

## 6. Lịch sử — không dùng làm kết quả revision mới

- `baa30035fca25b643ea83b45c5e8552a72d80cfd`: 885/885, 16 security cases có TRX; [CI 46160034408](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160034408), artifact 15268614279. Artifact 15269239935 mà reviewer đã kiểm tra cũng thuộc suite 885, không phải artifact 889 ở mục 1.
- `5325248f028af730008db64c2600cd0fd0c2cc62`: [CI 46165517162](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517162), 888 PASS/1 FAIL/0 SKIP do positive assertion KHO-01 chưa decode HTML. Fix `38aadc5` đã được các lượt `9433da3a`/`dd7d6214` xác minh xanh. RV304-01 yêu cầu tăng độ chắc của **negative** assertion thêm một lần nữa.
- Browser/NFR/baseline restore đầu tiên tại `5325248` được giữ trong [browser protocol](e2e-pos-protocol.md), [NFR evidence](nfr-verification.md) và [backup runbook](../07-deployment/backup-restore.md). Số đo của run cũ không được gán sang SHA mới.
