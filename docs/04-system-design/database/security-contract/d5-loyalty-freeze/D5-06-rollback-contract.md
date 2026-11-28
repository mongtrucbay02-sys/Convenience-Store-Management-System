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
