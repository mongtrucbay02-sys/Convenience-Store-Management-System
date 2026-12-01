# PR #305 — Bàn giao F305-R07–R09 theo CI HEAD 42bb543

Ngày kiểm chứng: 02/12/2026. Refs #266, #257, #293, #264, #305, #306, #310.
Trạng thái: **METADATA/EVIDENCE HANDOFF VERIFIED; HUMAN REVIEW PENDING; RELEASE HOLD**.
Đây không phải formal approval, nghiệm thu rollout hoặc quyền thay đổi CSDL dùng chung.

## 1. Source / base / checkout

| Mốc | SHA |
|---|---|
| HEAD #305 đã publish và được CI kiểm thử | `42bb543d34e539607a1fab7c4cbf59c7f0150194` |
| Base develop sau #310 và #306 | `86b11802ee8bebe2a3790df1f944b00311c808a5` |
| Checkout của các workflow đã kiểm | `42bb543d34e539607a1fab7c4cbf59c7f0150194` |

CI checkout trực tiếp source HEAD; không gán kết quả cho merge SHA giả định hoặc source 05a3805/807f56a cũ.
Local worktree fast-forward từ 807f56a lên đúng 42bb543, không tự giải lại conflict hoặc đổi nghiệp vụ.
So sánh với 807f56a: module Customers, checkout, reference seed và test B02 không đổi; nhật ký AI-TRUNG-PR305-001–004 giữ nguyên nội dung. Diff riêng #305 so với base không thêm entity, mapping hoặc migration; các thay đổi DB-05 đã thuộc develop qua #310.

Đợt bổ sung này chỉ sửa Markdown/JSON metadata/evidence/nhật ký. Không chạy lại test để giả tạo bằng chứng HEAD mới; nếu người dùng push commit hồ sơ tiếp theo, required CI và re-review phải xác minh đúng HEAD đó.

## 2. CI và phạm vi kết quả

| Workflow / job | Run / job ID | Kết quả |
|---|---|---|
| SmartMart CI / Build and test | [46721961379](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961379), job 142909503202 | **979/979 PASS, 0 FAIL, 0 SKIP**, 979 tên duy nhất |
| QA POS browser / Chromium | [46721961505](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961505), job 142909503809 | **1/1 PASS** |
| QA NFR HTTP proxy | [46721961581](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961581), job 142909502695 | **1/1 PASS**, không phải nghiệm thu NFR staging |
| QA fixture isolation | [46721961777](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961777) | ACL A 2/2, RLS B 5/5, order/fault 15/15; 3 job SUCCESS |
| QA backup rehearsal | [46721961489](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961489), job 142909502237 | Synthetic + baseline/reference-schema restore PASS, không phải restore production |
| DB schema and secret guard | [46721961382](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961382) | SUCCESS |

Tổng **8 check-runs thuộc 6 workflows** SUCCESS. Không cộng các subset, E2E/NFR, isolation hoặc rehearsal vào 979. Regression dùng filter `Category!=BrowserE2E&Category!=NFRBench`.
Build CI thành công: **0 lỗi, 1 warning xUnit2031 có sẵn** tại ObservedSecurityFixtureIsolationTests:195; không ghi “0 cảnh báo” cho lượt này.

Đã kiểm tra log checkout/provenance; tải thực 8 ZIP, tính lại SHA-256 khớp digest GitHub, đối chiếu **32 mục checksum** bên trong. Các TRX đều có outcome Completed, counters total=executed=passed, failed/notExecuted=0 và số tên ordinal duy nhất khớp total. [Verification JSON](../evidence/2026-12-02/pr305-final/verification.json).

Regression gồm 18/18 ca LoyaltyB02. Đã kiểm riêng **39 kết quả PASS** của các nhóm B02, KH-08 endpoint/service/helper, production session/antiforgery, rule freeze, historical recovery, runbook template và bảo toàn ledger. Đây là subset của 979, không cộng thêm. [Tên test và outcome](../evidence/2026-12-02/pr305-final/focused-test-results.json).

## 3. Artifact và SHA-256

| Artifact | Run | Bytes | ZIP SHA-256 |
|---|---|---|---|
| [15528225391 — regression](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961379/artifacts/15528225391) | 46721961379 | 255471 | `7537fbe3563c3a609a0098275dc5c6238d1b95748e33bf30f2d07fb31cc17ab2` |
| [15527004255 — browser](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961505/artifacts/15527004255) | 46721961505 | 4717257 | `4720987833ed1d896ad3e1c1b4480c09f0b552df7ca0fe6d3741d8349f33df6e` |
| [15526914496 — NFR](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961581/artifacts/15526914496) | 46721961581 | 3967 | `af6b4659f0c3873c29a660e340729e5cac51201a1ce1fcf10cef85b7f456d57d` |
| [15527119180 — ACL A](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961777/artifacts/15527119180) | 46721961777 | 2568 | `800e09a6a5bd9bf03ab0a4e0427b23b83a4d43ac35ea7a73e6696f03ee67eda5` |
| [15526459590 — RLS B](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961777/artifacts/15526459590) | 46721961777 | 3053 | `4973d4c4e0ba87846d01779dcca9dffb8fa266ef33a28bd839d8fbad73fe385c` |
| [15526524747 — order/fault](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961777/artifacts/15526524747) | 46721961777 | 5371 | `0c02e186a925aac536239a5b145fb33942933f1915ab648f3aacd386e6d9b347` |
| [15526539484 — synthetic backup](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961489/artifacts/15526539484) | 46721961489 | 1475 | `13302e451a80e03c0473b878be4d196d235322f5edaa7cdf7af326922065f88e` |
| [15525129412 — full-schema reference](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46721961489/artifacts/15525129412) | 46721961489 | 2479 | `7aabc4b1184d4c671d1b6e3f50d4098310a71e452c8e917fdf51ca0f6ab45642` |

