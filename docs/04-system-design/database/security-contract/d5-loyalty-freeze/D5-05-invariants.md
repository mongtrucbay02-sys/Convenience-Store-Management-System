# D5-05 — Invariants and acceptance matrix

| ID | Invariant | Enforcement | Required evidence |
|---|---|---|---|
| INV01 | New invoice after cutover: diem_cong=0, rate NULL | effective false + fail-closed checkout | POS false/missing/future-only tests |
| INV02 | No new TICH_DIEM | application checkout; B3 HOLD | application regression + aggregate audit (RLS denial only if B3 approved) |
| INV03 | No new DIEU_CHINH | application controller/service/helper; B3 HOLD | HTTP 403 and direct helper test |
| INV04 | Historical ledger unchanged | SI ACL + existing trigger | before/after fingerprint; UPDATE/DELETE denied |
| INV05 | Historical invoice recovery uses original snapshot | POS/DT transaction | old cancel/return and retry regression |
| INV06 | No fake recovery for zero-point invoice | POS/DT | new cancel/return regression |
| INV07 | Nonnegative balance and no repeated recovery | business logic/constraints | transaction + concurrency tests |
| INV08 | Runtime cannot reactivate rules | ACL A + conditional B2; B1 HOLD | effective ACL and isolated negative writes |
| INV09 | No lost history or unrelated schema/ACL delta | deployment assertions | catalog diff and backup/restore |
| INV10 | KH-05/BC-10/KM retained | read/business paths | regression and role checks |

## Required negative cases
Missing rule, future-only, future enabled rule, unexpected false rule, wrong role/project, ACL drift, failed postcondition, concurrent checkout, restore/seed empty and rerun, rejected ledger rolls back balance. Runtime exact-role SELECT and valid recovery on clone; denied INSERT/UPDATE/DELETE rule; denied sequence nextval only if B1; denied ledger types only if B3. Assert SQLSTATE and intended failure cause, not just any exception. Runtime credentials must not be replaced by owner or SET ROLE for exact-login evidence. 
   
## Evidence requirements
SHA, base/merge SHA, artifact ID, TRX totals/no skipped, checksum verified, test profile, captured UTC, approved cutoff/rule ID, before/after catalog. 895/895 on #305 reviewed SHA is historical CI only; not proof of B02 or D5 changes. Live smoke read-only, client VerifyFull plus exact current/session identity, role attributes and effective rule, aggregate violations since cutover; zero invoices means no observed violations, not business acceptance. No test writes to shared Supabase.

## DR-06 / DR-07 / DR-08 enforcement and fingerprint specification
Application invariants INV01/02/03/05/06/07/10 require business tests; DB privilege invariant INV08 requires effective checks; INV04 requires ACL/trigger and history fingerprint; INV09 is deployment/evidence. B3 and WR-06 are not implemented; no claim of cross-table enforcement.

While all writers are drained, take one consistent read-only snapshot before change and another after commit before resume. Compare a versioned canonical manifest: catalog object identities, owners, definitions, ACL entries and grant options, policies, constraints/indexes and role/sequence privileges sorted by stable keys; rule rows sorted by id; ledger rows sorted by id; invoice immutable loyalty snapshot (id, customer id, diem_cong, so_tien_mot_diem, payment timestamp) sorted by id; customer id and diem_hien_co sorted by id. Validate column names against actual schema in B04. Serialize typed values with explicit NULL, UTC timestamps with fixed precision, stable key order, UTF-8 LF; SHA-256 per dataset; record row counts, cutoff and algorithm version. Use identical serialization pre/post; store only aggregate hashes/counts and non-sensitive catalog in Git, not raw customer/ledger data. Keep full backup in approved restricted storage. Expected: historical rule subset unchanged plus exactly one approved false row (or exact recorded rerun), ledger/invoice/balance fingerprints identical before resume; catalog differs only by A+B2 allowlist. Sequence counters may advance; not treated as schema drift. After resume legitimate new invoices, recovery events and customer changes may occur; compare immutable historical subset and reconcile approved business events instead of demanding whole-table hashes remain equal. Zero post-cutover transactions = NOT_OBSERVED, not PASS. Abort on unexplained differences.
