# Bằng chứng kiểm thử giao diện của Trang

Bộ bằng chứng cho [PR #309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309), nguồn ứng dụng **`f6fa3c524677673c6f40ab07519a7d0066032b83`**, ngày chạy **29/11/2026**. Môi trường là PostgreSQL 17 tạm và dữ liệu mô phỏng của CI. Đây là kết quả tự kiểm thử để review; chưa phải nghiệm thu hoặc xác nhận khảo sát thực địa.

## Kết quả và cách đọc

| Hạng mục | Kết quả tại nguồn f6fa3c5 | Bằng chứng |
|---|---|---|
| Regression | 904/904 Passed; 0 failed; 0 skipped | [Kết quả đã giới hạn trường dữ liệu](regression/results.json), [nguồn chạy](regression/provenance.json) |
| Chrome 158.0.8127.88 | 1 test Passed; 108 quan sát bố cục | [TRX](chrome/frontend.trx), [quan sát](chrome/frontend-observations.json) |
| Edge 158.0.4370.45 | 1 test Passed; 108 quan sát bố cục | [TRX](msedge/frontend.trx), [quan sát](msedge/frontend-observations.json) |
| Firefox 146.0.1 | 1 test Passed; 108 quan sát bố cục | [TRX](firefox/frontend.trx), [quan sát](firefox/frontend-observations.json) |
| POS browser E2E | 1/1 Passed | [TRX](pos/browser.trx), [nguồn chạy](pos/provenance.json) |
| K80 và A4 | Chrome/Edge xuất PDF đạt kiểm tra nội dung và khổ giấy | [Chrome](chrome/print-verification.json), [Edge](msedge/print-verification.json), [PDF](print/) |

Mỗi bộ 108 quan sát gồm **27 trạng thái trang × 4 chiều rộng 360, 768, 1366, 1920 px**; đây không phải 108 test độc lập. Chiều cao viewport là 900 px. Các JSON ghi không có tràn ngang của tài liệu hoặc lỗi JavaScript trong phạm vi kiểm tra. Firefox chỉ kiểm tra print media, không xuất PDF trong bộ này.

Ba mẫu K80 (hóa đơn, in lại, phiếu trả) có một trang mỗi mẫu, rộng khoảng 80,095 mm. Phiếu nhập A4 dài bốn trang, rộng khoảng 209,889 mm, có 35 dòng hàng, tổng 70 đơn vị và 350.000 đồng. Các ảnh trong [screenshots](screenshots/) là dữ liệu giả; [print-preview](print-preview/) là ảnh trang đầu của PDF. Ảnh lịch sử khách hàng thể hiện trạng thái rỗng của fixture, không chứng minh lịch sử có dữ liệu.

## Nguồn chạy và tính toàn vẹn

- [SmartMart CI 46258695000](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695000).
- [QA Trang frontend 46258695004](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695004).
- [QA POS browser E2E 46258695072](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695072).
- [Sổ kiểm chứng](verification.json) ghi đủ sáu workflow, artifact ID, SHA-256 và giới hạn.
- [SHA256SUMS.txt](SHA256SUMS.txt) kiểm tra các file thực sự được đưa vào thư mục này. Chạy `sha256sum -c SHA256SUMS.txt` từ thư mục hiện tại.

Các file `artifact-SHA256SUMS.txt` trong từng thư mục con là danh mục của **artifact CI đầy đủ**, có cả trace và ảnh không được sao chép toàn bộ vào Git. Không chạy các danh mục đó như thể mọi payload đều có trong bộ rút gọn này. `provenance.json` giữ nguyên nguồn checkout, source head, base và run ID.

Khi chuẩn bị xuất bản, 44 file bằng chứng gốc đã được khôi phục và đối chiếu đúng Git blob SHA. Artifact regression được tải lại, đối chiếu SHA-256 ZIP và TRX, rồi trích 904 kết quả chỉ gồm `test_id`, `class`, `method`, `outcome`, `duration`. Không xuất bản raw TRX regression, tham số ca kiểm thử, đầu ra thực thi, stack trace hoặc dữ liệu môi trường. Log build là log cũ của lần chuẩn bị tại f6fa3c5; việc khôi phục không chạy lại build hoặc các test ứng dụng. Báo cáo Word và Markdown được dựng lại thành phiên bản mới và có hồ sơ kiểm tra riêng trong `docs/10-final-report`.

## Giới hạn và bước nghiệm thu

Máy in K80/A4 thật và hộp thoại in của hệ điều hành **NOT VERIFIED**. Luồng phiếu trả dùng fixture được tạo qua service sản xuất để đọc/in, không phải kiểm thử hoàn chỉnh form trả hàng. Cảnh báo tồn thấp đã có bằng chứng; cảnh báo hết hạn thiếu mô hình lô/ngày hết hạn, xem [đề xuất dữ liệu](../../../../04-system-design/ui/trang-expiry-alert-dependency.md), **PROPOSED / NOT IMPLEMENTED / NOT APPROVED**, các ca EXP **NOT RUN**.

UI CUT đã ẩn các điểm tương tác được nêu trong PR; chặn gọi trực tiếp ở backend còn phụ thuộc PR #305 và #307 chưa gộp. Sau khi tích hợp các guard đó cần cập nhật kỳ vọng và chạy lại ca liên quan. Review mockup, xác nhận bàn giao #13/#254, review theo cặp phụ trách và merge PR #309 vẫn **HOLD**. Xem [báo cáo kiểm thử §8](../../../test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129) và [ma trận nghiệm thu](../../../test-reports/final-acceptance-matrix.md).
