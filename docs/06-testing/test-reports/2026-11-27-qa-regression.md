# QA regression report — rolling evidence, updated 29/11/2026

## 0. Latest audited contribution snapshot — c4efad30, before RV308 remediation

Source **c4efad3047cd1a1d8d0133a6def2a3be6bc41e19**, base **b3159dd817cd17b0a67c9f93a713def62429344a**: 7 workflows SUCCESS, **915/915 unique regression results**, **4/4 browser**, NFR **1/1 / 740 measured + 75 warmups / 33 actor-operation groups**, ACL 2/2, RLS 5/5, order/fault 15/15. Independently downloaded and rechecked **11 ZIPs / 348 manifest payloads**, without unlisted payloads. [Immutable run/artifact/checksum index](evidence/README.md), [ledger](evidence/pr308-c4efad30.json), [content verification](evidence/pr308-c4efad30-verification.json).

The c4 source contains the expanded monthly BC-02/03, four list pagination workloads, mixed five-actor checkout and single browser receipt timings absent from the earlier 139b measurement snapshot. It does **not** include the later RV308-01/02/03 remediation or the integrated #305/#307/DB release scope. [Review 6101995553](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6101995553) requests changes; remediation HEAD CI and candidate dispatch are **NOT RECORDED HERE**. The package retains HOLD/deployed=false. [Owners and retest gates](../pr308-remediation-handoff-20261129.md) remain separate.

Final-HEAD delivery is maintained in [PR308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308) and [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264). Office deliverables intentionally retain b315 **904/1** pending Thăng/Trang review and post-merge integration; no human acceptance is inferred from these artifacts.

### 0.1 Historical weekly delivery — PR #308, source 139b28dd

The first weekly implementation commit **139b28dde140bff92114b30fa78ebb8d667357cb** completed **seven successful workflows**. Downloaded and independently checked **11 artifact ZIPs / 348 payload hashes**; the [machine-readable ledger](evidence/pr308-139b28dd.json) contains counters, provenance, actual browser versions, viewport observations and demo/package verification. Both standalone regression and browser outputs match individual result records: **915 unique Passed tests**, including the 11 additions, and **4/4 browser cases**, with zero failed/skipped/error/timeout. Repeated reusable/isolation executions are not extra unique coverage.

All direct QA checkouts equal source 139b28dd and base b3159dd8. The secret guard intentionally checks GitHub's merge checkout **40f61acf163f31f5edb4d94bdf03df48a7a2abb0**; its provenance records the distinction. Every run below is PR308 attempt1.

| Evidence | Run / artifact | ZIP SHA-256 |
|---|---|---|
| Regression 915/915 | [run 46231442100](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442100) / [artifact 15297933194](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442100/artifacts/15297933194) | `d9f0bc7c2a22c2777974b1d5fecd7e20a711aadefce939b6af3ef3bf9e88ce40` |
| Browser 4/4 | [run 46231442102](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442102) / [artifact 15297748936](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442102/artifacts/15297748936) | `3ade02148037c173d278d77be85bfc6554574e21a974be32235a4871292d3e92` |
| Secret scan 0/0 findings | [run 46231442107](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442107) / [artifact 15298645103](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442107/artifacts/15298645103) | `f38e43681313f95dee85d86041d1c883cc7ca14e93bbce9d4fa51a276152c26e` |
| Synthetic backup | [run 46231442138](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442138) / [artifact 15298181913](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442138/artifacts/15298181913) | `fa84408ba859f68456e2d5097139f9f9bffe940c9786ea6fae1d297394ae80a7` |
| Baseline/reference restore | [run 46231442138](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442138) / [artifact 15297997415](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442138/artifacts/15297997415) | `fb2fd374047c0700192bc6c4e61bf27e12f862a131c2b4f0d1381a5ca6a12ede` |
| ACL A-only 2/2 | [run 46231442128](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128) / [artifact 15298142253](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128/artifacts/15298142253) | `997aec2116b5051f23b78709188ca8797a6d5513fe8a6b7bceeae1a09430d8f8` |
| RLS B-only 5/5 | [run 46231442128](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128) / [artifact 15298615864](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128/artifacts/15298615864) | `57823310752de29cf75f7c1086ea9927e54abe46f73849e95267858efe2bbb24` |
| Order/faults 15/15 | [run 46231442128](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128) / [artifact 15298231959](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442128/artifacts/15298231959) | `5cf5eafaf282af72f5dabafa326f56b44c6deab9cdd3b50405ef25e9a87ee580` |
| HTTP NFR proxy 1/1 | [run 46231442105](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442105) / [artifact 15297359882](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442105/artifacts/15297359882) | `1d73ffa23a04549f16d862be3f1c283d5e8067d021f020c7cfa7c97ff80db43f` |
| Demo seed/31-table restore | [run 46231442189](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442189) / [artifact 15297449547](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442189/artifacts/15297449547) | `949648ebd18f754dbf336fa8dad7b113b00a6634f95dc3952753e5c4a0f53588` |
| QA-gated candidate package | [run 46231442189](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442189) / [artifact 15297714620](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442189/artifacts/15297714620) | `ecb6c327d47cd007bd22f480f70386dada83fcaf167aaf97d18f0612b5f55774` |

