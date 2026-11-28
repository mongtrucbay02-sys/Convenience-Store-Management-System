# D5-02 — Normative contract proposal

Status PROPOSED, not release approval. D5 scope: KH-06 DISABLED/FREEZE; KH-07 CUT; KH-08 LOCKED; KH-01–05/BC-10/KM KEEP; preserve 31 tables and all historical invoices, rules and ledger. Existing cancellation/return recovery remains legal. DT-03/06 CUT; no new exception workflow. Do not reopen other D1–D4/D6–D7 or WR-06 decisions.

## Profiles and boundary
Application roles AD/TN/NK are not database deployment identities. Only server uses smartmart_backend. No client credentials, new public API exposure, SECURITY DEFINER, broad grants, runtime migrations/seed repair. Deployment owner must be explicitly approved by project/database/identity, and distinct from runtime. postgres ownership is observation, not automatic approval. No changes to owner, membership, schema/global privileges or other module ACL.

## Required core delta A
- Rule table effective SELECT only; remove INSERT/UPDATE, confirm DELETE/TRUNCATE/REFERENCES/TRIGGER and grant options absent, column writes absent. Keep current read policy or replace with SELECT-only if approved; both are separate explicit variants.
- Keep ledger SI, customer SIU, cash SIU, role S, all other object privileges unchanged. Existing history trigger intact.
- Append false rule at approved cutover; retain original row and snapshot values. No future rule; rerun only with recorded deployment identity and expected rule fingerprint.
- Backend B02 prerequisite: missing/future-only rule => 0 points/rate NULL/no TICH_DIEM; enabled historical fixture remains testable; freeze release seed cannot default TRUE. Audit EF default TRUE and bootstrap/repair/restore paths, not just reference SQL. Validate live deployment SHA.

## Optional defense-in-depth delta B (requires explicit review)
B1 remove rule sequence USAGE (retain SELECT, no UPDATE) after dependency audit; B2 replace rule permissive ALL with SELECT only; B3 restrictive ledger INSERT policy allowing only negative recovery types. Evaluate individually; not implicitly approved by core A. B3 must follow writer drain and false rule cutover atomically or while maintenance remains enforced. Does not enforce invoice/ledger/balance cross-table invariants; those remain WR-06 or separately approved design.

## Threat model
Prevent accidental/configuration-driven reactivation and runtime direct rule writes; preserve legitimate recovery. Runtime is trusted server; ACL/RLS cannot guarantee invariants against owner/superuser/BYPASSRLS or arbitrary customer UPDATE. No claim of full database-level ledger integrity. Review indirect write paths (views/functions/other schemas), API exposure and effective privileges before release.

## Acceptance
B02 evidence, exact approved code SHA/CI, backup+restore, no active or new writers, pre/post assertions, isolated exact-role tests, independently approved deployment profile and window, runtime read-only VerifyFull probe, post-cutover aggregate audit and release signoff. Failure = STOP/HOLD. All write probes isolated only.
