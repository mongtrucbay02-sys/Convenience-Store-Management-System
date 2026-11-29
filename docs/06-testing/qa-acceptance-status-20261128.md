# QA acceptance status — PR #304, cập nhật 29/11/2026

**Bảng final-head trong [PR #308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308) và [issue #264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264) là bàn giao cuối; các số liệu tại `139b28dd` trong tài liệu này là mốc lịch sử.**

Snapshot đã xác minh tiếp theo là `c4efad3047cd1a1d8d0133a6def2a3be6bc41e19`: [index 11 ZIP/348 payload](test-reports/evidence/README.md), [ledger bất biến](test-reports/evidence/pr308-c4efad30.json), [kết quả nội dung](test-reports/evidence/pr308-c4efad30-verification.json). Regression **915/915**, browser **4/4**, NFR schema v2 **740 mẫu + 75 warmup / 33 nhóm**; đây là evidence **trước remediation RV308**, không phải CI của HEAD sửa review đang chuẩn bị. [Review 6101995553](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6101995553) vẫn REQUEST CHANGES; [owner/kế hoạch/retest RV308-04/05/06/08](pr308-remediation-handoff-20261129.md) giữ gate tương ứng mở. Release HOLD.

[PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) **đã được Yến APPROVED** tại [review 6099635757](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099635757), sau khi xác minh evidence độc lập, và **đã được Trung merge vào `develop` lúc 29/11/2026 10:14:23 UTC+7** (03:14:23 UTC). Merge SHA: **`b3159dd817cd17b0a67c9f93a713def62429344a`**. Trạng thái Draft/REQUEST CHANGES ở các bản trước là lịch sử. Merge gate của PR đã hoàn tất; **Release Gate của hệ thống vẫn HOLD**.

## 0. Lịch sử bổ sung tuần — PR #308 tại 139b28dd

Source `139b28dde140bff92114b30fa78ebb8d667357cb` đã hoàn tất 7/7 workflow: regression 915/915, browser 4/4, isolation A 2 / B 5 / order-fault 15, NFR proxy 1, hai baseline backup, secret scan 0 finding, demo/restore 31 bảng và gói candidate. Đã kiểm 11 ZIP / 348 payload; [ledger có SHA-256/provenance/kết quả từng phần](test-reports/evidence/pr308-139b28dd.json), [bảng dễ đọc](test-reports/2026-11-27-qa-regression.md). Chỉ dùng kết quả này cho 139b; thay đổi số đo hoặc tài liệu sau đó cần CI riêng theo bảng cuối [PR308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308). Review đóng góp mới chưa được tự phê duyệt; Release Gate HOLD.

## 1. Bằng chứng trên develop sau merge PR304

Hai workflow dưới chạy theo sự kiện **push vào `develop`, attempt 1**. Cả hai provenance đều ghi `source_head_sha = checkout_sha = b3159dd817cd17b0a67c9f93a713def62429344a`; `base_sha` và `pull_request` là null đúng với push run.

| Phần | Kết quả sau merge | Artifact ZIP / SHA-256 |
|---|---|---|
| SmartMart CI | [run 46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132): **904/904 PASS, 0 FAIL/SKIP/error/timeout**, 904 tên kết quả duy nhất | [artifact 15292424460](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132/artifacts/15292424460), 235.578 bytes; `9cd1d0c707c9eefed4a8d5f4295ab9e1e4fdf424009cc1b0ecd3c2992bee38ca` |
| Browser POS | [run 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163): **1/1 PASS, 0 FAIL/SKIP/error/timeout**, một Chromium happy path | [artifact 15293625219](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163/artifacts/15293625219), 4.340.374 bytes; `61287fd76c08a20879e2cbbccf7dd0fae3de79ab94c477a4b537f5b7e503c4b1` |

Đã tải hai ZIP, kiểm tính toàn vẹn, đối chiếu TRX counters với từng kết quả, provenance và **6 payload được liệt kê trong hai manifest SHA256SUMS**: provenance/TRX của regression và provenance/TRX/ảnh/trace của browser. Browser tách khỏi 904 ca thường. Không gán lượt NFR/backup/isolation cũ thành lượt chạy lại sau merge.

Phần việc mới ở nhánh `qa/huy-weekly-completion-20261129` được tổng hợp trong [báo cáo hoàn thành theo tuần](huy-weekly-completion-20261129.md). Nhánh bổ sung đã có kết quả riêng tại 139b28dd ở mục 0; không lấy PASS trên `b3159dd8` để xác nhận test mới. Mỗi SHA sau 139b tiếp tục cần kết quả riêng.

### 1.1 Lịch sử sửa RV304 — source 9460e39

Mốc trước merge: source = checkout của SmartMart CI và các workflow QA là `9460e39fc46033167e9f3d76d4da0ed0a42c3065`; đã tích hợp `develop` `f102268690e5ae22a571c71e9c4a887ab2258ca9`. Riêng schema/secret guard dùng merge checkout `acd023b35ad975e335d0eedb0e6adef44802f939` của hai SHA đó. Tất cả run bên dưới là attempt 1, đã hoàn tất SUCCESS tại mốc này; giữ nguyên kết quả lịch sử.

| Phần | Kết quả có bằng chứng tại 9460e39 | Giới hạn |
|---|---|---|
| SmartMart CI | [46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725): **904/904 PASS, 0 FAIL/SKIP/error/timeout**, 2 phút 4 giây; [TRX artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350) | Có bốn named HTTP cases và 15 isolation cases mới; không phải số UC được nghiệm thu |
| Browser POS | [46174016717](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717): **1/1 PASS**; [artifact 15275111076](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717/artifacts/15275111076) | Một Chromium happy path; chưa đủ negative, đổi trả hoặc freeze |
| NFR HTTP | [46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720): **1/1 PASS tạo số đo HTTP**; [artifact 15274599301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720/artifacts/15274599301) | `MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE`; chưa nghiệm thu mọi metric/màn hình HN hoặc deployment |
| Backup rehearsal | [46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753): **PASS baseline/reference**; [full artifact 15274762368](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274762368), [synthetic 15274509410](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274509410) | `--no-owner --no-acl`; 31 bảng/3 view/reference counts, chưa owner/ACL/role/TO-BE/demo recovery |
| ACL/RLS fixture isolation | [46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819): A-only **2/2**, B-only **5/5**, order/fault **15/15 PASS**; artifacts [A 15275205353](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275205353), [B 15274544346](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15274544346), [order/fault 15275240234](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275240234) | Có đủ A→B/B→A; cả 15 ca ghi 33 lần kiểm tra LOGIN/baseline, 15 lần cluster sạch trước và 15 lần sau; không DB/role dư; không là TO-BE acceptance |
| Schema/secret guard | [46174016704](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016704): **PASS** trên merge checkout nêu trên | Không thay audit secrets history, TLS web hoặc deploy |

Đã tải/đọc độc lập **8 artifact ZIP**, kiểm digest ZIP, manifest SHA256 từng file và provenance source/checkout/base/run. Full TRX artifact 15275295350: **234.317 bytes**, SHA256 `eb0dee886a7c6135b80611ce849a29a9d3de35cecfd593d7c49c64e8f588e941`. Digest từng artifact còn lại ở [báo cáo QA duy nhất](test-reports/2026-11-27-qa-regression.md) và protocol liên quan. Dedicated isolation chạy lại cases trong 904; không cộng các run riêng thành số unique tests. Browser/NFR tách khỏi suite thường.

Bảng lịch sử này xác nhận **implementation SHA 9460e39**. Bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) lưu bằng chứng riêng của HEAD trước merge `045d9f7c8966684fd494c16de856d664d95ec266`; mục 1 lưu bằng chứng riêng của merge SHA `b3159dd8`. Không gán lại kết quả giữa các SHA. Browser/NFR dùng fixture nghiệp vụ; PostgreSQL `smartmart_backend` evidence nằm ở suite security riêng.

