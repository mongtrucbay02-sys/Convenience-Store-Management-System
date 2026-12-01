# PR #305 — caller audit, clean-build verification and read-only Supabase

Date: 29/11/2026 (UTC+7). Refs #266, #257, #293, #305.
Published HEAD checked: `62624297503554bb6e0b8247bccb6d9d8b8a5e41`; base `f102268690e5ae22a571c71e9c4a887ab2258ca9`.
Audit target is that HEAD plus the local F305 remediation working tree. No new commit/push or GitHub review was submitted. This report does not close issues or authorize deployment.
This is the verification snapshot before the later frontend/D5 follow-up. The 888-test count and manifest below belong to that snapshot; see [follow-up results](2026-11-29-loyalty-freeze-followup.md) for subsequent UI/test/doc changes.

## Caller audit

Scanned the current `src/` and `tools/` tree (380 C#/SQL/Razor/JS/PowerShell/shell candidate files), inspected matching call sites and both SQL/EF write patterns. Also classified repository SQL seeds, migrations, archived code and test setup separately. Searches include multiline helper calls, `AdjustAsync`, `RecoverAsync`, `DiemHienCo`, `LichSuDiems`, `QuyTacTichDiems`, `diem_hien_co`, `lich_su_diem`, and `quy_tac_tich_diem`. This is a static audit of the recorded snapshot, not a claim about arbitrary future code, direct database clients or the version deployed elsewhere.

| Entry / caller | Operation | Result |
|---|---|---|
| `Modules/Customers/Controllers/CustomersController.cs` — `Adjust` | HTTP manual adjustment | AD authorization remains; scope filter returns 403 `CHUC_NANG_DANG_KHOA` before controller/domain I/O. TN/NK/anonymous do not gain access. |
| `Modules/Customers/Services/CustomerService.cs` — `AdjustAsync` | Internal manual adjustment | Unconditionally returns a faulted Task with the same 403; no transaction or write body remains. |
| `Modules/Customers/Services/CustomerPoints.cs` — `ChangeAsync` | Shared ledger write boundary | `DIEU_CHINH` rejected before context/transaction access. Only this current runtime helper updates `diem_hien_co` and inserts `lich_su_diem`; no additional raw SQL or EF mutation path was found in current application/tool code. |
| `Services/Pos/PostgreSqlPosCheckoutStore.cs` — `SaveOrderAsync` | `TICH_DIEM` | Calls helper only for a linked customer and positive earned points; fixed event type and server-calculated amount, in the checkout transaction coordinated by `PosCheckoutService`. KH-06 disable rollout is separate. |
| `Services/Pos/PosInvoiceCancellationService.cs` — `CancelAsync` | `THU_HOI_HUY_HOA_DON` | Calls helper with negative capped amount and original invoice; customer lock, transaction and duplicate-cancel protection retained. |
| `Modules/Returns/Services/ReturnPointsGateway.cs` — `RecoverAsync` | `THU_HOI_TRA_HANG` | Called by `ReturnOrderService` within its transaction. Uses original invoice point/rate snapshot and prior recovery, caps to balance; not blocked by KH-08. |
| `CustomerService.SaveAsync` and customer input | Customer create/edit | No input field or assignment for editing current points; new points use the database zero default. Delete/anonymize preserves historical balance/events for referenced customers. |
| KH-05 and BC-10 | Read history/report/detail/export | No freeze filter added. Historical `DIEU_CHINH` remains a valid read/report event. |
| `CustomerRules.AdjustedBalance` | Pure calculation | No database write; used by helper, not an alternate adjustment endpoint. |
| `Modules/Customers/Views/Customers/History.cshtml` | Existing manual-adjustment form | Still visible pending frontend owner work; submitting it cannot bypass backend locks. |
| `tools/SupabaseSmoke` | EF probes | SELECT-only transaction, role/TLS guard and rollback; no application host/seed/migration. |

There are **three current direct production helper callers**, for checkout, cancellation and returns; all supply fixed event types, not a client-selected event string. No other HTTP endpoint or runtime writer for manual points/rule configuration was found in the audited snapshot. The sole manual service caller is `CustomersController.Adjust`.

Non-runtime boundaries: migration/schema SQL retains historical event enums and append-only triggers; `docs/db/seed_postgresql_reference.sql` can seed an enabled default rule if none exists. Historical MySQL SQL/test scripts and test fixture SQL are not application endpoints and were not run on live. Removing schema values or blanket ledger INSERT rights would break history/recovery and was not done. Direct SQL by a privileged/trusted database client is outside the application helper lock; this audit does not claim a new DB-level ban on `DIEU_CHINH`.

## Clean-build verification

A fresh source export was made from the published HEAD, overlaid with the local remediation and the new runtime regression test. No `.env`, `.git`, old `bin/obj` or credentials were copied. Repository LF versus checkout CRLF was checked for text equivalence before preserving the checkout bytes. SHA256 manifests match **477 source/test/tool files** to the audited checkout.

- Fresh restore from the local NuGet cache, without copied project assets.
- Fresh solution Release build: **0 errors, 0 warnings**.
- Full test suite on new, disposable loopback PostgreSQL 17 clusters: **888 passed, 0 failed, 0 skipped**, duration **6m28s**. Both clusters stopped after completion. TRX: `isolated-20261129-012603/full-regression.trx` within the clean evidence directory.
- This is a separate clean-build/test execution by the implementing assistant. It is **not** an independent human review, formal reviewer approval or CI for a new unpublished HEAD. The two reviewers must still assess the actual pushed HEAD.

Local source/evidence directory: `outputs/pr305-review-20261129/clean-verification-20261129-012247/` outside the repository checkout. `snapshot.json` and `source-manifest.json` identify the overlay and hashes.
Source manifest SHA256: `341ce2041ee4733d466476ea3551a3f4f4915b5c596a3f0ccfbb2fc362f3b886`.
Clean-run TRX SHA256: `86ee7e028a0fa0af83ca6a11084e8288f432e472258fb3b5362526bcc9f9cc1e`.

## Supabase live — verified SELECT only

Tool built from the clean snapshot; actual connection to the project pooler, no `SET ROLE`, owner fallback or application login. Credentials were supplied only to the process environment and removed afterwards; no credential was written to the repository/report.

| Field | Observed |
|---|---|
| status | passed |
| TLS | VerifyFull; CA and hostname verification enabled |
| current_user / session_user | `smartmart_backend` / `smartmart_backend` |
| roleVerified / readOnly | true / true |
| superuser / BYPASSRLS | false / false |
| mapped tables / views / objects | 31 / 3 / 34 |
| writes | 0 |
| transaction | explicit rollback completed |

Smoke JSON: `live-readonly-20261129-01.json`, SHA256 `aa7935ab05d45ec28967919251436a274f24e7949f81399105fe0920e239af5d`.
Metadata JSON: `live-loyalty-metadata-20261129-01.json`, SHA256 `e9d7183d6321c10d14dc7fe16f130b53321ff4e6a08172feae8c6949abfb0b56`.
Both are in the local `outputs/pr305-review-20261129/` evidence directory, not credentials or row-data dumps.
Portable sanitized copies and machine-readable summary: [verification evidence](../evidence/2026-11-29/pr305-verification/verification.json), with `live-readonly.json` and `live-loyalty-metadata.json` beside it. TRX/build files stay local; their hashes do not by themselves replace independent artifact inspection.

CA downloaded over HTTPS from the public Supabase downloads endpoint; certificate subject `Supabase Root 2021 CA`, SHA256 `700723581420dd1ac98fd7e9ac529f0ef210eadcaf87fc868a3ad7d114c2f3b7`. TLS expectations follow [Supabase SSL documentation](https://supabase.com/docs/guides/platform/ssl-enforcement). No TLS verification bypass or global trust-store modification.

### Additional live metadata (read-only)

- Effective point rule: **id 1, enabled=true, 10,000 per point**. Future rule count **0**. Therefore KH-06 **has not been disabled live** by this verification.
- Effective runtime table rights observed: `khach_hang` SIU; `lich_su_diem` SI; `quy_tac_tich_diem` SIU; `vai_tro` S. All four have RLS enabled and are not owned by runtime.
- The `tr_lich_su_diem_append_only` trigger is present/enabled. No UPDATE/DELETE rights on the ledger were observed, but SELECT/INSERT remain for valid historical recovery.
- D5 is not deployed as SELECT-only on the rule table. No GRANT/REVOKE or rule insertion/update was performed.

## Remaining gates

Read-only smoke proves TLS, exact runtime role and SELECT/materialization of at most one row per mapped object; it does not prove all rows are visible, full RLS policy correctness, business writes/rollback on Supabase, or which application commit is deployed. No live HTTP login was attempted because login writes sessions/audit fields. Business/session/recovery regression is verified only on disposable PostgreSQL.

KH-06 disable rollout, KH-07/D5, frontend control, SRS, backup/restore and independent reviewer approval remain separate release gates. Merge HOLD until new commit/CI and re-review; release HOLD; #266/#293 remain open. No push, merge, issue closure, shared Supabase DML or DDL in this verification.
