# Huy — D5 V2 (#306) verification and release-readiness handoff

**Scope:** QA follow-up to merged PR #306, Security Contract D5 V2. This report is **not** a design approval, database migration, live rollout, or proof that the effective privileges of `smartmart_backend` satisfy the proposed contract. Base source: `develop` at `6c6bd1c676c6c0117c40be6392212752c7444188`.

## 1. Static fingerprint and ACL checks — implemented

- `python3 scripts/ci/verify-d5-design-evidence.py` verifies the committed `baseline.json` against `SHA256SUMS`, checked catalog counts (31 tables/3 views/20 sequences/3 functions/31 policies/17 triggers), `writes=0`, role flag declarations, and 58 unique ACL matrix rows covering schema/objects. It compares the 54 table/view/sequence names with the baseline.
- `python3 -m unittest discover -s scripts/ci -p 'test-d5-design-evidence.py' -v` exercises the valid snapshot and rejects checksum tampering, missing/duplicate ACL objects, fabricated effective-role claims, catalog drift, nonzero write claims and privileged-role flag drift.
- The expected baseline digest recorded in PR #306 is `2a7e33f09968281c6d0957eb3999e160e3acf1886c1fc6065ab1e281925a654c`. Any replacement baseline requires reviewer-approved new provenance, **not** updating the manifest to silence a failed check.
- This script is an **offline, nonmutating evidence gate**. It does not authenticate to PostgreSQL and cannot assert actual effective permissions, row access or backup recovery. All 58 matrix effective ACL claims remain `NOT_VERIFIED`.

## 2. Fingerprint acceptance criteria (INV04, INV08, INV09)

Before rollout on a **verified disposable PostgreSQL 17 clone** with an approved source/schema/role SHA, take consistent read-only catalog+data snapshots before/after the approved operation. Store a versioned canonical manifest containing:

1. Object identity/definition, owner, direct and effective grants, grant options, default privileges, membership and inherited rights; schema/table/column/sequence/function rights.
2. `pg_policies` roles, command, permissive/restrictive, `USING` and `WITH CHECK`; RLS enable/force flags; trigger/constraint/index definitions.
3. Sequence definition, `OWNED BY`, last_value and is_called; test new identifiers after restore without requiring a gap-free sequence.
4. Historical point ledger, invoice loyalty snapshot and relevant customer balances, with deterministic id ordering, typed values, UTC timestamps and explicit NULL.
5. Counts and SHA-256 per collection, cutoff, SHA, capture time and algorithm revision. Do not upload raw customer/ledger data to GitHub.

**Pass requires** no unexpected changed objects, preserved immutable history, and only explicitly approved A (+ conditional B2) security deltas. B1/B3 remain HOLD. Fingerprint equality after resuming writers is not required for mutable live tables; compare invariant history and reconciled legitimate new events. Anything unaccounted for => HOLD.

## 3. Unknown-COMMIT / rollback acceptance (D5-06, DR-09)

| Injected state | Expected safe response | Evidence |
| --- | --- | --- |
| SQL assertion fails before COMMIT | ROLLED_BACK/HOLD; no partial writes; no writer resume | SQLSTATE, transaction log, before/after catalogs |
| Connection drops while COMMIT acknowledgment is unknown | UNKNOWN_COMMIT/HOLD; **do not retry blindly** | Change ID, transaction intent, independent read-only check |
| Reconnect finds all expected target deltas, exact one approved false rule, history unchanged | Reviewer may classify COMMITTED; runtime check still required | Full post-state fingerprint, approval |
| Reconnect finds original baseline with no target deltas | Reviewer may classify ROLLED_BACK; rerun only after approval | Baseline fingerprint, approval |
| Mixed or unexplained deltas | INCIDENT/HOLD; prevent writers resuming | Incident ID, discrepancy report, reviewed remediation |
| Runtime smoke fails after confirmed COMMIT | COMMITTED_HOLD; no automatic privilege or rule revert | Runtime checks, reviewer decision |

Do not delete/overwrite historical rule/ledger data, use `SET ROLE` as proof of fresh login, or restore broad grants without a separately approved rollback scope. Sequence gaps from rolled back `nextval` are not transaction corruption.

## 4. Backup/restore rehearsal (B06) — pending execution

Run **only** with a separately created and positively owned isolated PG17 cluster. Capture ownership/ACL/policies, sequence state and a protected dump. Verify dump SHA-256; restore into another **new** cluster; recreate approved roles/grants/policies as appropriate; compare catalogs, ledger and invoices, then create a fresh test document. Assert no duplicate IDs and atomic invoice/stock/cash/points behavior. Check rejected writes for unauthorized role and successful writes for allowed role.

Evidence package must contain: isolated environment proof, source SHA and schema version, role contract SHA, dump hash, pre/post catalog digests, sequence metadata, SQLSTATE-specific allowed/denied cases, named test TRX, audit log, teardown confirmation, provenance and owner/reviewer signoff. `pg_restore --no-owner --no-acl` alone does not prove restoration of privileges.

**Status: NOT RUN** — no safe, approved live-like clone/role credentials/rollout ownership was supplied in this handoff. This document deliberately does not claim an RPO/RTO measurement or recovery pass.

## 5. Exact runtime-role test gate (B05) — pending execution

Connect directly with PostgreSQL login `smartmart_backend` (not postgres, not a `SET ROLE` simulation), and assert:

- `current_user=session_user='smartmart_backend'`; `row_security=on`; `rolsuper=rolbypassrls=rolcreatedb=rolcreaterole=false`.
- SELECT on allowed legacy data; deny INSERT/UPDATE to `quy_tac_tich_diem` under Core A; independently test DELETE, TRUNCATE, REFERENCES, grant option/column paths and role reachability as appropriate.
- B2 only if approved: check exact policy definitions and intended permitted operations; never use B2 acceptance to claim B1 or B3 is deployed.
- Assert SQLSTATE for denied writes, detect sequence/function owner and indirect write paths, verify rollback and no persistent mutations.
- Verify INV01–INV10 via targeted business regression (old invoice cancellations/returns versus new zero-point invoices), including retries/concurrency and ledger preservation. Retain current KH-05/BC-10/KM behavior.

**Status: NOT VERIFIED** — the committed baseline snapshot was observed with a privileged catalog reader, and the static evidence checker does not perform these runtime assertions.

## 6. Human review and release decision

- Yến: validate proposed rights/policies and the approved A/B2 scope.
- Trung: design/merge decision, rollout authorization and independent security evidence.
- Hoài: POS/DT legacy reversal and new-invoice freeze behavior.
- Huy: rerun isolated PostgreSQL checks, correlate fingerprints, restore and rollback artifacts, provide negative test evidence.
- Thăng: SRS/scope review and approve release criteria.

Design PR #306 was merged, but **merge != runtime acceptance**. No Supabase write, migration, release, live password use or staging deployment is authorized by this QA-only update. **Release Gate: HOLD** until B04/B05/B06 and owner approvals are verified.
