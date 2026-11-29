# Test Plan — Smart Mart

Version 1.4 — đồng bộ nguồn SRS theo R1 của PR308, giữ execution RV304/b315 làm lịch sử. Canonical plan cho #264; owner Tester/DevOps, per-UC/release acceptance còn cần reviewer. [QA status](qa-acceptance-status-20261128.md) phân biệt kết quả đã chạy, lịch sử và các gate còn mở; [rolling QA report](test-reports/2026-11-27-qa-regression.md) là báo cáo kết quả duy nhất.

## 1. Scope và căn cứ

Một cửa hàng; AUTH, SP, NH, KHO, POS, KH, KM, DT, BC. Runtime .NET 10 MVC/Razor, EF Core/Npgsql, PostgreSQL 17. 27 ID Must lấy từ SRS v1.0.3 qua [PR #301 của Thăng tại ecc72e4](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ecc72e43b37bd02a49f1105783c2d6a07a65c26b/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md). PR nguồn còn open/unmerged; danh tính UC đã có nguồn nhưng SRS revision và per-UC acceptance cuối còn chờ review. [Đối chiếu R1](test-cases/srs-reference-review-20261129.json) giữ nguyên 27 ID/issue, 9 tiêu chí BM, 5 HN và 3 TC; execution b315/139b vẫn là các snapshot lịch sử, không được đổi SHA theo nguồn SRS mới.

Không dùng các tài liệu candidate/SIMULATED `acceptance-criteria.md`, `moscow-priority.md` hoặc FR/NFR đề xuất làm chứng cứ nghiệm thu chính thức. Loại trừ bank integration, PII thật và destructive tests trên production/shared Supabase.

### Loyalty DISABLE & FREEZE — #257

Nguồn: [quyết định](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563), [lead agreement](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898).

- KEEP KH-01–05, NH-09, BC-09–11, KM-05/06; CUT DT-03/06 và KH-07; DISABLED KH-06; LOCKED KH-08 ở server, gồm direct requests.
- Sau cutoff được phê duyệt: `diem_cong=0`, `so_tien_mot_diem=NULL`, không `TICH_DIEM`/tăng điểm; missing-rule fallback hoặc future active rule không được bật lại accrual. Giữ 31 bảng, quy tắc và lịch sử.
- Hủy/trả hóa đơn mới không điểm không sinh loyalty movement; lịch sử chỉ reversal hợp lệ, không lặp/âm điểm, stock/cash/refund atomic. Giữ BC-10 và khuyến mãi.
- KH-08 có evidence code khóa endpoint/service tại **mốc lịch sử** [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305), head `62624297503554bb6e0b8247bccb6d9d8b8a5e41`, [run 46160292820](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160292820). Scope KH-06 nằm ở dependency [PR #307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307). Cả hai cần tích hợp/retest theo [RV308-06](pr308-remediation-handoff-20261129.md#4-rv308-06--sha-tích-hợp-cuối); không dùng run cũ để chứng minh HEAD dependency hiện hành hoặc develop đã có freeze.
- LF-01…08 trong [matrix](test-cases/candidate-regression.md) vẫn NOT RUN trên scope cuối tích hợp. D5 privilege narrowing và live rollout cần migration/backup/approval riêng. Không ghi PASS active functionality cho chức năng CUT/DISABLED.

## 2. Chiến lược và môi trường

| Lớp | Cách kiểm | Evidence |
|---|---|---|
| Unit | Service boundaries, validation, rounding | Named TRX result |
| PostgreSQL integration | Giao dịch thật, rollback, concurrency, DB invariants | TRX + DB assertions |
| HTTP | Auth/session, role, CSRF, stale version, validation, retry | Response/assertions và DB before/after |
| Browser | Chromium login/POS happy path; mở rộng negative/đổi trả sau | TRX, screenshots, Playwright trace |
| NFR/recovery | Raw HTTP proxy samples, security probes, baseline restore; nghiệm thu metric/recovery đầy đủ riêng | JSON/TRX, checksum/counts, criterion/reviewer |

GitHub Actions Ubuntu 24.04, .NET 10 và PostgreSQL 17 cô lập. Synthetic data; fixture chỉ tạo/xóa database/role do nó sở hữu. Ghi source SHA, merge checkout/base, runner, SDK/PG/browser, seed và UTC+07 business date. HTTP/browser/NFR nghiệp vụ hiện dùng fixture admin PG riêng cùng tài khoản ứng dụng AD/TN/NK; **không dùng kết quả này để khẳng định effective grants của backend role**.

Không đưa secrets/connection strings/PII/dump vào source hoặc artifact. Shared Supabase không phải đích cho seed, DML, reset, migration, load hoặc checkout; live read-only verification cần đúng quyền/đích được duyệt.

## 3. Implementation evidence sau sửa RV304

Source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, tích hợp develop `f102268690e5ae22a571c71e9c4a887ab2258ca9`. [SmartMart CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725), [artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350): **904/904 PASS, 0 FAIL/SKIP/error/timeout**, 2 phút 4 giây. ZIP 234.317 bytes, SHA256 `eb0dee886a7c6135b80611ce849a29a9d3de35cecfd593d7c49c64e8f588e941`. TRX xác nhận bốn HTTP cases và 15 isolation cases mới. Suite thường loại `BrowserE2E`/`NFRBench`; dedicated isolation là rerun cùng cases, không cộng thành unique tests mới.

| Coverage | Kết quả đã xác minh tại 9460e39 | Acceptance chưa hoàn tất |
|---|---|---|
| NH-02 / POS-02 / KHO-01 / NH-04 | Bốn named HTTP tests PASS; KHO negative HTML decoding và comment CSRF đã sửa | Negative role, race, per-UC review |
| Browser #244 | [46174016717](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717), 1/1 Chromium happy-path PASS | Negative/đổi trả/freeze và deploy enforcement |
| NFR | [46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720), 1/1 HTTP proxy benchmark PASS | Full SRS HN/BM/TC và các nhóm khác; UI latency/đúng endpoint/approved convention |
| Backup | [46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753), baseline/reference PASS; triggers theo schema/seed | Demo/full business recovery, ownership/ACL/runtime roles/TO-BE/RPO/RTO |
| Isolation | [46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819), A 2/2, B 5/5, order/fault 15/15 PASS | Reviewer chấp thuận; AS-IS fixture proof không thay TO-BE |
| Guard | [46174016704](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016704), PASS tại merge checkout `acd023b35ad975e335d0eedb0e6adef44802f939` | Secret history/deployed config/TLS |

Tám artifact ZIP đã được tải/đọc độc lập, kiểm ZIP digest, per-file manifest và provenance. [Rolling report](test-reports/2026-11-27-qa-regression.md) giữ chi tiết từng artifact; bảng final-head của [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) ghi checks cho HEAD mới nhất. PASS tại implementation SHA này không dự đoán kết quả commit tài liệu về sau hoặc thay reviewer approval.

## 4. Quy trình thực hiện

1. Chốt source criteria/scope, ID test → UC, actor, expected và owner; phân biệt contribution review với release acceptance.
2. Build/publish/guard; chạy suite thường, kiểm TRX totals và từng named result. Thực thi browser, NFR và restore bằng workflow riêng phù hợp thay đổi.
3. Chạy độc lập/reverse-order/fault các fixture security theo RV304-05. Lưu bằng chứng cleanup và baseline invariants, không bỏ qua lỗi để suite xanh.
4. Thực thi các manual/negative/TO-BE/deployment scenarios còn thiếu trên staging/PG17 được duyệt; ghi PASS/FAIL/BLOCKED/NOT RUN đúng thực tế.
5. Ghi defect, retest, freeze candidate và đối chiếu SHA/run/artifact/checksum; reviewer độc lập kiểm evidence rồi mới đóng gate phù hợp.

Entry: scope/expected được review, build tái lập, synthetic seed, isolated DB/accounts và source revision rõ ràng. Exit của **release**: approved Must được map/chạy, không critical/high còn mở trừ ngoại lệ chấp thuận rõ, NFR đúng metric/threshold đạt, browser/full recovery/deploy/UAT và hai reviewer ký nhận. CI đơn lẻ không thay release acceptance.

## 5. Security Contract #300 / #293

PR #300 đã merge **tài liệu thiết kế**, không tự triển khai D1–D7, WR fixes hoặc ACL migration. [B02 observed contract](../04-system-design/database/security-contract/evidence/observed-contract.json) là AS-IS, không phải TO-BE.

### Tách service và role

- Service A: fixture nghiệp vụ PG17 loopback; admin được dùng để setup/quản trị và các test hiện có. Kết quả nghiệp vụ không chứng minh quyền runtime.
- Service B: PG17 riêng cho role probes; admin tạo baseline/observed DB và disposable LOGIN `smartmart_backend`. Probe business/security kết nối thật bằng login đó, xác minh `current_user = session_user = smartmart_backend`, `row_security=on`, không SUPERUSER/BYPASSRLS/CREATEDB/CREATEROLE. `SET ROLE` một mình không đủ bằng chứng.
- Fixture observed replay đúng table/view/sequence/function ACL từ B02 JSON, bỏ broad baseline grants và thay permissive baseline policy. Fail khi drift/unknown objects; không mở rộng quyền chỉ để làm xanh. Temporary fault-injection grants trong DB riêng phải được nhận diện/thu hồi.
- RV304-05 đã có [run 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819) tại source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`: A-only 2/2, B-only 5/5, order/fault 15/15 PASS. Artifact A [15275205353](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275205353), B [15274544346](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15274544346), order/fault [15275240234](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275240234) đã được đọc độc lập: hai thứ tự có 33 baseline checks với fingerprint không đổi; 15 pre/post cleanup checks sạch, không DB/role dư. Đây là evidence mới cho role/baseline isolation, không thay bằng 16 probes lịch sử và không chứng minh TO-BE.
- Khi có backend/migration được duyệt: tạo fresh baseline và live-like AS-IS → TO-BE, apply Up/Down/re-Up, kiểm catalog/policy/trigger/effective privileges bằng cùng login, rồi chạy nghiệp vụ. Không thực hiện chuỗi này trên shared Supabase.

### Security IDs và trạng thái

| ID | Setup/action | Expected/evidence | Trạng thái |
|---|---|---|---|
| SC-ACL-01 | Recreate AS-IS 31 tables, 3 views, 20 sequences; inspect login/RLS/privileges | Catalog đúng observed contract, không TRUNCATE; guard fail closed | AS-IS probes và RV304-05 isolation proof PASS tại 9460e39 |
| SC-ACL-02 | Backend insert category trong transaction/rollback; DELETE vai_tro, UPDATE ct_hoa_don | Allowed insert đúng tx; denied 42501; invariants giữ nguyên | AS-IS probes PASS tại 9460e39; không là TO-BE acceptance |
| SC-ACL-03 | Reviewed migration trên fresh + live-like; Up/Down/re-Up | Catalog, policy, trigger, ACL và rollback đúng contract | BLOCKED: migration/approval |
| WR-06 / NH02–04 | Draft add/update/remove, confirm race, terminal edits/reopen | Totals/version đúng; tồn chỉ đổi khi confirm; rollback/race an toàn | Exact-role WR-06 V2 chưa được xác nhận |
| WR-07 / AU01–04 | Bootstrap Admin/concurrency, vai_tro SELECT-only, role/CSRF negatives | Một Admin; không UPDATE role; denied không mutation | Exact-role acceptance chưa chạy |
| WR-08 / PO01–02 | AD cancel paid invoice; unauthorized/concurrent cancel/return | Lock target đúng; stock/cash/history reversal atomic, không lặp | Exact-role acceptance chưa chạy |
| WR-09 / QU01–02 | AD settle once; concurrent/stale/insufficient balance | Valid settlement only; rollback; không UPDATE role | Exact-role acceptance chưa chạy |
| WR-10 / PO03–04 | Cashier hold/recall own order; other actor/expired/race | Ownership/max-five/locks đúng, không UPDATE role | Exact-role acceptance chưa chạy |
| RG01–03 | Invalid login/privilege/TLS/row_security; EF/raw/bootstrap | Fail closed/no leak; loopback khác remote VerifyFull | Có role-read guard; runtime write/TO-BE proof còn gate |
| CN01–02 | Last-unit checkout, failure receipt/return/cash/stock | No oversell/partial commit ngoài sequence gaps hợp lệ | Existing ordinary regression; exact-role proof còn thiếu |
| E2E-244 | Chromium cashier → cart → cash → receipt | Trace/ảnh/TRX và stock/cash assertions | 9460e39 1/1 PASS cho một happy path; mở rộng scope còn gate |
| BACKUP-264 | Baseline/reference dump/checksum/restore | Counts 31 tables/3 views và reference data bằng nhau | 9460e39 PASS baseline-only; demo/ACL/owner/full recovery còn gate |

Defect rubric: test ID, SHA, actor/login, HTTP/SQLSTATE, repro, expected/actual, redacted log, severity P0/P1/P2, owner/retest. Denied `42501` đúng expected là negative PASS; `42501` bất ngờ trong luồng được phép là FAIL. Phân biệt deadlock `40P01`, stale `409/40001`, constraint `23514`, credential/TLS. Không đổi lỗi thành SKIP/PASS.

## 6. Official 27 Must traceability

[Matrix 27 dòng](test-cases/candidate-regression.md) dùng `MUST-01…27`/official UC. Tên file giữ để link ổn định. Nguồn PR301 hiện hành `ecc72e4` ghi **27/27 có test liên quan** tại baseline b315 (904/904 và Chromium 1/1 riêng); nguồn ff68536 trước đó ghi 25/27 tại baseline 877. Cả hai là mức liên kết test, không phải số UC đã nghiệm thu. Bốn HTTP gaps NH-02/POS-02/KHO-01/NH-04 đã có test PASS tại 9460e39 và execution b315 được lưu nguyên; vẫn cần evidence/actor/negative/reviewer theo từng UC.

NH-03 chính thức là ngừng hợp tác/xóa NCC; xác nhận nhập kho là NH-06. POS-08 là giữ/gọi đơn; bán đồng thời món cuối thuộc POS-07. Không dùng các nhãn candidate cũ để trace official Must. Bổ sung method, expected, result, SHA/artifact, actor và hai reviewer; row count trùng nhau không chứng minh coverage.

## 7. Trách nhiệm, defect và gate

Tester thực thi/đối soát/report; module owners sửa nghiệp vụ; Yến/Thăng review #264; Trung/Thăng/Hoài chốt source criteria/D1–D7 theo phân công; database/deployment owner phê duyệt thao tác môi trường. Bug dùng [template](../../.github/ISSUE_TEMPLATE/bug_report.md), severity/label/SLA theo #41; không tự coi mục tiêu fix hai ngày là đã đạt.

**Merge PR #304:** sáu yêu cầu RV304-01…06 trong [status](qa-acceptance-status-20261128.md), gồm assertion, trigger, comment, tài liệu, isolation/fault evidence và final-head CI/review. Các correction đã được kiểm thử ở 9460e39; latest-head checks theo PR table và reviewer chấp thuận vẫn là điều kiện riêng.

**Release:** HOLD theo SRS/Must, WR-06–10/TO-BE, freeze/LF, browser negative/đổi trả, NFR/UAT, demo recovery, schema adoption/HTTPS và sign-off. Các phụ thuộc ngoài scope QA có owner/issue riêng; merge QA không tự release/migrate/đóng issue.

## 8. Lịch sử, không thay current validation

- Baseline 877, source `baa30035` 885/885 (16 security probes, 116 giây), và `dd7d6214` 889/889 trước RV304 được giữ trong rolling report.
- Source `5325248`: CI 46165517162 có 888 PASS/1 FAIL/0 SKIP do KHO positive assertion chưa decode HTML. Fix `38aadc5` đã được lượt `9433da3a`/`dd7d6214` xanh; RV304-01 đã tăng độ chắc negative assertion tại 9460e39 và được retest PASS.
- Browser/NFR/baseline restore đã được triển khai/chạy trước RV304; không còn trạng thái chung “NOT RUN”. Những scenario/metric không được các test đó bao phủ vẫn được ghi riêng là chưa nghiệm thu.
