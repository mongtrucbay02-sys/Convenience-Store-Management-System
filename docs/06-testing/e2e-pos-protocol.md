# E2E POS protocol — #244

## Trạng thái thực thi

**Đã có automation và bằng chứng Chromium thật.** Test `PostgreSqlRuntimeTests.PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation` trong [source Playwright](../../tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.Playwright.cs) được chạy riêng bởi [qa-browser-e2e.yml](../../.github/workflows/qa-browser-e2e.yml), category `BrowserE2E`.

Lượt đã xác minh gần nhất trước sửa RV304: source `dd7d6214d66134da4712058edd806b73022cd346`, [run 46166373916](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373916), **1/1 PASS**. Revision sửa review cần chạy lại; kết quả cuối và chain SHA/checkout/run/artifact/checksum ghi trong [rolling QA report](test-reports/2026-11-27-qa-regression.md).

## Luồng đã được tự động hóa và giới hạn

| Bước thực tế | Assertion/evidence |
|---|---|
| Chromium mở `/login.html`, nhập cashier synthetic, đăng nhập | Điều hướng đến workspace; tài khoản ứng dụng thực |
| Mở POS, thêm một sản phẩm tổng hợp còn tồn | Badge giỏ có một sản phẩm |
| Mở checkout/tiền mặt, nhập 100.000, xác nhận và hoàn tất | Trang hóa đơn hiển thị; ảnh `pos-receipt.png` |
| Đọc DB fixture sau giao dịch | Một hóa đơn, tồn 20 → 19, một giao dịch tiền mặt, quỹ tăng 20.000 |
| Kết thúc | `browser.trx`, `pos-trace.zip`; ảnh lỗi nếu có; cleanup DB thuộc fixture |

Test chỉ chứng minh luồng trên trong ứng dụng và PostgreSQL 17 cô lập. Nó chưa đo thời gian từ thao tác đến render, chưa kiểm thử tìm kiếm/gắn khách/khuyến mãi/điểm, đổi trả, thiếu tồn, checkout retry, quyền sai hoặc toàn bộ 27 Must. Đăng nhập ứng dụng cashier không phải bằng chứng PostgreSQL runtime ACL: bộ browser dùng fixture nghiệp vụ; suite login `smartmart_backend` tách riêng.

## Kịch bản release còn phải thực thi

Dùng disposable staging với cashier/customer/product tổng hợp, giá/khuyến mãi được duyệt, tồn/quỹ/điểm đầu kỳ xác định. Ghi source SHA, SRS revision, browser, actor, expected, ảnh/trace và đối soát DB trước/sau.

1. Login → tìm sản phẩm → sửa số lượng → gắn khách → kiểm tra giảm giá/tổng → trả tiền mặt → kiểm tra mã/tổng hóa đơn → tải lại hóa đơn và xác nhận không ghi mới.
2. Thiếu tồn, invalid quantity, gửi lại checkout, concurrent bán món cuối, quyền sai: không oversell, duplicate hóa đơn hoặc mutation trái quyền.
3. Theo [scope #257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563) và [lead agreement](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898), sau cutoff được duyệt: `diem_cong=0`, `so_tien_mot_diem=NULL`, không `TICH_DIEM`/tăng điểm. KH-08 bị từ chối cả direct request, UI phản ánh scope.
4. Đổi trả/hủy trong scope: hóa đơn mới không điểm không sinh loyalty movement; hóa đơn lịch sử chỉ reversal hợp lệ, atomic kho/quỹ, không lặp/âm điểm.
5. Chạy retained report và các role AD/TN/NK theo criteria được duyệt.

Các kịch bản release trên và LF-01…08 **chưa được xác nhận trên candidate cuối tích hợp**. KH-08 có code/CI riêng ở Draft PR #305; KH-06 chưa được triển khai trong PR đó. Không quy kết single happy path đã nghiệm thu freeze.

## Workflow và deployment gate

Workflow browser hiện chạy trên PR, push `develop` hoặc dispatch; cài Chromium, build, chạy test riêng và upload trace/ảnh/TRX. Đây là check có thể dùng để cấu hình gate. **Chưa có bằng chứng một deployment job/required-check rule đang bắt buộc browser PASS trước triển khai.** Owner phải cấu hình và chứng minh gate đó; CI browser xanh không tự deploy.

SmartMart CI thường loại `Category=BrowserE2E`; 889 ca của run thường và 1 ca browser là hai suite/run riêng. Sau khi sửa code hoặc đồng bộ develop phải chạy lại đúng revision, không đổi nhãn run cũ thành current PASS.

## Lịch sử có artifact cụ thể

Tại source `5325248f028af730008db64c2600cd0fd0c2cc62`, [run 46165517017](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517017) PASS 1/1; [artifact 15271232265](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517017/artifacts/15271232265) đã kiểm tra gồm TRX, receipt PNG và Playwright trace ZIP. Đây là mốc triển khai automation, không phải artifact của revision RV304 mới.

## Gate và an toàn môi trường

Xem [QA status](qa-acceptance-status-20261128.md): merge gate RV304-01…06 đang chờ evidence/review cuối; release HOLD vì các gate nghiệp vụ/security/NFR/deploy riêng. Chỉ dùng PG17/disposable server, dữ liệu tổng hợp và endpoint thực tế trong source. Không browser checkout, seed, migration hoặc DML trên shared Supabase; cleanup chỉ DB thuộc fixture.
