# D5-05 — Invariants and acceptance matrix

| ID | Invariant | Enforcement | Required evidence |
|---|---|---|---|
| INV01 | New invoice after cutover: diem_cong=0, rate NULL | effective false + fail-closed checkout | POS false/missing/future-only tests |
| INV02 | No new TICH_DIEM | checkout; optional B3 RLS | isolated denial + aggregate audit |
| INV03 | No new DIEU_CHINH | controller/service/helper; optional B3 | HTTP 403 and direct helper test |
| INV04 | Historical ledger unchanged | SI ACL + existing trigger | before/after fingerprint; UPDATE/DELETE denied |
| INV05 | Historical invoice recovery uses original snapshot | POS/DT transaction | old cancel/return and retry regression |
| INV06 | No fake recovery for zero-point invoice | POS/DT | new cancel/return regression |
| INV07 | Nonnegative balance and no repeated recovery | business logic/constraints | transaction + concurrency tests |
| INV08 | Runtime cannot reactivate rules | ACL A; optional B1/B2 | effective ACL and isolated negative writes |
| INV09 | No lost history or unrelated schema/ACL delta | deployment assertions | catalog diff and backup/restore |
| INV10 | KH-05/BC-10/KM retained | read/business paths | regression and role checks |

## Required negative cases
Missing rule, future-only, future enabled rule, unexpected false rule, wrong role/project, ACL drift, failed postcondition, concurrent checkout, restore/seed empty and rerun, rejected ledger rolls back balance. Runtime exact-role SELECT and valid recovery on clone; denied INSERT/UPDATE/DELETE rule; denied sequence nextval only if B1; denied ledger types only if B3. Assert SQLSTATE and intended failure cause, not just any exception. Runtime credentials must not be replaced by owner or SET ROLE for exact-login evidence. 
   
## Evidence requirements
SHA, base/merge SHA, artifact ID, TRX totals/no skipped, checksum verified, test profile, captured UTC, approved cutoff/rule ID, before/after catalog. 895/895 on #305 reviewed SHA is historical CI only; not proof of B02 or D5 changes. Live smoke read-only, client VerifyFull plus exact current/session identity, role attributes and effective rule, aggregate violations since cutover; zero invoices means no observed violations, not business acceptance. No test writes to shared Supabase.
