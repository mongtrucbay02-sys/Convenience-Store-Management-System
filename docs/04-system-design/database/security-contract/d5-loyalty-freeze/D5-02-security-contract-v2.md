# D5-02 — Normative contract proposal

Status PROPOSED, not release approval. D5 scope: KH-06 DISABLED/FREEZE; KH-07 CUT; KH-08 LOCKED; KH-01–05/BC-10/KM KEEP; preserve 31 tables and all historical invoices, rules and ledger. Existing cancellation/return recovery remains legal. DT-03/06 CUT; no new exception workflow. Do not reopen other D1–D4/D6–D7 or WR-06 decisions.

## Profiles and boundary
Application roles AD/TN/NK are not database deployment identities. Only server uses smartmart_backend. No client credentials, new public API exposure, SECURITY DEFINER, broad grants, runtime migrations/seed repair. Deployment owner must be explicitly approved by project/database/identity, and distinct from runtime. postgres ownership is observation, not automatic approval. No changes to owner, membership, schema/global privileges or other module ACL.

## Required core delta A
- Rule table effective SELECT only; remove INSERT/UPDATE, confirm DELETE/TRUNCATE/REFERENCES/TRIGGER/MAINTAIN and grant options absent, column writes absent. Recommended target A+B2 conditional: replace the rule policy with SELECT-only only after guard compatibility and human approval. If not approved, stop or explicitly approve A-only as a different release contract.
- Keep ledger SI, customer SIU, cash SIU, role S, all other object privileges unchanged. Existing history trigger intact.
- Append false rule at approved cutover; retain original row and snapshot values. No future rule; rerun only with recorded deployment identity and expected rule fingerprint.
- Backend B02 prerequisite: missing/future-only rule => 0 points/rate NULL/no TICH_DIEM; enabled historical fixture remains testable; freeze release seed cannot default TRUE. Audit EF default TRUE and bootstrap/repair/restore paths, not just reference SQL. Validate live deployment SHA.

## Optional defense-in-depth delta B (requires explicit review)
B1 HOLD: preserve sequence ACL pending dependency audit. B2 CONDITIONAL ACCEPT: replace rule permissive ALL with SELECT only after guard compatibility. B3 HOLD: preserve ledger policy pending WR-06 invariant design and exact-role rollback tests. None is implicitly approved by core A. B3 must follow writer drain and false rule cutover atomically or while maintenance remains enforced. Does not enforce invoice/ledger/balance cross-table invariants; those remain WR-06 or separately approved design.

## Threat model
Prevent accidental/configuration-driven reactivation and runtime direct rule writes; preserve legitimate recovery. Runtime is trusted server; ACL/RLS cannot guarantee invariants against owner/superuser/BYPASSRLS or arbitrary customer UPDATE. No claim of full database-level ledger integrity. Review indirect write paths (views/functions/other schemas), API exposure and effective privileges before release.

## Acceptance
B02 evidence, exact approved code SHA/CI, backup+restore, no active or new writers, pre/post assertions, isolated exact-role tests, independently approved deployment profile and window, runtime read-only VerifyFull probe, post-cutover aggregate audit and release signoff. Failure = STOP/HOLD. All write probes isolated only.

## DR-03 / DR-10 release assertions
Require effective SELECT with no grant option, all other table privileges false (including MAINTAIN), no column INSERT/UPDATE/REFERENCES, no column SELECT grant option, no indirect writer or role escalation. Verify current and session identity, transitive membership and predefined role grants; stop on drift. Require B02 merged/approved SHA, CI and seed/bootstrap/repair/restore audit (including EF default TRUE). Define cutover as approved false rule effective timestamp in UTC, with no writers spanning the boundary. Record commit observation, deployed app SHA/digest for every instance and resume timestamp separately. A+B2 is not a database-level prohibition of arbitrary ledger or balance writes; application enforces new-event freeze. Never label full database invariant PASS with B3/WR-06 held.
