# Slide kiểm thử và triển khai — bàn giao #265

**Số liệu Office giữ nguyên:** b3159dd8 (904/904 + Chromium 1/1); chưa gán c4/remediation CI vào slide. Lượt R1 cập nhật citation SRS trong speaker notes slide 5/7 sang [nguồn ecc72e4 ngày 29/11 đã đối chiếu](../06-testing/test-cases/srs-reference-review-20261129.json), giữ nguyên nội dung và bố cục trình chiếu. [RV308-08](../06-testing/pr308-remediation-handoff-20261129.md#5-rv308-08--review-tài-liệu-và-xác-nhận-cá-nhân) vẫn chờ Thăng review, Trang xác nhận template/native PowerPoint và Huy tự xác nhận nhật ký AI; manifest/layout check không phải human approval.

**Đã có file PowerPoint thực tế:** [qa-deployment-huy-2026-11-29.pptx](slides/qa-deployment-huy-2026-11-29.pptx), 10 slide, có bảng và sơ đồ chỉnh sửa được, speaker notes và đường dẫn nguồn. Nội dung chương tương ứng nằm trong [DOCX của Huy](qa-deployment-huy-2026-11-29.docx) và [bản Markdown](qa-deployment-chapter-draft.md).

## Mốc số liệu và phạm vi

- Mốc sau merge PR #304: source = checkout `b3159dd817cd17b0a67c9f93a713def62429344a`.
- SmartMart CI push develop [46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132), attempt 1: **904/904 PASS, 0 fail/skip**.
- Browser POS push develop [46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163), attempt 1: **1/1 PASS**. Đây là suite riêng, không cộng thành 905 regression.
- Yến đã phê duyệt phạm vi QA tại HEAD `045d9f7c`; Trung đã merge PR #304 lúc 03:14:23 UTC ngày 29/11/2026. [PR và review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304#pullrequestreview-6099635757).
- **Release Gate hệ thống vẫn HOLD.** Không tự gắn acceptance cho 27 Must, NFR, TO-BE quyền DB hoặc triển khai chỉ từ số test xanh. Không DML/reset/seed/migration trên Supabase dùng chung.

## Nguồn mẫu và vị trí ghép

Deck dùng mẫu hiện có tại [PR #303](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/303), commit `53b9ad362f9615e96031ebacc4e68c47597081c4`, file `docs/10-final-report/slides/slide_tong-quan-phan-tich_v1_28-11-2026.pptx`. Giữ trang mở đầu “Phần 6 · Kiểm thử và triển khai” của Huy, master/layout, kích thước 960×540, màu xanh lá/cam và font Cambria/Calibri.

Chưa tìm được file chứng minh đây là mẫu riêng do Trang bàn giao tại #265/#268. Vì vậy deck đã có bản hoàn chỉnh để review và ghép, nhưng checkbox “theo mẫu #6 Trang” cần Trang xác nhận. Không thay nội dung hoặc tự ghi nhận phê duyệt của thành viên khác.

## Nội dung 10 slide

| Slide | Tiêu đề / thông điệp | Evidence và giới hạn cần nói |
| --- | --- | --- |
| 1 | Phần 6 · Kiểm thử và triển khai | #4 Tạ Quang Huy; mốc evidence 29/11/2026, b3159dd8. |
| 2 | Kết quả sau merge PR #304 | 904/904 regression và 1/1 Chromium POS; hai run/attempt riêng; Release HOLD. |
| 3 | Kiểm thử nhiều lớp, evidence có nguồn | Source → unit/PG/HTTP và browser → TRX/ZIP/manifest → review. Isolation cũ tại 9460e39 có A2/B5/order-fault15, không gán thành run mới. |
| 4 | POS: một luồng đã chạy trên browser | Ảnh receipt nguyên gốc từ artifact 15293625219; tổng 20.000 đ, tiền thừa 80.000 đ; có assertions hóa đơn/tồn/quỹ; chưa thay K80 thật, luồng âm hay UAT. |
| 5 | NFR-HN: đã đo proxy, còn đo staging | HN-01…05 và ngưỡng SRS; 1.000 sản phẩm/10.000 hóa đơn/180 ngày; HTTP proxies chưa đủ full NFR. |
| 6 | NFR-BM: bảo mật theo từng tiêu chí | BM-01…09, evidence liên quan và phần chưa chứng minh; HTTPS web khác DB VerifyFull. |
| 7 | NFR-TC: kiểm chứng đúng môi trường | TC-01 responsive và kích thước đề xuất; TC-02 Chrome/Edge/Firefox; TC-03 browser/driver máy in. Chromium không đại diện cả ba browser. |
| 8 | Triển khai có kiểm soát và phục hồi | Sơ đồ browser → HTTPS proxy → .NET 10 → PG17; baseline restore 31 bảng/3 view; chưa chứng minh runtime URL, ACL/owner, RPO/RTO. |
| 9 | Bàn giao để kiểm tra độc lập | Hai artifact ID, kích thước, SHA-256 ZIP; 6/6 payload manifest khớp; provenance b3159dd8. |
| 10 | Phần đã bàn giao và gate còn lại | Thăng review SRS/tài liệu; Yến DB/Security; Trang xác nhận mẫu; Trung điều phối; Huy bổ sung NFR/UAT/deployment evidence. |

## Hỏi đáp và ghi chú cho người thuyết trình

**904/904 nghĩa là hết lỗi?** Chỉ các assertion trong suite và source/run đã nêu đạt. Coverage, per-UC acceptance, UAT và quyết định phát hành là các bước riêng. Các lượt isolation chạy lại case con không tăng tổng regression.

**Đã có browser thật chưa?** Có Chromium POS happy path với ảnh/TRX/trace, cùng kiểm tra hóa đơn, tồn kho và quỹ. Chưa coi đây là bằng chứng đầy đủ cho ba browser theo SRS, mọi viewport, luồng âm, đổi trả hoặc máy in K80 thật.

**NFR chạy xanh có nghĩa đạt ngưỡng?** Lượt benchmark tạo raw samples và đối soát dữ liệu; chưa áp dụng đầy đủ metric và môi trường staging trong SRS. Số đo p95/p50/max lịch sử giữ đúng source `5325248`/run `46165517092`; không đổi SHA để trình bày như số liệu sau merge.

**Backup đã đầy đủ chưa?** Baseline schema/reference rehearsal đã chạy. `--no-owner --no-acl` chưa kiểm owner, ACL, global runtime roles hoặc TO-BE; chưa phải demo/production recovery đã nghiệm thu.

**PR đã nghiệm thu chưa?** Phạm vi QA PR #304 đã được Yến review và Trung merge. Nghiệm thu hệ thống vẫn theo [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264), [#244](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/244), [#293](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/293), [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257), [#242](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/242). Không tự đóng issue sau merge.

## Bàn giao và kiểm tra trình bày

Chương DOCX giữ A4, Times New Roman 13 và hệ heading của bản báo cáo #303; có 8 trang và đầy đủ nguồn/checksum. Deck có 10 slide, 6 bảng native, 2 sơ đồ native và ảnh receipt thật; nguồn chi tiết trong speaker notes. Cả 8 trang DOCX và 10 slide được render, xem từng trang/slide, kiểm bảng, chữ, ảnh và chiều mũi tên trước bàn giao.

Các xác nhận reviewer còn lại được giữ nguyên: Thăng/Yến review nội dung/evidence; Trang xác nhận mẫu. Bản bàn giao không tự ghi “đã ký nhận” hoặc “release hoàn tất”. Các workflow/test bổ sung trên nhánh mới phải có run/HEAD riêng trước khi cập nhật số liệu trình bày.
