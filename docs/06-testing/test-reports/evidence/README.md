# Evidence index — immutable execution snapshots

Mỗi ledger thuộc đúng source/run/attempt ghi trong tệp; thêm snapshot mới, không ghi đè ledger cũ. Số test lặp trong isolation hoặc reusable jobs không được cộng thành coverage unique. **Mỗi snapshot chỉ xác nhận đúng source/run ở hàng tương ứng. Candidate mới chỉ được xem là chạy khi có workflow_dispatch cùng-run consumer evidence.**

| Snapshot | Phạm vi đã kiểm | Hồ sơ |
|---|---|---|
| `b3159dd8` sau merge PR304 | 904/904 regression + Chromium 1/1; lịch sử và nguồn số liệu DOCX/PPTX | [Rolling report, mục 1.1](../2026-11-27-qa-regression.md#11-verified-post-merge-baseline--develop-b3159dd8) |
| `139b28dd` PR308 lần đầu | 915/915 + 4/4 browser; chưa có NFR schema v2/receipt timing bổ sung | [Ledger giữ nguyên](pr308-139b28dd.json) |
| `cb1ed502` PR308 sau review đầu | 10 ZIP/75 payload, 915/915, browser 4/4, isolation 22/22; candidate **NOT RUN** | [Review ledger và giới hạn](pr308-cb1ed502-review-ledger.md) |
| `81b692a7` PR308 manual candidate | RV308-10 6/6 same-run jobs, 4 ZIP/319 payload, 21/21 evidence bindings; Yến xác nhận technical PASS; Release HOLD | [Candidate ledger và independent review](pr308-81b692a7-candidate-ledger.md) |
| `c4efad30` PR308 trước remediation RV308 | 915/915 + 4/4 browser, NFR v2 740 + 75, các artifact dưới | [Ledger](pr308-c4efad30.json), [xác minh nội dung](pr308-c4efad30-verification.json) |

## c4efad30 — 11 ZIP / 348 payload

Source `c4efad3047cd1a1d8d0133a6def2a3be6bc41e19`; base `b3159dd817cd17b0a67c9f93a713def62429344a`; PR308, attempt 1. Đã kiểm lại byte ZIP, SHA-256 API đã ghi, manifest phủ đủ payload, provenance và nội dung TRX/JSON. SHA-256 ledger: `63f422cce4a89684061d2c88ea117942d5c8abb53871441e4e600e198a5ac0c3`. 10 checkout bằng source; guard giữ merge checkout `dd5b35f1448befde99ed4de53aa6c3ebad10541f`.

| Evidence | Run / artifact | ZIP bytes / payload | ZIP SHA-256 |
|---|---|---:|---|
| Regression 915/915 | [run 46232366499](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366499) / [artifact 15298447100](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366499/artifacts/15298447100) | 237,598 / 2 | `ebab49d2ca8ea12554d473230674ea21d04b63fc75a73e009e451d7a6bfa1fd3` |
| Browser 4/4 | [run 46232366493](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366493) / [artifact 15298646489](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366493/artifacts/15298646489) | 23,023,024 / 26 | `768af944139cfe1d46c3304e34ee6a787f3fb7b617e5d0326413a1fe1547ec31` |
| NFR schema v2 1/1 | [run 46232366522](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366522) / [artifact 15298463078](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366522/artifacts/15298463078) | 26,811 / 3 | `8fdf1c22df81ad3a23a6b097ac9f2c25409a7a0fb26bc0569d1a6bc6b33c7b32` |
| ACL A-only 2/2 | [run 46232366478](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478) / [artifact 15297894598](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478/artifacts/15297894598) | 2,558 / 3 | `7bd5a8a89f796c649d33945b7c6c365afbfbed45c14ee513e25799f6fc6da0bc` |
| RLS B-only 5/5 | [run 46232366478](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478) / [artifact 15298751944](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478/artifacts/15298751944) | 3,044 / 3 | `e37d7791ddd680ae9bbab3f10ed61fc92ae3a65ddb9f1a507042f84edbdff0f2` |
| Order/fault 15/15 | [run 46232366478](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478) / [artifact 15297884854](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366478/artifacts/15297884854) | 5,370 / 3 | `cef346aa69aa3e1072e63bdae436bc2e7ab6fe77c5ecfbe386a0818fbffe5d56` |
| Synthetic baseline backup | [run 46232366469](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366469) / [artifact 15298875674](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366469/artifacts/15298875674) | 1,476 / 5 | `5ca32a580a68f49e53d6afc495d23229fbe163c272e7ed756d22cbc6bcb97b88` |
| Full schema/reference backup | [run 46232366469](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366469) / [artifact 15298566568](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366469/artifacts/15298566568) | 2,479 / 9 | `619af7b70291b08c8e8ce863c7aefb5c9b8f048a5f2af2d918f7586ebf1f1609` |
| Demo synthetic seed/restore | [run 46232366527](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366527) / [artifact 15298117612](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366527/artifacts/15298117612) | 59,589 / 15 | `fd429ceef7f36a77d3be870c62069061b1e365420ad661c171fcb1381a0ea8e9` |
| Candidate package; HOLD | [run 46232366527](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366527) / [artifact 15298935802](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366527/artifacts/15298935802) | 40,206,987 / 275 | `24440e9912c59563c1d364298dd95eae0369b4ab475b07f2055ae19c44473dc8` |
| Secret current/history 0/0 | [run 46232366467](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366467) / [artifact 15297939358](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366467/artifacts/15297939358) | 1,646 / 4 | `5151a7471566797f1821cecaee0b22e3f0d4b04570fc16706009341184e74420` |

Regression TRX SHA-256: `7ebe1d3ad79b7e8f4173adb042c7093df47f02067477a99abf9803a84a6f06eb`. Demo dump SHA-256: `faff62c923e52589982bb9fc4d86310cd1767019cf8f9861c0eafe4d4e0f5051`. ZIP artifacts có retention hữu hạn; chỉ mục/checksum không thay bytes của artifact nếu chúng đã hết hạn.

## Giới hạn và bước tiếp theo

- [Review RV308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6101995553) yêu cầu thay policy/safety/documentation. Các PASS tại c4 giữ nguyên giá trị trong phạm vi cũ; không chứng minh remediation chạy thành công.
- Candidate c4 có bốn needs success và HOLD/deployed=false; enforcement provenance từng job còn là RV308-01. Secret report c4 hợp lệ nhưng nhánh missing/malformed report là RV308-02. Demo c4 synthetic restore PASS không chứng minh marker ownership mới RV308-03 hoặc full ACL/sequence recovery RV308-04.
- Khi HEAD/base đổi: ghi snapshot mới sau CI, đối chiếu source/checkout/run/attempt/checksum, review lại đúng HEAD. Candidate mới chạy bằng workflow_dispatch; chưa có run manual mới thì ghi NOT RUN, không dùng package c4 thay thế.
- [Owner/kế hoạch/retest RV308-04/05/06/08](../../pr308-remediation-handoff-20261129.md); Release HOLD, human approval và CI mới là các gate riêng.

## Sau RV308-09–15

Validator và test negative mới được sửa trên nhánh PR308 sau `cb1ed502`; **không áp kết quả CI của cb1 cho các SHA mới**. Theo dõi các run chính xác tại [PR #308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308/checks) và #264; candidate `workflow_dispatch` cùng run vẫn là một gate riêng, không đồng nghĩa CD hoặc phê duyệt phát hành. Giữ bản cũ bất biến.

## Cập nhật sau technical review RV308-10 (30/11/2026)

- Snapshot [run 46272224257](pr308-81b692a7-candidate-ledger.md) gắn **duy nhất** với source `81b692a7fc8d1221c6b28219f812aedce8b3af59`, run attempt 1. [Yến xác nhận 4 ZIP / 319 payload và Technical Merge Gate PASS trong phạm vi QA candidate](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6103897480); release vẫn HOLD.
- Dòng `candidate NOT RUN` trong các snapshot lịch sử `cb1ed502`, `c4efad30`, `fdc74720` là trạng thái **tại thời điểm những SHA đó**, không phủ nhận candidate `81b692a7` đã chạy.
- Kết quả candidate đã review không chuyển sang HEAD mới của các commit tài liệu; RV308-15 vẫn chờ xác nhận cá nhân, SRS/Word/PPTX, template và PowerPoint thực tế. Không tự ghi approval.