Demo evidence: 100 products, five suppliers, 20 receipts and 120 invoices across 60 days; BC02/03 revenue 6,960,000 VND, 39,520 closing units, BC06 value 326,040,000 VND. Source and restored JSON are byte-identical for 31 table fingerprints and schema, 17 triggers remain enabled, repeat seed has matching business totals, cleanup leaves zero demo DBs and removes the owned container. DumpSHA256 `d80d992187f64c587dbe68a687f58b63f0888dbfd40acf9dd161d8cc2d9be209`. Synthetic backdated invoice snapshots are not evidence of POS checkout. Restore excludes ownership/ACL.

The candidate package was published only after regression/browser/demo/policy succeeded. Its gates preserve **HOLD / deployed:false**. Secret scan reports zero current/history findings over 480 reachable commits in the merge checkout. These are scoped technical outcomes; independent business review, runtime TO-BE, full NFR, live deployment and system release remain separate.

**Subsequent measurement/evidence commits require fresh CI.** The 139b snapshot does not include the additional exact-report/pagination/concurrent-actor NFR measurements or browser receipt timing; those have their own c4efad30 snapshot in section 0. Remediation after c4 still requires fresh CI. Final-HEAD runs/checksums are maintained in the [PR308 delivery table](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308) and issue264. The Word/PPTX deliverables deliberately retain the accepted post-merge b315 snapshot and label their evidence source.


#264 #293 #300 #243 #244 · PR #304 merged; post-merge evidence verified; system release HOLD.

## 1. Current review and how to read this report

[PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) was approved by [Yến, review 6099635757](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099635757), following independent evidence verification, and merged by Trung into `develop` at **29/11/2026 10:14:23 UTC+7** (03:14:23 UTC). The merge commit is **`b3159dd817cd17b0a67c9f93a713def62429344a`**. The earlier REQUEST CHANGES and Draft state are historical; they are not the current PR status. The QA contribution's merge gate was completed. System release remains **HOLD**.

The latest verified merged baseline is recorded in section 1.1. The PR's final source HEAD `045d9f7c8966684fd494c16de856d664d95ec266`, correction implementation `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, and pre-correction `dd7d6214` remain distinct historical snapshots. The **RV304 final-head validation** table in PR #304 preserves the pre-merge runs and checksums; none is reassigned to the merge commit or a later documentation commit.

