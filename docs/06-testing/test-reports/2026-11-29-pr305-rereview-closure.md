# PR #305 — F305-05/07/08/09 re-review follow-up

> **Snapshot lịch sử.** Bàn giao hiện hành theo HEAD 42bb543/base 86b1180 và CI 979/979 tại [báo cáo ngày 02/12](2026-12-02-pr305-final-handoff.md). Giữ nguyên số liệu/provenance cũ bên dưới; không coi 895/901/local 946 là CI của HEAD mới. Hồ sơ bổ sung đang cục bộ, không phải approval/rollout.

Ngày 29/11/2026. Refs #266, #257, #293, #305. Published HEAD: `8284f5450a38454cb6202f9b2a5d2f6c0ead447c`; base `f102268690e5ae22a571c71e9c4a887ab2258ca9`; merge snapshot `be2237f9ec30daf45da1602a9bccb44fca45724a`.
Nhánh cục bộ `fix/bc-kh-km-scope-locks-20261128`. Đoạn này ghi nhận mốc chuẩn bị trước commit 05a3805; xem trạng thái publish bổ sung bên dưới. Không nhầm các snapshot CI 895 và 901 với phần B02 mới.

## Bổ sung trạng thái publish — F305-R09

Phần follow-up trong báo cáo này đã được commit/push ở HEAD `05a38051a3834c32765d7864b3e85afccbe3ffb7`.
CI [46180966631/job 141090170695](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46180966631/job/141090170695) SUCCESS, **901/901 PASS, 0 FAIL, 0 SKIP**, checkout merge `06057a55e9e1f6843c1d8a01683b3fff8da21b8e` vào base lịch sử `f102268690e5ae22a571c71e9c4a887ab2258ca9`.
[Guard 46180966628](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46180966628) SUCCESS.

[ZIP 15278011866](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46180966631/artifacts/15278011866), 228565 bytes;
ZIP SHA256 `4cc3c9f3b03e41eac2d422faa6578e551fe104db2eb9cddb079dc0741c7433fc`;
TRX SHA256 `92c2c8e6a502c69667c80914a3b9b7f89b5b85b8538bc936b1fa7053da25fae0`.
Nguồn các số liệu/checksum này là final re-review độc lập của Yến tại HEAD đó; lượt B02 không tự tải/tính lại artifact này. Các mốc cũ bên dưới được giữ làm provenance lịch sử, không mô tả trạng thái HEAD hiện hành.

Bản sửa B02 sau đồng bộ develop được theo dõi riêng tại [báo cáo mới](2026-11-29-pr305-b02-remediation.md). CI 901 nêu trên không thay thế CI của HEAD mới. Không xác nhận rollout, B02 toàn bộ hoặc release đã PASS.

## F305-07 — evidence đúng bản đã publish

- [CI 46178151033](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46178151033), job `141081439646`: SUCCESS, log checkout `be2237f`, 895/895 PASS, 0 FAIL/SKIP.
- [Guard 46178151143](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46178151143): SUCCESS.
- GitHub commit API xác nhận merge parents đúng base và HEAD ở đầu báo cáo.
- [Artifact 15276363538](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46178151033/artifacts/15276363538) đã tải qua connector, 227054 bytes; tính lại ZIP SHA256 `e1013a6810dd8f2b97a3be194cb79f2f61d363f7e63b290513cecb1b81a687e9`, khớp digest GitHub.
- Đã đọc `tests.trx`: total/executed/passed=895, failed/notExecuted=0, 895 result names khác nhau theo ordinal. TRX SHA256 `0987735fb2e92c29b0118b4c1b1685c4a41b11845f109a2c1c64c7293390cb34`.
- ZIP chỉ có tests.trx, không tự nhận có manifest/provenance.json. Provenance của checkout đối chiếu từ log/API; không suy ra chỉ từ tên artifact.
- Báo cáo KH-08 và follow-up đã sửa trạng thái publish. JSON cũ ghi uncommitted/pushed=false giữ nguyên như evidence lịch sử tại timestamp trước push, không dùng mô tả trạng thái HEAD 8284f54 hiện tại.

## F305-09 — nhật ký AI

Đã thêm `AI-TRUNG-PR305-001`–`003` vào [ai-usage-log.md](../../09-ai-usage/ai-usage-log.md), ghi đúng phần code/test/docs, các snapshot build/CI/live và người review còn chờ. Không tự ghi reviewer đã approve, không thêm credential hoặc nội dung chat nhạy cảm.

