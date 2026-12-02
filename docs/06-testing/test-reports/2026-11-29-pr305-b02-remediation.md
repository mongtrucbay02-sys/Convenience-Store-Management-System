# PR #305 — B02 fail-closed và bàn giao F305-R01–R10

> **Snapshot lịch sử.** Bàn giao hiện hành theo HEAD 42bb543/base 86b1180 và CI 979/979 tại [báo cáo ngày 02/12](2026-12-02-pr305-final-handoff.md). Giữ nguyên số liệu/provenance cũ bên dưới; không coi 895/901/local 946 là CI của HEAD mới. Hồ sơ bổ sung đang cục bộ, không phải approval/rollout.

Trạng thái: đã kiểm chứng cục bộ theo evidence bên dưới; CI HEAD mới, human review và release vẫn chờ.
Refs #257, #266, #293, #264, PR #305/#306.

## Phạm vi và nguồn

- Reviewed/published HEAD cũ: `05a38051a3834c32765d7864b3e85afccbe3ffb7`.
- Develop đã fetch: `b3159dd817cd17b0a67c9f93a713def62429344a`.
- Local merge đồng bộ: `f2c20b471d2f9ba79d2c84e717c158bb43308fa9` (hai parent: HEAD cũ và develop). Không có xung đột; không push hoặc merge PR.
- [D5 V2 #306, 887736d](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/887736dfa49a9c552dcb3257c6477a619abbf806/docs/04-system-design/database/security-contract/d5-loyalty-freeze/D5-02-security-contract-v2.md): Core A + B2 đề xuất có điều kiện; B1/B3 HOLD. Không suy ra quyền triển khai từ quyết định scope.
- R01 đầy đủ trong review chính thức của Yến: chỉ cộng khi có rule hiệu lực TRUE; empty/future-only/FALSE giữ 0 điểm, rate NULL, không TICH_DIEM. Fixture lịch sử TRUE vẫn giữ hành vi.

## Bàn giao theo finding

| Finding | Thực hiện / ranh giới |
|---|---|
| R01 | Loại fallback 10000 khi không có rule hiện hành. Không sửa công thức điểm của rule TRUE hợp lệ. |
| R02 | Reference seed bản freeze truyền FALSE rõ ràng khi bảng trống; không sửa rule cũ, không tự tắt rule TRUE đã có. Seed không thay executable cutover B04. |
| R03 | Không sửa EF default TRUE, entity default, snapshot hoặc baseline migration đã merge. Không thêm migration/DDL. Các default còn là dependency Yến review tại #293. |
| R04 | Test checkout empty/future-only TRUE/FALSE/effective FALSE/historical TRUE; seed fresh/repeat/history; thu hồi đủ/thiếu/0, retry, partial returns, concurrency và rollback. Restore drill phải ghi riêng phạm vi owner fixture và giới hạn ACL. |
| R05 | Giữ runbook SQL cũ làm evidence experimental, cấm dùng thẳng live. B04 manifest/fingerprint/cutover/unknown COMMIT vẫn HOLD, Yến/Huy phối hợp. |
| R06 | Đã sync develop cục bộ. Required CI mới chỉ xác nhận sau khi người dùng push; không dùng CI 901 cũ thay kết quả mới. |
| R07/R08 | Chuẩn bị PR body mới ngoài repo; nhật ký AI hiện hữu và dòng bổ sung ghi đúng công cụ/giới hạn. Không tự tick approval của người khác. |
| R09 | Bổ sung trạng thái publish/CI của HEAD 05a3805 vào báo cáo cũ, giữ nguyên các mốc evidence cũ. |
| R10 | Backlink D5 V2, A+B2 có điều kiện, B1/B3 HOLD; #305 không phải approval ACL/rollout. |

## Audit writer / seed / bootstrap / repair / restore

- Production checkout đọc rule, chỉ ghi invoice snapshot/ledger, không ghi bảng rule.
- `CustomerRules.EarnedPoints` vẫn có giá trị mặc định phục vụ utility/test lịch sử; caller production duy nhất là checkout, nay chỉ gọi sau guard rule hiệu lực TRUE và luôn truyền rate không null. Không suy diễn một utility thuần túy là writer hoặc tự đổi hành vi utility ngoài R01.
- `docs/db/seed_postgresql_reference.sql` là writer reference PostgreSQL dùng cho bản freeze; truyền dang_bat=FALSE rõ ràng khi chưa có rule. Existing TRUE/FALSE giữ nguyên, không tự cutover khi restore.
- `KhoiTaoAdminDauTien` chỉ bootstrap tài khoản/vai trò, không tạo rule điểm. Chưa tìm thấy application writer qua Add/Update DbSet rule trong src/tools/scripts của checkout này.
- Fixture `PostgreSqlRuntimeTests.InitializeAsync` và `CsdlPostgreSqlTam` truyền TRUE rõ ràng để kiểm thử nghiệp vụ lịch sử. Đây không phải seed rollout. `schema_v1.sql` thuộc MySQL lịch sử, không dùng cho PG17.
- Mapping/entity/default PostgreSqlBaseline vẫn có TRUE: bất kỳ writer mới nào bỏ dang_bat có thể kích hoạt; không tuyên bố database fail-closed hoặc effective ACL đã đạt. Cần Yến quyết định default/migration mới nếu duyệt, rà deployment/repair ngoài repo.
- Backup/restore giữ nguyên rule/history; không tự chạy seed sửa điểm. Nếu restore snapshot có TRUE, phải giữ maintenance và xử lý B04 được duyệt trước mở writer, không tuyên bố snapshot đó đã freeze.
- Audit giới hạn ở source/scripts hiện hữu và SQL test. Chưa audit operator scripts ngoài repo, catalog live, mọi caller gián tiếp hoặc quyền thực tế.

## Dependency để đối chiếu tại issue đích (chưa đăng)

- #266 Trung: B02 source/test/evidence; không đóng trước review và CI đúng HEAD.
- #262 Hoài: xác nhận semantics POS/DT lịch sử, các ca partial/retry/concurrency/rollback. Không mở lại DT-03/06.
- #293 Yến: R03 default/writer dependency; B04 executable rollout R05; design approval A+B2, B1/B3 HOLD.
- #264 Huy: độc lập đối soát TRX/ZIP/checksum, exact-role allowed/denied write trên PG17 cô lập, backup/restore và B04–B08.
- #257 Thăng/Trung: SRS theo source cuối, CI/review và release SHA; KH-05/BC-10/KM và lịch sử KEEP.

Các mục trên là bàn giao cục bộ, không giả nhận người khác đã đồng ý hoặc thay đổi trạng thái issue.

## Kiểm chứng

Source đã kiểm thử: `5024b3e06d11cd224f5879b7b2110d7fa196a275`; base `b3159dd817cd17b0a67c9f93a713def62429344a`; local checkout `5024b3e`, merge đồng bộ `f2c20b4`. Commit hồ sơ tiếp theo chỉ thêm/sửa tài liệu/evidence, không đổi source/test/SQL đã kiểm thử.

| Lượt | Kết quả | Mục đích |
|---|---|---|
| Build RED sau sync | Thành công; 1 warning xUnit2031 kế thừa tại ObservedSecurityFixtureIsolationTests:195 | Không sửa test ngoài phạm vi để che warning |
| RED B02 | 18 ca: 14 PASS, 4 FAIL, 0 SKIP | Tái hiện empty/future-only TRUE/FALSE vẫn cộng 4 điểm và fresh seed tạo TRUE |
| Build GREEN | 0 lỗi, 0 cảnh báo | Build production/test trước source commit; bản source content trùng commit 5024b3e |
| GREEN B02 | 18/18 PASS, 0 FAIL/SKIP, 56 giây | Bốn RED chuyển GREEN; các ca lịch sử/recovery tiếp tục đạt |
| Regression theo filter CI | **946/946 PASS, 0 FAIL, 0 SKIP**, 946 tên duy nhất, **9.2217 phút** | 18 ca mới đã nằm trong 946, không cộng thêm |
| Native PG17 dump/restore | PASS, 31 bảng; seed chạy lại 2 lần | Rule FALSE, invoice/line snapshot, ledger, điểm khách, tồn và quỹ không đổi fingerprint |

Filter regression: `Category!=BrowserE2E&Category!=NFRBench`. Không chạy BrowserE2E hoặc NFR trong lượt này; không gọi 946 là mọi ca trong mọi workflow. [Verification JSON](../evidence/2026-11-29/pr305-b02/verification.json), [tên nguyên văn và outcome RED/GREEN/regression](../evidence/2026-11-29/pr305-b02/test-names.json).

Một lượt tổng trước đã dừng để chẩn đoán có 625 ca hoàn tất, trạng thái ABORTED/TestRun Failed, không được tính PASS. Lượt chạy lại giữ nguyên source/test/filter; hai cluster disposable dùng fsync=off/synchronous_commit=off/full_page_writes=off, không dùng cho nghiệm thu durability/NFR. GREEN 18 ca và restore drill dùng cấu hình durability mặc định.

### Tên test mới (cùng prefix PostgreSqlRuntimeTests)

- `LoyaltyB02_CheckoutUsesOnlyAnExplicitEffectiveRule`: empty, future-true, future-false (RED→GREEN); effective-false, historical-true (GREEN giữ nguyên).
- `LoyaltyB02_FreshReferenceSeedIsDisabledAndRepeatDoesNotDuplicateOrAward` (RED→GREEN).
- `LoyaltyB02_ReferenceSeedPreservesExistingRulesAndHistoricalSnapshots` (frozen false/true).
- `LoyaltyB02_HistoricalRecoveryCapsAtBalanceAndPreservesInvoice` (cancel false/true × balance 4/1/0).
- `LoyaltyB02_TwoPartialReturnsRecoverOriginalPointsOnlyOnceInTotal`.
- `LoyaltyB02_ConcurrentCancellationRecoversOnce`.
- `LoyaltyB02_RecoveryFailureRollsBackPointsStockCashAndDocuments` (cancel false/true).

### SHA256 và raw evidence

Evidence root ngoài repo: `outputs/pr305-b02-20261129/` dưới workspace Codex. Không đưa dump, binary hoặc diagnostic log vào Git.

| Tệp | SHA256 |
|---|---|
| `red-20261129-234813/red.trx` | `385d49d2795f52bf74cdbacbb91320e69a8776a84374461cabf7b5344d813478` |
| `green-20261129-235158/green.trx` | `620c49c31cb5526ff069a402b6432693357c371eefb47daed95ef9ac9ef900e8` |
| `full-20261130-000738/full.trx` | `47a97aacba01609ae881271c95207c5060822a3f411fcd105cc38bde0074a584` |
| `pr305-b02-5024b3e-evidence.zip` (449102 bytes) | `5b298e2c2fd842c4da0bd410dfcb4f32bb7e9930a517b55ee74958335269d3ce` |
| `tested-source-manifest.json` (src/tests/tools C#/project + schema/seed/runbook) | `70effce3a37c0c952a0cc13005cf2ebecd32c25957f7cc9c43ef0cf1cb37d70e` |
| Restore dump (ngoài ZIP/Git) | `727f2d979d3efe0cfdeea03c3da057915eefcc49838e09ff2ce1903e79dc276d` |

ZIP gồm raw RED/GREEN/full TRX, TRX aborted tách riêng, source manifests và provenance/restore JSON. Đây là ZIP cục bộ, **không phải artifact CI GitHub**. Đã xác minh TRX bằng verify-trx.ps1, outcome Completed và counters, không chỉ đọc dòng console “Passed”.

Build được thực hiện trước commit lưu source 5024b3e nên ProductVersion của hai DLL ghi merge parent f2c20b4. Đây không phải bản build sạch được stamp SHA 5024b3e: manifest hash nội dung source/test, DLL hash và git diff xác nhận code/test đã build trùng source commit. Required CI phải checkout/build lại HEAD sau push; không che sự khác biệt này hoặc dùng CI 901 cũ thay thế.

Restore drill chỉ dùng owner fixture và dữ liệu tổng hợp, --no-owner/--no-acl; chưa nghiệm thu phục hồi ownership, ACL/RLS, runtime-role hoặc hệ thống Supabase thật. Fingerprint dữ liệu source/restored/seed-rerun cùng `ca0b6b6e5d3519954de358fc73f994c0`; effective rule FALSE. Không dùng baseline restore này thay B04–B08.

Đã kiểm tra cục bộ: không đổi file schema-owner theo guard; không có .env thật được track; git diff --check với cr-at-eol sạch trong phạm vi PR so với develop b3159dd. So sánh toàn range từ HEAD cũ 05a3805 còn 6 cảnh báo blank-line-at-EOF kế thừa từ develop (ci.yml, qa-backup-rehearsal.yml, qa-browser-e2e.yml, qa-nfr-benchmark.yml, README.md và báo cáo QA 27/11); không sửa workflow/tài liệu người khác ngoài phạm vi để che cảnh báo. Ba cổng cluster 55455/55456/55457 đã dừng sau test.

PR body đã chuẩn bị ở `outputs/pr305-b02-20261129/PR305-body.md`, chưa cập nhật GitHub. Bàn giao dependency trong mục trên cũng chưa đăng lên issue hoặc giả nhận đồng ý của thành viên khác.

Không kết nối/ghi shared Supabase, không seed/reset/migration/ACL live; giữ 31 bảng.
Merge và release HOLD tới khi đủ gate. Chưa push, chưa có CI của thay đổi cục bộ.