Regression `tests.trx` SHA-256: `9a07948c611cbe53870b0f8edc48f39474111358f8cbf3806f841d44a1f6f524`.
Browser `browser.trx`: `ecafd038dedf88edbebc5aff92f1f6496074414a48e67495516d28fac01eb6c7`.
NFR `nfr.trx`: `716c2a48ca1eb17fa33a48e4b69a8228cb565a4d51aead4fcf5e1380be298994`.
Các TRX isolation, provenance source/base/run/attempt và danh sách file của từng ZIP có trong verification JSON.

Raw ZIP/extracted files giữ ngoài repo: `outputs/pr305-final-handoff-20261202/` trong workspace Codex. Không commit signed URL tải xuống, trace/binary, credential hoặc database dump.

## 4. F305-R07–R09 và nhật ký AI

| Finding | Bàn giao |
|---|---|
| R07 | Đã soạn PR body thay số “mới nhất 895/895” bằng CI 979/979 theo 42bb543, source/base/checkout và artifact thực. Chưa đăng: auto-review từ chối cập nhật GitHub vì cần người dùng cho phép rõ việc sửa PR body. Mô tả online vẫn là bản cũ. 895/901 và local 946 giữ tại đúng snapshot lịch sử, không dùng thay CI này. |
| R08 | Xác nhận kỹ thuật 001–004 có đủ, mỗi ID đúng một dòng; nội dung trùng 807f56a sau giải conflict nhật ký. Giữ tác giả Nguyễn Tiến Trung và mô tả tool/công việc lịch sử; không tự ký human approval hoặc sửa provenance cũ. Đợt metadata hiện tại ghi riêng AI-TRUNG-PR305-005. |
| R09 | Báo cáo/evidence mới ngày 02/12; báo cáo cũ có chỉ dẫn snapshot hiện hành, giữ raw/history. Hồ sơ mới đang ở commit cục bộ cho người dùng push, không giả nhận đã xuất hiện trên GitHub. |

Bản PR body đã chuẩn bị ở `outputs/pr305-final-handoff-20261202/PR305-body.md`. Lần gọi update API bị auto-review từ chối; không vượt chặn bằng trình duyệt/CLI hoặc đổi đường gọi. Chờ người dùng cho phép sửa riêng PR body; thao tác đó không push code hoặc đổi HEAD. Báo cáo này và JSON sẽ vào GitHub sau người dùng push; không giả nhận file mới đã publish.

## 5. Dependency và gate còn lại

**R03 — DATABASE DEPENDENCY, #293.** EF mapping/default rule còn TRUE; không sửa baseline/migration/mapping ở đợt bàn giao này. DB-05 #310 bổ sung CHECK độc lập, không giải quyết default loyalty hoặc chứng minh mọi đường seed/repair ngoài repo. Yến phụ trách quyết định default/migration/writer audit; Trung/Hoài phối hợp source B02, Huy kiểm chứng đúng role. Không đóng R03 hoặc áp DDL live từ kết quả 979.

**R05 — D5-B04 ROLLOUT DEPENDENCY, #293/#264.** [D5 V2](../../04-system-design/database/security-contract/d5-loyalty-freeze/D5-02-security-contract-v2.md) và [ADR](../../04-system-design/database/security-contract/d5-loyalty-freeze/D5-07-design-decision-record.md) đã vào develop qua #306 nhưng vẫn ghi PROPOSED/CONDITIONAL/HUMAN APPROVAL PENDING/NOT APPLIED. Runbook #305 giữ EXPERIMENTAL: chưa xác minh fingerprint/id/rate/cutover đã duyệt ở nhánh rerun FALSE; B04 cần manifest, approved deployment identity, unknown COMMIT/HOLD, pre/post assertions, maintenance/drain writer, backup/restore và rollout approval. Không dùng trực tiếp template lên live.

Core A + B2 có điều kiện; **B1/B3 HOLD**. Các bài isolation/rehearsal ở đây không thay nghiệm thu exact TO-BE ACL/RLS, phục hồi owner/grant/runtime-role hoặc dữ liệu thật trước bảo vệ. Không truy cập Supabase live trong đợt này; không xác nhận KH-06 live đã tắt.

- Merge Gate: metadata/evidence đã chuẩn bị; cần Yến/Thăng và reviewer theo phạm vi review lại đúng HEAD. Review CHANGES_REQUESTED ở 05a3805 chưa tự biến thành approval.
- Release Gate: **HOLD**; D5 design/rollout, R03, B04–B08 và nghiệm thu live vẫn chưa hoàn tất.
- Giữ 31 bảng, KH-05/BC-10/KM và lịch sử; không mở lại DT-03/06, không seed/reset/migration/ACL Supabase chung.
- Không đóng #266/#293, không tự approve/merge hoặc tạo tag; hồ sơ mới không phải chữ ký nghiệm thu cuối.