## F305-05 — session thật và antiforgery hợp lệ

`PostgreSqlRuntimeTests.Kh08Session.cs` chạy ứng dụng production bằng fixture PostgreSQL 17 tạm, dùng API login thật và CookieContainer:

- Lấy MVC antiforgery token/cookie thật từ form tạo khách.
- Positive control: POST Save với token đó và model không hợp lệ trả 200, chứng minh token được framework chấp nhận; không tạo khách mới.
- Session còn hạn + token hợp lệ: KH-08 trả 403 ProblemDetails đúng status/code/feature; điểm/ledger không đổi.
- Session được fixture cho hết hạn sau positive control: gửi lại cookie/token cũ bị 401 HET_PHIEN, cookie phiên bị xóa; điểm/ledger không đổi.

Không thêm endpoint test vào production, không sửa authentication/filter để đạt test. Đây là kiểm chứng chức năng trên PG17 cô lập, không nghiệm thu TO-BE ACL/RLS hoặc ghi shared Supabase.

## F305-08 — assert trước COMMIT và exact deployment identity

[Runbook](../../07-deployment/loyalty-freeze-rollout-20261129.md) nay yêu cầu owner điền **cả** approved current_user và session_user theo manifest được duyệt. Placeholder chưa điền, sai một identity hoặc runtime backend đều bị từ chối; không coi mọi role khác backend là deploy role hợp lệ.

Trong cùng transaction, trước COMMIT có assertion tự động effective rule=false và không có rule tương lai. Thất bại phải ROLLBACK, không chỉ yêu cầu người đọc SELECT kiểm bằng mắt.

Test đọc nguyên SQL template từ Markdown, chỉ thay hai identity bằng test login của cluster disposable:
- Đúng identity: các test append một lần/idempotency và future-rule guard tiếp tục áp dụng.
- Sai current_user; sai session_user; chưa điền placeholder: fail trước INSERT, rule/ledger không đổi.
- Fault injection BEFORE INSERT làm rule bị bật: assertion sau INSERT gây lỗi, transaction rollback và không có dòng mới được commit.

Trigger fault chỉ có trong test DB, không migration/trigger production. SQL template không được chạy live. Exact identity trong SQL không thay thế approval, backup/restore, drain writer hoặc owner review D5.

## Kết quả cục bộ mới

- Build Release: **0 lỗi, 0 cảnh báo**.
- Full suite trên hai cluster PG17 loopback mới: **901 PASS, 0 FAIL, 0 SKIP**, **6m45s**. Sáu case mới của session/antiforgery/exact identity/postcondition đều Passed; nằm trong tổng 901, không cộng thêm. Hai cluster đã dừng sau khi chạy.
- TRX: `isolated-20261129-020858/full-regression.trx` dưới evidence root; đây là kết quả cục bộ của phần bổ sung sau 8284f54, không phải CI mới.
- TRX SHA256: `d3023ecbf5753a92ae0282f9ee7db72d5be8ca873eec65803edbd3fdf4bdf390`. [Evidence tóm tắt](../evidence/2026-11-29/pr305-rereview/verification.json) ghi riêng published CI và local follow-up, checksum ZIP/TRX và các guard đã kiểm thử. SQL block hiện tại khớp nguyên văn resource đã test.
- Evidence root ngoài repo: `outputs/pr305-rereview-20261129/`. ZIP/TRX CI của 8284f54 nằm ở đó, không đưa binary vào Git.
- Chưa có CI cho phần bổ sung chưa commit. Sau user push phải kiểm tra CI tại HEAD mới; không dùng 895 CI thay thế.

## Workflow / release

Tại lúc đối chiếu, PR #305 đã Ready for review; requested reviewer Thăng, chưa có review chính thức được submit trong API. Chưa tự gửi request cho Yến, không thay Draft/Ready, không approve hoặc merge. Các trạng thái có thể thay đổi và phải kiểm lại trước merge.

KH-06 live/D5 vẫn chưa áp trong lượt này. Không SQL write probe, ACL/RLS, reset/seed, migration hoặc đăng nhập ứng dụng trên Supabase chung. Giữ #266/#293 mở; release HOLD tới khi đủ điều kiện nhóm.