## 2. Merge gate của đóng góp QA — RV304

| Yêu cầu review | Correction và evidence đã có | Trạng thái review |
|---|---|---|
| RV304-01 | KHO low/out assertions cùng HTML-decode; named HTTP case PASS trong CI 46174016725 | Được chấp thuận trong review 6099635757; đã merge |
| RV304-02 | Backup triggers gồm workflow/schema/reference seed, provenance/report inputs; run 46174016753 PASS, scope baseline-only rõ | Được chấp thuận trong review 6099635757; đã merge |
| RV304-03 | Comment CSRF đúng cashier đã đăng nhập nhưng thiếu token; named POS-02 case PASS | Được chấp thuận trong review 6099635757; đã merge |
| RV304-04 | Đồng bộ status/report/matrix/protocol/chương/slide, tách implementation/history/acceptance | Được chấp thuận trong review 6099635757; đã merge |
| RV304-05 | A-only/B-only/order-and-faults cùng invariants/cleanup evidence ở mục 1.1 | Được chấp thuận trong review 6099635757; giữ nguyên artifact proof |
| RV304-06 | Tích hợp develop f102; sáu workflow SUCCESS, tám ZIP/provenance/checksums được kiểm tra cho 9460e39; final-head có bảng riêng | Đã merge vào b3159dd8; CI sau merge ở mục 1 |