The additional weekly work is tracked in [Huy's weekly completion report](../huy-weekly-completion-20261129.md). Source139b28dd now has separately verified results in section 0. Later measurement/evidence updates still require their own CI; they do not inherit that PASS result. A new source HEAD, including a documentation update, requires its own recorded checks.

### 1.1 Verified post-merge baseline — develop b3159dd8

Both workflows below ran on **push to `develop`, attempt 1**. In both artifact provenance files, `source_head_sha` and `checkout_sha` are exactly `b3159dd817cd17b0a67c9f93a713def62429344a`; `base_sha` and `pull_request` are null because these are push runs.

| Evidence | Actual outcome | Run / artifact | Independently computed ZIP SHA-256 |
|---|---|---|---|
| Full regression after merge | **904/904 PASS; 0 FAIL/SKIP/ERROR/TIMEOUT**; 904 unique result names | [run 46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132) / [artifact 15292424460](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132/artifacts/15292424460) | `9cd1d0c707c9eefed4a8d5f4295ab9e1e4fdf424009cc1b0ecd3c2992bee38ca` |
| Chromium POS after merge | **1/1 PASS; 0 FAIL/SKIP/ERROR/TIMEOUT**; login → add → pay → receipt | [run 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163) / [artifact 15293625219](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163/artifacts/15293625219) | `61287fd76c08a20879e2cbbccf7dd0fae3de79ab94c477a4b537f5b7e503c4b1` |

Both ZIPs were downloaded and verified: regression **235,578 bytes**, browser **4,340,374 bytes**. ZIP integrity, TRX counters and individual result records agree; all **six payload files listed by the two SHA256SUMS manifests** match their SHA-256 values. These comprise regression provenance/TRX and browser provenance/TRX/screenshot/trace. The browser case is separate from the 904 ordinary tests. This verification does not claim that the dedicated NFR, backup or isolation workflows were rerun after merge; their accepted historical evidence retains its recorded SHA below.

### 1.2 Accepted RV304 corrections — historical implementation evidence

[Yến's earlier RV304-01…06 review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466) led to the corrections below. Six workflows passed at implementation source **9460e39fc46033167e9f3d76d4da0ed0a42c3065**, including 904 ordinary tests and explicit isolation/fault runs. All eight evidence ZIPs were downloaded, hashed and inspected. Yến's later approval and the merge above complete the PR review disposition without changing those historical execution results.

| Finding | Accepted change in PR #304 | Verified historical implementation evidence |
|---|---|---|
| RV304-01 | KHO-01 decodes the out-of-stock HTML before the negative product assertion, consistently with the low-stock positive assertion | Named KHO-01 Passed in the fresh 904-case TRX; HTML-decoded negative assertion is present in the tested source |
| RV304-02 | Backup workflow triggers on baseline schema and reference seed changes; scope explicitly excludes application/security migrations and ownership/ACL recovery | Both fresh rehearsal artifacts passed; source/reference path filters inspected |
| RV304-03 | POS-02 comment identifies the existing authenticated cashier request missing an anti-forgery token | Named POS-02 Passed; expected 400 and unchanged cart assertions retained |
| RV304-04 | One current status source, distinct historical evidence, and honest E2E/NFR/backup limits across QA/deployment/report docs | Historical/current scope and run/artifact/checksum records reconciled; PR accepted in review 6099635757 |
| RV304-05 | Explicit A-only/B-only runs, both suite orders on one fixture, preparation/cleanup fault probes, role/catalog and residue assertions | A 2/2, B 5/5, order/faults 15/15; all cleanup audits passed; all 15 new cases also Passed in full CI |
| RV304-06 | Incorporate develop f102268690e5ae22a571c71e9c4a887ab2258ca9 and record final-head provenance/checksums | All six checks passed at 9460e39; develop was an ancestor. Final pre-merge validation remains in the PR table; merged baseline is separately verified in section 1.1 |

**PR #304 merge gate:** completed through reviewer approval and Trung's merge. **Release gate:** still HOLD for the separate system requirements in section 6; the QA merge does not approve production deployment or live migration.

### 1.3 Historical execution ledger — implementation source 9460e39

**Source HEAD and direct QA checkout:** `9460e39fc46033167e9f3d76d4da0ed0a42c3065`. **Integrated develop:** `f102268690e5ae22a571c71e9c4a887ab2258ca9`; compare reports zero commits behind, with develop as merge base. These are attempt-1 runs for this source, not results for an unspecified later documentation HEAD.

| Evidence | Actual outcome | Run / artifact | Independently computed ZIP SHA-256 |
|---|---|---|---|
| Full regression | 904/904; 0 FAIL/SKIP/ERROR/TIMEOUT | [run 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725) / [artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350) | `eb0dee886a7c6135b80611ce849a29a9d3de35cecfd593d7c49c64e8f588e941` |
| ACL/RLS-A alone | 2/2; 0 FAIL/SKIP | [run 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819) / [artifact 15275205353](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275205353) | `148747f2a8d86e31917948481e28927ee221640759190eb06b9d81d594e0e1c9` |
| ACL/RLS-B alone | 5/5; 0 FAIL/SKIP | [run 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819) / [artifact 15274544346](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15274544346) | `5e0ece9c95f8edfcb04e333b70e875d6447e5c875344469ceb717fe4cca968d3` |
| Order and fault cases | 15/15; 0 FAIL/SKIP | [run 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819) / [artifact 15275240234](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819/artifacts/15275240234) | `faea92906a1ce58b88583824b98729796d5988dfd7b92d2cb80843e3dfbaf714` |
| Chromium POS | 1/1; 0 FAIL/SKIP | [run 46174016717](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717) / [artifact 15275111076](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717/artifacts/15275111076) | `5db4ea394ab03e6b82c8d771fb5db487d52cefaa53ec30df127d2328037641be` |
| NFR HTTP workload | 1/1; measured proxies only | [run 46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720) / [artifact 15274599301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720/artifacts/15274599301) | `5bf1f527d6cb466c1a25bffb53d270dbbed2006120ad57e845552c9e679875c0` |
| Synthetic restore | PASS; source/restored rows equal | [run 46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753) / [artifact 15274509410](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274509410) | `6b5a17996e5e0b7d280b7544c5ee797bfd743fdca4c12b1650c416512183ec51` |
| Baseline/reference restore | PASS; 31 tables, 3 views; reference counts equal | [run 46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753) / [artifact 15274762368](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274762368) | `a2aaf2adee972fe3a81c2c88c191e6136a108ae4a10d3364e66d03a1f52a6539` |

[Schema/secret guard run 46174016704](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016704) also completed SUCCESS. That guard retained the default PR merge checkout `acd023b35ad975e335d0eedb0e6adef44802f939`; its log identifies the integration of source 9460e39 with develop f1022686. The five QA workflows check out the source HEAD directly, and all eight provenance files confirm it.

**Verification:** every ZIP digest equals the GitHub artifact digest; ZIP integrity and every file listed in SHA256SUMS were checked. TRX counters and all result records agree, with no duplicate test names. Full regression artifact 15275295350 is 234,317 bytes, test duration 2m04s. The four named NH-02/POS-02/KHO-01/NH-04 HTTP cases and all 15 new isolation cases are individually Passed. The 904 cases comprise the prior 889 plus 15 new cases; separate A/B/isolation runs repeat a subset and must not be added to that total. Browser/NFR are separate categories.

**RV304-05 output inspection:** both explicit A→B and B→A cases contain actual start and post-suite invariant output. The 15 order/fault cases contain 15 clean-cluster checks before and 15 after their lifetime, plus 33 real-LOGIN/baseline checks. Every checked baseline fingerprint is `e82934d070905e7ff6c8eee9c3491455b36d20ca9e3f01093f475d96a1dbdc8f`. All three isolated job audits report zero test databases and no smartmart_backend role remaining. Preparation, combined preparation/cleanup, repeated cleanup failure with explicit retry, lifetime cleanup and interrupted business-probe cases are all Passed. These are deterministic test-only faults at the preparation/drop boundaries, not a real network-outage test.

**Historical decision at 9460e39:** implementation/test/workflow corrections were technically verified; reviewer acceptance was still pending at that snapshot. That review subsequently completed as recorded in section 1. The [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) final-head table and post-merge table retain separate source identities; documenting a completed run never assigns it to a newer SHA.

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

The green historical KHO result does **not** dispose of RV304-01: its negative assertion could miss encoded Vietnamese product text. The stricter assertion subsequently Passed in the RV304 run in section 1.3 and remains in the merged baseline. These HTTP/browser application tests use application accounts against disposable PG17; they do not prove approved TO-BE business writes under smartmart_backend.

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
| Official 27 Must | IDs mapped from [SRS PR #301 source ecc72e4](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ecc72e43b37bd02a49f1105783c2d6a07a65c26b/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md). The weekly branch adds method/result mapping to the verified baseline; mapping and selected Passed tests do not establish every UC/negative/security path or independent per-UC acceptance |
| #257 loyalty scope | Lead scope decision exists; KH-08 and dependent rollout work are tracked separately in PR #305 and related scope work. The merged QA baseline does not prove KH-06 disabled, CUT enforcement or LF-01…08 accepted |
| Browser and NFR | One browser POS happy path and measured HTTP proxies exist; broader browser/error/permission and official NFR/UAT acceptance remain open |
| Recovery and deployment | Baseline/reference rehearsal exists; complete demo/ownership/ACL recovery, HTTPS deployment, release profile and required deployment checks remain unverified |
| Final documents / approval | Official SRS, DOCX/PPTX, reviewer sign-offs and exact release SHA remain separate acceptance work |

PR #304 is merged. Keep the remaining system acceptance in #264/#244/#293/#257/#242 and the [weekly completion report](../huy-weekly-completion-20261129.md) open to their own evidence and reviewer decisions; merge does not automatically close any issue. The weekly contribution still needs reviewer approval and CI at its final HEAD; section 0 records the verified first implementation SHA. Write tests and rehearsals remain confined to disposable PostgreSQL 17; shared Supabase receives no DML, seed, reset or migration from this work.

Sources: [canonical test plan](../test-plan.md), [candidate 27-Must matrix](../test-cases/candidate-regression.md), [current acceptance](../qa-acceptance-status-20261128.md), [Yến approval](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099635757), [historical RV304 review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099416466), [earlier QA review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6092820134), [Thăng scope/NFR review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6094976252).

