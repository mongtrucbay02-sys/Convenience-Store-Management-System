# D5-07 — Design decision record

Decision ID D5-V2-ADR-01. Status: PROPOSED / CONDITIONAL DESIGN ACCEPTANCE / HUMAN APPROVAL PENDING / NOT APPLIED. Reviewed design commit 178ad27123e6cfd3ebe2522b1b0e6bff5dce05c4. Refs #293 #257 #266 #305. Supersedes only the loyalty portion of prior D5 after formal approval; preserves #300 historical evidence and all unrelated decisions. Approval SHA: PENDING (do not self-approve). Reviewers: Yến/Thăng and relevant owners, actual signoff pending.

| Option | Recommendation | Gate |
|---|---|---|
| A | ACCEPT design; rule SELECT-only | effective privilege and indirect writer assertions |
| B1 | HOLD; keep sequence ACL | dependency audit and separate approval |
| B2 | CONDITIONAL ACCEPT; SELECT-only rule RLS | runtime guard/profile compatibility and isolated tests |
| B3 | HOLD; keep existing ledger RLS | WR-06 scope, cross-table invariants and rollback tests |

Recommended target A+B2 only. No B1/B3 changes in B04 executable target. If B2 cannot pass, stop or explicitly approve A-only variant; no implicit fallback. Expected 31 tables/3 views/20 sequences/3 functions/31 policies/17 triggers; exact allowlist diff required.

## Findings disposition
| Finding | Severity | Design disposition | Remaining gate |
|---|---|---|---|
| DR-01 | Medium | CSV direct/effective split; NOT_VERIFIED | B04 fresh effective ACL |
| DR-02 | Medium | PG17 MAINTAIN included | B04/B05 assertions |
| DR-03 | High | effective/indirect/grant option requirements | B04/B05 verification |
| DR-04 | Medium | B1 HOLD | dependency audit, separate approval |
| DR-05 | Medium | B2 conditional, guard profile requirement | code audit/update and tests |
| DR-06 | High | B3 HOLD; explicit limits | WR-06 design |
| DR-07 | High | B3 transaction test criteria | isolated tests if B3 pursued |
| DR-08 | Medium | canonical fingerprint specification | B04 implementation/validation |
| DR-09 | Medium | state machine/unknown commit handling | B04/B05 failure tests |
| DR-10 | High | B02 blocking dependency | backend SHA/CI/seed evidence |
| DR-11 | Medium | this ADR | human approval and approved SHA |

Documentation remediation is not closure of unverified technical findings. No migration, rollout, approval, or live writes. B03.8 requires real reviewers to accept exact final SHA and record decisions. B04 implementation on isolated environment only until release gates. AI-assisted drafting/review is not independent human review; record usage per repository policy.
