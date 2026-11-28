# D5 Loyalty Freeze V2 — design dossier

Status: REMEDIATED DESIGN PROPOSAL / NOT APPLIED / HUMAN APPROVAL REQUIRED. Refs #293, #257, #266, #305. Owner: Yến. Design only; no migration or live changes. Base develop f102268690e5ae22a571c71e9c4a887ab2258ca9; reviewed PR #305 8284f5450a38454cb6202f9b2a5d2f6c0ead447c (not assumed merged).
 
## Reading order
- [D5-01 baseline](D5-01-baseline.md)
- [D5-02 security contract](D5-02-security-contract-v2.md)
- [D5-03 ACL matrix](D5-03-acl-matrix.csv)
- [D5-04 RLS design](D5-04-rls-design.md)
- [D5-05 invariants and acceptance](D5-05-invariants.md)
- [D5-06 rollback contract](D5-06-rollback-contract.md)
- [D5-07 decision record and findings](D5-07-design-decision-record.md)

## Decision gates
D5-B01 evidence recorded. B02 backend fail-closed and seed remediation pending independent evidence. B03.7 review completed on 178ad271; B03.7.1 documentation remediation prepared; independent human approval pending. Recommended target A+B2 conditional, B1/B3 HOLD. B04 executable rollout/assertions pending. B05 isolated exact-role tests, B06 backup/restore and approval, B07 live rollout, B08 acceptance pending. No closure of #293/#266. KH-06 live remains enabled in recorded baseline.

## Review request
Yến: ACL/RLS and deploy identity; Trung/Hoài: POS/DT, seed/repair; Huy: isolated tests, backup/restore; Thăng: SRS and release scope; Trang: UI. These are coordination proposals, not changes to issue assignees.
 
References: [PostgreSQL 17 RLS](https://www.postgresql.org/docs/17/ddl-rowsecurity.html), [CREATE POLICY](https://www.postgresql.org/docs/17/sql-createpolicy.html), [privileges](https://www.postgresql.org/docs/17/ddl-priv.html), [explicit locking](https://www.postgresql.org/docs/17/explicit-locking.html), [Supabase RLS](https://supabase.com/docs/guides/database/postgres/row-level-security). AI-assisted design draft; record usage before merge according to repository policy.

## Interpretation
The CSV records direct grants only; effective ACL remains NOT_VERIFIED for this saved baseline. B04 must implement assertions; B05 must prove behavior. No scope approval or live execution is inferred from this revision.