Việc ghi APPROVED ở đây dựa trên review thực tế của Yến và merge thực tế của Trung, không suy ra từ CI xanh. RV304-01…06 đã được xử lý và không cần mở lại nếu không phát hiện vấn đề mới. Không lấy lịch sử 885/889/9460e39 hoặc kết quả sau merge để thay evidence của nhánh bổ sung mới.

## 3. Trạng thái theo issue và phần còn thiếu

Trong inventory 28 issue được giao Huy, **21 issue đã đóng với lý do `not_planned` để hợp nhất công việc; 7 issue còn mở: #44, #103, #242, #244, #245, #264, #265**. Đóng để hợp nhất không phải nghiệm thu PASS. Bảng dưới ghi mốc đã xác minh và phần còn thiếu; tiến độ bổ sung theo tuần được tách tại [báo cáo tuần](huy-weekly-completion-20261129.md).

| Issue | Đã có | Phần còn thiếu |
|---|---|---|
| #76 | ADR-003: PostgreSQL 17/Supabase; runtime .NET 10 MVC/Razor, EF/Npgsql, custom AUTH, GitHub Actions | Nhóm xác nhận tài liệu thống nhất; ADR-001 React/MySQL là lịch sử |
| #44 | Guard có Gitleaks current/history0 finding tại 139b; env/.gitignore và các security probes đã có | Mật khẩu Admin thực, TLS/config triển khai và nghiệm thu security đầy đủ |
| #103 | Demo 100 sản phẩm / 120 hóa đơn, đối soát BC02/03/06, dump/restore31 bảng và cleanup PASS tại 139b | Trung review độc lập dữ liệu/demo cuối; không suy ra backup staging lịch sử |
| #244 | Một POS flow chạy trên4 browser PASS tại 139b,12 viewport; README và cổng candidate đã có | Browser phạm vi rộng hơn; nối gate vào CD thực theo quyết định #242 |
| #264 | PR304 đã được chấp thuận và merge; 904 ca thường và browser 1/1 sau merge đã xác minh; historical isolation/NFR/restore giữ đúng SHA | CI/review riêng cho nhánh bổ sung; per-UC acceptance, WR-06–10/TO-BE, NFR/UAT, demo recovery và sign-off hệ thống |
| #242 | Runbook/publish guide; main ruleset 25212210 có một approval, chặn xóa/non-fast-forward; không có required checks trong ruleset đã đọc | Required checks phải được owner xác minh/cấu hình; clean deployment, schema adoption, HTTPS và URL thực tế chưa được xác nhận |
| #245 | Chương Markdown và bản DOCX QA/deploy được chuẩn bị trong nhánh bổ sung | Bàn giao, ghép báo cáo cuối và review tài liệu theo scope đã chốt |
| #265 | Outline và bản PPTX QA/deploy được chuẩn bị trong nhánh bổ sung | Bàn giao/review nội dung và tích hợp deck cuối; artifact không tự xác nhận nghiệm thu hệ thống |

## 4. Scope loyalty #257

Nguồn: [quyết định](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563), [Trung đồng ý](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898). Scope đã thống nhất; chưa đồng nghĩa code đã tích hợp/nghiệm thu.

