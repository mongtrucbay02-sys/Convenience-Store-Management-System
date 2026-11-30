# PR #308 — Rà soát tài liệu và hướng dẫn xác minh Candidate Gate (29/11/2026)

## Phạm vi và nguồn

- PR: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308
- Source được đối chiếu trước ghi biên bản: `fdc74720f664a5aa623e86628951e9785a6e6917`; base `develop` = `b3159dd817cd17b0a67c9f93a713def62429344a`, tại thời điểm kiểm tra ahead 13 / behind 0.
- Đã đọc trực tiếp nội dung Markdown `qa-deployment-chapter-draft.md`, `qa-slide-outline.md`, `README.md`, manifest `qa-deliverables-2026-11-29.json`, đối chiếu `srs-reference-review-20261129.json`, review của Yến/Thăng và `.github/workflows/qa-release-candidate.yml`.
- **Giới hạn kiểm chứng độc lập:** môi trường kiểm tra chưa tải/render lại được bản DOCX/PPTX từ GitHub, vì vậy số trang, bố cục, notes thực tế, link nội bộ và hoạt động bằng Microsoft PowerPoint **CHƯA ĐƯỢC XÁC MINH LẠI**. Thông tin 8 trang/10 slide và checksum là *báo cáo trong manifest hiện có*, không phải phép hash/render mới.

## Kết quả rà soát nội dung có thể xác nhận

1. **Mốc lịch sử được phân biệt rõ:** chương Markdown và slide outline dùng develop `b3159dd8`, regression 904/904, Chromium 1/1; không tự nhận đó là kết quả của PR #308. Các lượt 915/915 và 4/4 thuộc HEAD QA `fdc74720`; phải giữ riêng mốc source/run/artifact và không đưa vào binary cũ nếu chưa được tích hợp/phê duyệt.
2. **Ranh giới nghiệm thu được nêu:** tài liệu không coi HTTP proxies là nghiệm thu NFR staging, không thay browser CI bằng thử in K80 thật, không coi synthetic restore `--no-owner --no-acl` là kiểm chứng TO-BE ACL/RLS, và vẫn giữ Release HOLD.
3. **Nguồn SRS và truy vết:** tài liệu ghi citation `ecc72e43` của PR #301 trong bản Office lịch sử. Ledger PR #308 có đối chiếu delta Markdown `ecc72e43` → `50fa5ac4` (R11–15). Khi ghép báo cáo cuối, Thăng phải xác nhận nguồn SRS **đã được duyệt** tại integrated SHA; không gọi citation `ecc72e43` là bản mới nhất vĩnh viễn hoặc là approval.
4. **Mục báo cáo cá nhân:** phần AI log 3.2 và đóng góp 3.3 là *bản nháp đề xuất*, Huy phải kiểm tra nội dung đúng việc đã trực tiếp làm và tự xác nhận; không ký thay Huy.
5. **Review còn cần người thật:** Thăng review nội dung/SRS/truy vết; Yến audit độ đúng của các claim/evidence; Trang xác nhận template nhóm và chạy native PowerPoint. Render/manifest do tác giả báo cáo không tương đương approval.

## RV308-10 — Candidate Gate đã PASS tại source SHA 81b692a7 (bổ sung xác minh 30/11)

Workflow `.github/workflows/qa-release-candidate.yml` **chỉ** có `workflow_dispatch`, không có trigger PR/push. Sau biên bản ban đầu, Huy đã kích hoạt qua GitHub CLI. GitHub Actions [run 46272224257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46272224257) là `workflow_dispatch`, attempt 1, **source/checkout SHA `81b692a7fc8d1221c6b28219f812aedce8b3af59`**; 6/6 jobs `SUCCESS`, bao gồm package consumer cùng-run. [Yến đã review độc lập và đánh giá RV308-10 PASS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6103897480): 4 ZIP / 319 payload khớp checksum, 21/21 binding checks, `gates.json` có `release_gate=HOLD` và `deployed=false`. Các kết quả này **chỉ gắn với SHA đã chạy**, không tự kế thừa cho commit sửa tài liệu về sau.

Lệnh workflow dispatch bên dưới chỉ là **hướng dẫn tái kiểm nếu HEAD đổi hoặc reviewer yêu cầu**, không phải việc còn thiếu ở SHA `81b692a7`: mở [QA release candidate gate](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/workflows/qa-release-candidate.yml) → **Run workflow** → chọn nhánh QA và kiểm SHA → chạy.

Các điều kiện reviewer kiểm sau dispatch:
- Toàn bộ **policy, regression, browser, demo và package** SUCCESS trong **cùng run**, không dùng 7 producer runs PR độc lập thay thế.
- `policy` chạy `require-candidate-gates.py --self-test` và `test-candidate-evidence.py`.
- `package` chỉ thực thi khi cả 4 needs thành công; `require-candidate-gates.py` xác thực evidence từ các reusable jobs trong run trước khi `dotnet publish`.
- ZIP `qa-candidate-<run_id>-<run_attempt>` có nguồn, provenance, checksums, package đúng HEAD và artifact inventory; không chấp nhận checksum chỉ được ghi trong comment.
- Candidate là **gói QA, không phải triển khai**: không có deployment credentials/step, không tự đổi `release_gate: HOLD` hoặc `deployed: false`.
- **Quan trọng:** bất kỳ commit tài liệu mới nào trên branch đều đổi HEAD; phải chọn/kiểm đúng SHA mới sau commit, không dùng 7/7 kết quả cũ như evidence cho HEAD mới.

## Kết luận

**RV308-10: PASS tại SHA `81b692a7` theo Yến; Technical Merge Gate PASS trong phạm vi QA candidate của SHA đó. RV308-15: CONTENT REVIEWED IN MARKDOWN, BINARY/POWERPOINT/HUMAN SIGN-OFF PENDING.** PR còn OPEN, không suy diễn đã được toàn nhóm phê duyệt hoặc được phép merge. Release Gate: HOLD. Không merge, deploy, seed, restore hoặc migration Supabase dùng chung; không tự nhận xác nhận của Yến/Thăng/Trang/Huy.

Sau khi workflow thực chạy: đính kèm link run, run attempt, exact HEAD, kết quả từng job, artifact IDs + SHA-256 ZIP và manifest/payload proof tại PR #308 và #264; mời reviewer quyết định lại.

## Ghi chú đồng bộ sau review Yến (30/11/2026)

- Yến đã xác nhận *technical* candidate PASS, nhưng yêu cầu bổ sung snapshot run `46272224257` tại #264/ledger và không commit chỉ để sửa định dạng rồi làm mất SHA đã kiểm. Nội dung sửa này chỉ là biên bản, **không chạy lại candidate tại commit mới**; giữ rõ source evidence `81b692a7`. Tránh phát biểu candidate tự động PASS trên HEAD tài liệu mới.
- Phần đang chờ theo RV308-15: Huy tự xác nhận nhật ký AI và đóng góp; Thăng rà soát Word/PPTX/SRS và ghép tài liệu; Trang xác nhận template và kiểm native PowerPoint; Yến duyệt claim QA/DB theo phạm vi. Không tự ký thay.
- Các release blockers RV308-04/05/06 và #293/#264/#242, tích hợp #305/#306/#307/#309, NFR staging/UAT/in K80/HTTPS chưa được xóa chỉ vì candidate thành công.
