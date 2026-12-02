# PR #308 — immutable evidence handoff and reviewer follow-up

This ledger records **already verified historical CI evidence** for source `cb1ed502f48042aacb64915bfeb08c283b21532f`, base `b3159dd817cd17b0a67c9f93a713def62429344a` (PR308, attempt 1). It is not evidence for later commits. See [issue #264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264) for the original ZIP/TRX/provenance audit.

| Evidence | Run | Artifact | ZIP SHA-256 |
|---|---:|---:|---|
| Regression 915/915 | 46257583372 | 15309050803 | e9ee45c929b0eb31e28e3627d9f158a0263609c3d7370e170b3aa17e64fedd4d |
| Browser POS 4/4 | 46257583360 | 15308711974 | 3fb77c4947424adf60ac0c278ee6f6756748602d2fc38656b0cb69d5def84fe3 |
| Demo seed/restore | 46257583431 | 15308244792 | 5ba97100cfe5cb3a7e6fc8bb426adc594eef1035c226f636dc0bdad888a1a176 |
| Secret current/history | 46257583373 | 15309305058 | dc434fdc7be9cc57805d4342b14a3d2d721eb37f58eb2c5f3a414d341c8450dc |
| NFR HTTP isolated | 46257583423 | 15308472712 | 20e21dc0f53cad2b6620069d84fb03bdc33f92f7bb972b8da2b589a466783492 |
| ACL A-only 2/2 | 46257583374 | 15308656131 | c1582ccedaf6aa4af734bb78c1baf41b25745b2120f0b675ccdba0e385854fd7 |
| RLS B-only 5/5 | 46257583374 | 15308662070 | 687a024b7ec4bb7a554c051d9a17bfaac549f21808e07eb79a2a2f207d747bdd |
| Order/fault 15/15 | 46257583374 | 15309115905 | 26dcba1242087b018b8fa2e8f92e7cd435632670d15df94b6c6ac6a113f3aa66 |
| Synthetic backup | 46257583359 | 15308736552 | b575664aaefcac12c7d1e4294c71afe54f3f593662cbfa58f7576ac96c742bc7 |
| Baseline/reference backup | 46257583359 | 15308204986 | e85a0ff367d478ea6cb26f7f7ffd211f05a249f863d3b94152af2453eed8feb0 |

**Prior review verification:** 10 ZIP, 75 manifest-covered payloads, regression 915/915, POS browsers 4/4, isolation 22/22; NFR 740 samples + 75 warm-ups. Regression TRX SHA-256: `94de3ab446f039002ccb7fddb103d7e02ff904eec15bec3f96362214f2dc0c65`. Demo dump SHA-256: `3d0f6928c42b5175dae413c06701cae21686d368dccbb3eae572f653f7a91237`. Candidate workflow **NOT RUN** at cb1ed502, so no same-run consumer/package verification existed for that source. Earlier c4efad30 candidate package is historical, `HOLD` and `deployed:false`.

## RV308-11 — SRS source versus review HEAD

The active method mappings reference PR301 `ecc72e43b37bd02a49f1105783c2d6a07a65c26b` and `SRS_ban-cuoi_du-thao_29-11-2026.docx`. PR301 had moved to `50fa5ac4eae87381d58fa7ebf619a8f0f8429676` at reviewer audit; **its final content/review is not yet integrated into develop**. Reconcile R11–R15 against the accepted PR301 content, record any changes and regenerate named TRX crosswalk on the final candidate SHA. R16 Word/PDF: **DEFERRED** until accepted SRS and integrated report. HTTPS (#242), TO-BE ACL/recovery (#293) and staging/browser NFR remain **NOT VERIFIED** for release.

### Verified PR301 Markdown delta (RV308-11; no source overwrite)

Compared `docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md` at `ecc72e43` versus `50fa5ac4` (PR301, still unmerged when checked):

- The **same 27 Must IDs and issue numbers** remain; the displayed `Đạt` per-row labels were softened to **overall CI PASS, individual method TRX not yet independently verified by the SRS author**. QA's exact selected test names are in a separate evidence JSON and must be checked on the final SHA.
- New **section 1a, SRS-R12** provides named source methods, actors, central criteria, and `SOURCE-MAPPED` status; this is **not** direct verification of every SRS exception, role, or individual TRX outcome.
- **SRS-R14** incorporates HTTP proxy performance evidence and limitations instead of the former `CHƯA KIỂM CHỨNG` blanket statement. HN-01 to HN-05 remain **not SRS accepted** without appropriate browser/render/staging evidence.
- **NFR-BM-09** is explicitly **NOT VERIFIED** while HTTPS deployment issue #242 is open. Backend-to-Supabase TLS does not prove browser-to-app HTTPS.
- **R16** final Word/PDF remains deferred until approved final SRS and integrated SHA; binary hash from the earlier draft remains historical. No automatic regeneration is claimed.

This comparison is **documentation-only**; it does not update the final 27-Must machine mapping's source SHA without an independent full method/TRX check and SRS review.

## RV308-12 — backup cleanup distinction

Older isolated backup workflows used best-effort `docker rm -f ... || true`, without a subsequent container inspect assertion. Thus **backup cleanup independently verified: NOT VERIFIED** for those historical runs. The separate runner-owned demo cleanup report does not prove backup-workflow cleanup. A subsequent backup rehearsal must inspect the exact owned container ID after removal, fail on a surviving owned container, and never delete an unowned container. Never connect to or mutate shared Supabase.

## RV308-13 — frontend CI overlap integration with PR309

PR309 is a separate UI workflow being developed by Trang; at audit it was still **OPEN**, HEAD `567e6c85ddd9eba92d9532ffc4b367ff30236343`. Do not disable any existing regression filter or POS browser coverage. When integrating, preserve: regression filter `Category!=BrowserE2E&Category!=NFRBench`, four POS browser targets and three frontend browser cases. Coordinate workflow/event/concurrency naming with Trang, avoid duplicate jobs without dropping required checks, then run each suite on the **same integrated SHA**. PR309 need not merge before PR308. No team-member approval is inferred.

## RV308-15 — human acknowledgments pending

Thăng: review SRS, 8-page DOCX and 10-slide PPTX and agree integration into group documents. Yến: independently confirm QA/database/security claims. Trang: check template/master and native PowerPoint. Huy: personally confirm AI log and own contribution; no delegated attestation. The Office binaries retain the `b3159dd8` historical 904/904 + Chromium 1/1 snapshot until deliberately reissued at the approved integrated SHA.

**Current remediation after this ledger:** candidate validator is being hardened separately. Its new runs/checksums must be recorded under **new** SHA; do not overwrite `b3159dd8`, `139b28dd`, `c4efad30` or `cb1ed502` ledgers. Merge gate requires new review; **release gate HOLD**.
