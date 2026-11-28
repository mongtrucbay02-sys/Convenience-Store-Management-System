# D5-06 — Rollback contract

PROPOSED. Separate policy/data rollback from permission rollback. Never silently re-enable points, modify old invoice/ledger, reset balances, delete appended rule, restore broad grants or run EF Down on live.

## Before COMMIT
Single approved transaction for rule append and chosen ACL/RLS deltas; any identity, drift, lock, dependency or assertion failure => abort and rollback; keep maintenance. Sequence nextval may leave gaps even after rollback; do not setval. Confirm unchanged historical rows and effective ACL via fresh read-only query.

## After COMMIT
Keep maintenance if runtime smoke fails. Capture incident evidence; diagnose app version, effective rule and catalog. Prefer forward fix or compatible app rollback that still keeps freeze. Reopening writers requires approval and successful runtime checks.
 
Permission rollback, if independently approved: restore only recorded changed grants/policies from immediately preceding preflight (A INSERT/UPDATE; B1 USAGE if removed; B2 exact previous policy; B3 drop only new restrictive policy). Verify grantor/options and no additional deltas. Do not blindly run against drifted baseline; transactional assertions and isolated regression required. Restoring write privilege is security-sensitive and may weaken freeze; remain in maintenance pending explicit approval.
 
Rule rollback is separate: only with new business authorization, drain again and append effective rule from approved snapshot; no deleting false rule, no backdating, no retroactive awards. If B3 applied, coordinate policy changes before enabling awards; test exact-role behavior. Backup restore is disaster recovery, not routine undo; assess RPO/RTO and subsequent transactions. Require independently verified backup/restore before rollout.

## Sign-off
Record incident/change ID, operator, reviewer, pre/post fingerprints, UTC, reason, approved profile and result. No live write probes. B04 must turn this contract into tested executable runbook; this document grants no authority to execute.

## DR-09 state machine and unknown COMMIT outcome
PREPARED -> MAINTENANCE -> PREFLIGHT_PASSED -> TRANSACTION_STARTED -> COMMITTED -> RUNTIME_VERIFIED -> RESUMED. Record change ID, operator, UTC, approved SHA and evidence at each transition. Pre-commit known failure => ROLLED_BACK/HOLD; after COMMIT verification failure => COMMITTED_HOLD. Lost connection or ambiguous COMMIT => UNKNOWN_COMMIT/HOLD: do not rerun automatically; reconnect read-only, compare expected false rule fingerprint/id, historical subset and exact ACL/policy delta against recorded preflight and deployment intent. If full target matches, reconcile COMMITTED after reviewer approval; if baseline matches, confirm rollback and obtain retry authorization; mixed/unexpected state => incident, no writers. Ensure no old/new writer is admitted throughout. Resume only after exact runtime read-only and approved app SHA checks. B1/B3 HOLD: do not include their rollback SQL in executable A+B2 variant. Verify rollback restores only actual recorded changes; if restoring A grants or B2 policy, preserve rule false and maintenance until explicitly approved.