| Scope | Thực trạng | Gate còn lại |
|---|---|---|
| KH-06 DISABLED/FREEZE | Scope ở dependency [PR #307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307); chưa có evidence nghiệm thu trên SHA cuối tích hợp cùng PR305 và DB remediation | Owner review/tích hợp + LF-01/02/05/06 theo RV308-06 |
| KH-07 CUT | Quyết định cắt scope | LF-04, đối chiếu SRS/UI cuối |
| KH-08 LOCKED/FREEZE | Mốc lịch sử 28/11 của [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305): head `62624297503554bb6e0b8247bccb6d9d8b8a5e41`, [CI 46160292820 PASS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160292820), đề xuất khóa endpoint/service kể cả Admin trước mutation. Bằng chứng đó không xác nhận code đã tích hợp vào baseline b3159dd8 | Review/tích hợp dependency hiện hành theo PR305/#257, UI và LF-03 trên candidate cuối |
| KH-01–05, NH-09, BC-09–11, KM-05/06 KEEP; DT-03/06 CUT | Scope đã đồng ý | Retained-flow regression, LF-07, trace SRS/UI |
| Dữ liệu/rollout | Giữ lịch sử/31 bảng; LF-01…08 **chưa chạy trên scope cuối tích hợp** | LF-08, D5 review, demo restore và owner approval |

AS-IS ACL và các test tích điểm lịch sử không chứng minh DISABLE/FREEZE. Không tính chức năng CUT/DISABLED là một active use case PASS.

## 5. Release gate của hệ thống

**HOLD:** cần SRS/27 Must được chấp thuận và evidence từng UC; backend WR-06–10, TO-BE ACL/RLS và D1–D7; freeze đã tích hợp cùng LF-01…08; browser negative/đổi trả; NFR/UAT đầy đủ; demo recovery/owner/ACL; schema adoption, HTTPS/staging, release SHA và sign-off. Những phụ thuộc này được theo dõi riêng, không yêu cầu Huy triển khai toàn bộ backend/security trong PR QA. Merge PR #304 không cho phép tự release, migration hoặc đóng issue.

Shared Supabase chỉ dành cho kiểm tra đọc được phê duyệt; không seed, DML, reset, migration, load test hoặc checkout. Không ghi credentials trong Git/artifact.

## 6. Lịch sử — không dùng làm kết quả revision mới

- `9460e39fc46033167e9f3d76d4da0ed0a42c3065`: lịch sử sửa RV304 với sáu workflow/tám ZIP ở mục 1.1. `045d9f7c8966684fd494c16de856d664d95ec266`: HEAD trước merge, evidence trong bảng final-head của PR304. Hai SHA này tách biệt với merge SHA `b3159dd8` và nhánh bổ sung hiện tại.
- `dd7d6214d66134da4712058edd806b73022cd346`: [CI 46166373892](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892), 889/889, 2 phút 6 giây; [artifact 15272415158](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892/artifacts/15272415158), ZIP 225.617 bytes, SHA256 `515599bcccb59f01d0d417fb39893160fb9a11c543820a14268d1c5aad9b9b8a`; merge checkout `a79cb75d1a9e673ad3dba73fc16481acf35c16a8`. Đây là baseline trước RV304.
- `baa30035fca25b643ea83b45c5e8552a72d80cfd`: 885/885, 16 security cases có TRX; [CI 46160034408](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160034408), artifact 15268614279. Artifact 15269239935 mà reviewer đã kiểm tra cũng thuộc suite 885, không phải artifact 904 của các SHA sau đó.
- `5325248f028af730008db64c2600cd0fd0c2cc62`: [CI 46165517162](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517162), 888 PASS/1 FAIL/0 SKIP do positive assertion KHO-01 chưa decode HTML. Fix `38aadc5` đã được các lượt `9433da3a`/`dd7d6214` xác minh xanh. RV304-01 đã sửa tiếp **negative** assertion ở 9460e39 và named KHO test PASS; lịch sử này giải thích hai lần chỉnh assertion.
- Browser/NFR/baseline restore đầu tiên tại `5325248` được giữ trong [browser protocol](e2e-pos-protocol.md), [NFR evidence](nfr-verification.md) và [backup runbook](../07-deployment/backup-restore.md). Số đo của run cũ không được gán sang SHA mới.
