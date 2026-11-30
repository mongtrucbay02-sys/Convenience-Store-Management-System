# PR #308 — Candidate Gate same-run ledger (RV308-10)

> Immutable execution snapshot: source SHA `81b692a7fc8d1221c6b28219f812aedce8b3af59`, not a claim about later documentation commits or an integrated release SHA.

## Identity and independent review

- PR: [#308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308); branch: `qa/huy-weekly-completion-20261129`.
- Base at this review: `b3159dd817cd17b0a67c9f93a713def62429344a` (`develop`).
- [Workflow run 46272224257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257), event `workflow_dispatch`, attempt **1**, conclusion **success**, checkout/source exact SHA above.
- [Yến's independent technical review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6103897480) concludes **RV308-10 PASS / Technical Merge Gate PASS at this SHA** after downloading four ZIP files and validating 319 payload checksums. This ledger transcribes reviewer-confirmed findings; its author has **not** independently redownloaded the bytes or rerun tests.
- Earlier [Huy candidate handoff](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#issuecomment-7257308118) recorded GitHub API metadata before Yến's independent ZIP check. Do not confuse API digest verification and independently hashing ZIP bytes.

## All jobs in the same workflow run

| Job ID | Job | Conclusion |
|---|---|---|
| 141375475528 | Verify fail-closed candidate policy | SUCCESS |
| 141375475781 | demo / Synthetic demo seed, reports and restore (PG17) | SUCCESS |
| 141375475797 | browser / Browser POS cashier to receipt (isolated PG17) | SUCCESS |
| 141375475892 | regression / Build and test | SUCCESS |
| 141375476128 | regression / Candidate evidence policy | SUCCESS |
| 141376522762 | Package candidate after all QA gates | SUCCESS |

The package job depended on policy, regression, browser and demo **within run 46272224257**. The separate seven producer workflows at earlier SHA `fdc74720` are not substituted for this consumer evidence.

## Artifacts and checksums

| Artifact | Artifact ID | Payload count | GitHub ZIP SHA-256 |
|---|---:|---:|---|
| QA candidate | [15315055604](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257/artifacts/15315055604) | 275 | `94f1d84125ed0b25458644ccac4fbc0306553f2a5137bd1fccc0e3d9c98660d8` |
| Regression | [15315030513](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257/artifacts/15315030513) | 2 | `72035b2d04597a18bfb554fd92cac302202218655a3ae5bf0d47c70eb3f210d2` |
| POS browser | [15313934341](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257/artifacts/15313934341) | 26 | `757843a6d762293415ca5e1773e1ec3e0e912c83432262f5a62a2adc0cb2e7e2` |
| Demo restore | [15314652042](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257/artifacts/15314652042) | 16 | `1c07c13b30692d30d98ae4044e7cb4b2cee0039c1fcfdab34a4d0f40c40e0015` |

**Reviewer-confirmed:** 4/4 ZIP bytes matched API digest; 319/319 payload checksum entries passed, exact inventory; 4/4 provenance matched source/checkout/run/attempt; 21/21 producer-evidence binding checks passed (seven for each of regression, browser, demo).

- Regression TRX: **915/915 Passed**, 915 distinct names, no fail/skip. SHA-256: `b88c0c8d9d1a274f6f488197177521b06e6144afc9ed405ef13019551e140079`.
- Browser TRX: **4/4 Passed**, four distinct targets, no fail/skip. SHA-256: `88dc34915fc44b5048deb8940d7c34f4f7e4ae11d8414f7e35cd28f9e66dddc4`.
- Demo: source/restored JSON byte-identical; source dump SHA-256 `3b461a8cc333efd962894530ec0921c52340fbcd6e61274184053b09a77c83a6` matched dump manifest; restore/repeat, 31-table fingerprints, 17 enabled triggers and cleanup confirmed; remaining demo DBs = 0 and container removed.
- Package ZIP: **40,209,512 bytes**, 273 app payloads plus `gates.json` and `provenance.json` (manifest external to 275 counted payloads). `gates.json`: `release_gate=HOLD`, `deployed=false`. PostgreSQL-only runtime check passed in workflow. The app package itself was **not started** for a deployed smoke test.

## Gate scope, limitations and follow-up

**RV308-10: PASS at this source SHA.** This is a QA candidate, **not** live deployment, full UAT, exact TO-BE ACL/RLS acceptance, restore with sequence/ownership/production policies, NFR staging acceptance, HTTPS, K80 printing, or final integrated SHA acceptance. Restore used `--no-owner --no-acl`; no production privilege recovery is inferred. Historical suites across runs are not summed as unique coverage.

**RV308-15 remains PENDING human handoff:** Huy personally confirms AI log and contribution; Thăng reviews Word/PPTX/SRS and shared report; Trang verifies team template and native PowerPoint; Yến approves claim boundaries. Pending upstream `#305/#306/#307/#309` integration, Huy retests CUT/LOCKED/Loyalty Freeze/WR-06–10 and full regression at approved integrated SHA.

A later documentation commit on PR #308 **changes HEAD** without changing this ledger's frozen source/test evidence. If reviewers require candidate on the new HEAD, dispatch and record a **new** run; never relabel run 46272224257 with a later source SHA. Technical Merge Gate for the independently reviewed SHA was PASS; merge of a later HEAD requires normal team review. **Release Gate: HOLD. No merge or deploy authorized.**
