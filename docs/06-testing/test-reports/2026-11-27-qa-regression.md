# QA regression report — rolling evidence, updated 29/11/2026

#264 #293 #300 #243 #244 · PR #304 · QA contribution under independent review; system release HOLD.

## 1. Current review and how to read this report

[Yến's re-review RV304-01…06](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466) acknowledges the executed QA work and requests six corrections. This revision addresses their source, workflow and reporting scope. **The last verified source before these corrections is dd7d6214; its results are historical evidence for that exact SHA. New RV304 execution is not inferred from them.**

The final source HEAD, actual Actions checkout/base, run IDs, artifact IDs, PASS/FAIL/SKIP counts and ZIP SHA-256 checksums are recorded in the **RV304 final-head validation** table in [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304). Every new QA artifact also carries provenance.json and SHA256SUMS.txt. A report-only commit is a new source HEAD and needs its own checks; results below must not be silently relabelled as that commit.

| Finding | Change in this revision | Acceptance evidence required |
|---|---|---|
| RV304-01 | KHO-01 decodes the out-of-stock HTML before the negative product assertion, consistently with the low-stock positive assertion | Named KHO-01 result in fresh TRX; an incorrectly included encoded Vietnamese product must be detected |
| RV304-02 | Backup workflow triggers on baseline schema and reference seed changes; scope explicitly excludes application/security migrations and ownership/ACL recovery | Fresh synthetic and baseline/reference rehearsal artifacts |
| RV304-03 | POS-02 comment identifies the existing authenticated cashier request missing an anti-forgery token | Existing expected 400 and unchanged cart assertions retained; fresh named test result |
| RV304-04 | One current status source, distinct historical evidence, and honest E2E/NFR/backup limits across QA/deployment/report docs | Consistent tested-source/run/artifact references; independent review |
| RV304-05 | Explicit A-only/B-only runs, both suite orders on one fixture, preparation/cleanup fault probes, role/catalog and residue assertions | Dedicated isolation workflow TRX and cluster cleanup output; full suite must also pass |
| RV304-06 | Incorporate develop f102268690e5ae22a571c71e9c4a887ab2258ca9 and record final-head provenance/checksums | All relevant checks at the final PR HEAD and independent reviewer acceptance |

**Merge gate:** fixes plus reproducible current-head execution and reviewer acceptance. The reviewer REQUEST CHANGES remains active until the reviewer changes it. **Release gate:** separate system requirements in section 6; a QA merge does not approve production deployment or live migration.

## 2. Last verified baseline before RV304 corrections: dd7d6214

Tested source: **dd7d6214d66134da4712058edd806b73022cd346**. SmartMart CI checked out synthetic merge **a79cb75d1a9e673ad3dba73fc16481acf35c16a8**, with develop **f102268690e5ae22a571c71e9c4a887ab2258ca9**. PR remained unmerged.

| Workflow | Observed result at that source | Run / artifact |
|---|---|---|
| SmartMart CI | 889 total/executed/passed; 0 failed, skipped, error, timeout; 2m06s test | [46166373892](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892), [artifact 15272415158](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892/artifacts/15272415158) |
| Chromium POS browser | 1/1 PASS; happy path only | [46166373916](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373916) |
| NFR HTTP proxy | Workflow SUCCESS; full SRS acceptance remains partial | [46166373917](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373917) |
| Baseline/reference restore | Workflow SUCCESS; synthetic and baseline schema/reference scope | [46166373934](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373934) |
| Schema/secret guard | SUCCESS | [46166373922](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373922) |

**Independent artifact inspection repeated for this review:** downloaded ZIP 15272415158 (225,617 bytes), verified ZIP integrity, parsed all 889 UnitTestResult records and counters. ZIP SHA-256: **515599bcccb59f01d0d417fb39893160fb9a11c543820a14268d1c5aad9b9b8a**.

Four named HTTP records are Passed at dd7d6214:

- Nh02_HttpCreateEditDuplicatePhoneStaleVersionAndCsrf.
- Pos02_HttpEditRemoveAndInvalidQuantity_DoNotChangeStockOrCreateInvoice.
- Kho01_HttpStockListFiltersAndNoMutation.
- Nh04_HttpCreateDraftPersistsLinesAndDoesNotMoveStock.

The green historical KHO result does **not** dispose of RV304-01: its negative assertion could miss encoded Vietnamese product text. The stricter assertion introduced by this revision requires a fresh run. These HTTP/browser application tests use application accounts against disposable PG17; they do not prove approved TO-BE business writes under smartmart_backend.

## 3. Historical browser, benchmark and backup evidence

Application-test source **5325248f028af730008db64c2600cd0fd0c2cc62** introduced executed evidence below. These results supersede earlier “browser NOT RUN”, “no NFR samples” and “synthetic-only backup” statements, but remain tied to this historical source.

| Area | Historical execution | Scope and limit |
|---|---|---|
| Browser #244 | [46165517017](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517017); [artifact 15271232265](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517017/artifacts/15271232265); 1/1 PASS | Real Chromium login → add → cash → receipt; invoice/stock/cash reconciliation; screenshot and trace. One happy path, not all Must/negative/return/deployment acceptance |
| NFR workload | [46165517092](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092); [artifact 15271712153](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092/artifacts/15271712153); 1/1 PASS execution | Raw HTTP JSON/TRX; 1,000 synthetic products and 10,000 invoices over 180 days; 30 samples for HN01–04, 30 committed checkouts, 30 rounds × 5 sessions |
| Baseline restore | [46165517023](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517023); [artifact 15271711914](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517023/artifacts/15271711914) | pg_dump/checksum/pg_restore; 31 tables, 3 views, source/restored reference-count parity. Uses --no-owner --no-acl; not ownership/ACL/runtime/TO-BE/full-demo recovery |
| Initial four HTTP additions | [46165517162](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517162); 888 PASS, 1 FAIL, 0 SKIP | Historical KHO positive assertion failed on HTML encoding. Corrected by 38aadc541d3dce1468f154ab5c9d12c26758093f and subsequently passed at 9433da3a and dd7d6214; the new negative-assertion finding is separately RV304-01 |

### Historical HTTP timings (milliseconds; source 5325248f)

| SRS group / actual proxy | p50 | p95 | Max |
|---|---:|---:|---:|
| HN-01: POS search HTTP response | 105.4 | 131.3 | 140.7 |
| HN-02: checkout POST response | 62.9 | 78.2 | 109.3 |
| HN-03: Dashboard GET | 33.5 | 48.1 | 48.6 |
| HN-04: inventory list GET | 24.3 | 33.2 | 34.7 |
| HN-05: five-session rounds, 150 requests | 171.4 | 217.0 | 233.0 |

These are measured HTTP proxies, not complete keyboard-to-render/browser latency or all official endpoints. Numerical comparisons alone do not accept NFR-HN/BM/TC, production-like load, HTTPS, security or recovery. No extrapolation to shared Supabase is made. See [NFR scope](../nfr-verification.md) and [backup scope](../../07-deployment/backup-restore.md).

## 4. Historical AS-IS ACL/RLS evidence and the isolation extension

Source **baa30035fca25b643ea83b45c5e8552a72d80cfd**: [CI 46160034408](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160034408), job 141025102485, [artifact 15268614279](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160034408/artifacts/15268614279). 885/885 PASS, 0 FAIL/SKIP/ERROR/TIMEOUT, 116s. Independently inspected ZIP: 224,048 bytes; SHA-256 **4e6d882f6207bc11eee42d36b84d46e30fd186dd8c60d20f418a3bee577aa83f**.

| Historical named cases | Observed outcome |
|---|---|
| ObservedAclPostgreSqlTests: exact local catalog; denied writes and allowed-write rollback | 2 Passed |
| ObservedSecurityBehaviorPostgreSqlTests: RLS visibility/WITH CHECK; sequence/function/updated_at; exact trigger inventory; append-only history; invoice guard/rollback | 5 Passed |
| SupabaseRuntimeRoleIntegrationTests: actual LOGIN, admin rejection, five unsafe-role variants, session/current-user mismatch, read-write guard rejection | 9 Passed |

Implemented local AS-IS inventory: 31 tables, 3 views, 20 sequences, 3 functions, 31 policies and 17 baseline trigger attachments. Business probes authenticate as a real smartmart_backend LOGIN; postgres is used only for fixture administration on a separate disposable cluster.

That historical run did not demonstrate independent classes, both explicit orders or cleanup fault injection. **RV304-05 adds those checks; their results belong to their own source and artifacts.** The dedicated [isolation workflow](../../../.github/workflows/qa-fixture-isolation.yml) runs A-only and B-only in fresh clusters, then the explicit order/fault suite. It verifies zero remaining test databases and no smartmart_backend role after teardown. Assertions inside the suite check runtime-role safety and baseline ACL/RLS around preparation/cleanup errors. Full CI also includes the new tests; do not hardcode the old 885 or 889 as its expected final count.

Passing these isolated AS-IS probes does not validate live Supabase platform defaults/memberships, approved TO-BE grants, security migrations, or complete WR-06–10 business flows.

## 5. Historical evidence ledger

| Source / stage | Verified test count | CI run | TRX artifact |
|---|---:|---:|---:|
| cc20336566ff3ac12933e3c1c65c36a6553b2000, baseline 27/11 | 877; aggregate log only, 73s | 45874035651 | See run; no independent case-level parse in that review |
| 6df3a6a32439b6d8e89dba6ab9a72a9dcecb3294 | 877; aggregate log, 70s | 46029008105 | 15213202308 |
| f2ccf6dff22d49417b7019e9ef7cbe9e7c693fb8, HTTP cashier flow | 878; aggregate log | 46155721462 | See run |
| b4b28ece76b317625177e4485d898bb619878aac, initial observed ACL | 879; aggregate log, 89s | 46156604109 | 15267778341 |
| 34c2dae83831b254ae433a6dcb03bd9b3f151e95, initial PR304 | 879; aggregate log, 71s | 46156886228 | 15267743766 |
| 6d648ba47b804742718548020c818127eedc3ffd, fixture changes | 879 | 46159089567 | 15269316017 |
| b58d484e4800d91ab51531b49959a054f0d042d7, ACL-A | 880 | 46159646549 | 15268963622 |
| baa30035fca25b643ea83b45c5e8552a72d80cfd, ACL-B | 885; case-level inspection | 46160034408 | 15268614279 |
| 9433da3a0992660cd687e3b926727d24759fc712, four HTTP cases | 889; case-level inspection, 144s | 46165960573 | 15271887149 |
| dd7d6214d66134da4712058edd806b73022cd346, pre-RV baseline | 889; case-level inspection, 126s | 46166373892 | 15272415158 |

The reviewer-inspected historical artifact **15269239935 (885 tests)** is a separate historical ZIP and must not be substituted for any 889-test or new RV304 artifact. Historical synthetic restore startup failure 46156413537 was followed by successful TCP-readiness correction 46156604162 at b4b28ec; neither result is full-demo recovery.

## 6. Separate release acceptance

| System requirement | Current limitation |
|---|---|
| Security contract / WR-06–10 / TO-BE migration | PR #300 merged documentation at develop f1022686; backend corrections, approved migration and D1–D7 sign-offs remain separate dependencies |
| Official 27 Must | IDs mapped from [SRS PR #301 source ff68536](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ff68536fd6e8fcae4fed20975c3fcd2487b66101/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md); class association is not acceptance. Four HTTP additions do not establish every UC/negative/security path |
| #257 loyalty scope | Lead scope decision exists; KH-08 implementation is proposed separately in Draft PR #305. It does not prove KH-06 disabled or LF-01…08 accepted |
| Browser and NFR | One browser POS happy path and measured HTTP proxies exist; broader browser/error/permission and official NFR/UAT acceptance remain open |
| Recovery and deployment | Baseline/reference rehearsal exists; complete demo/ownership/ACL recovery, HTTPS deployment, release profile and required deployment checks remain unverified |
| Final documents / approval | Official SRS, DOCX/PPTX, reviewer sign-offs and exact release SHA remain separate acceptance work |

Keep PR #304 Draft while its reviewer gate is unresolved. Do not close #264/#244/#293 or approve a live migration because QA workflows are green. All changes and write tests in this PR are confined to QA files and disposable CI PostgreSQL 17; shared Supabase receives no seed/reset/migration from this work.

Sources: [canonical test plan](../test-plan.md), [candidate 27-Must matrix](../test-cases/candidate-regression.md), [current acceptance](../qa-acceptance-status-20261128.md), [Yến RV304 review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466), [earlier QA review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092820134), [Thăng scope/NFR review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6094976252).

