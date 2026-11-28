# D5-05 — Bất biến và ma trận nghiệm thu

| ID | Bất biến | Cơ chế thực thi | Bằng chứng bắt buộc |
|---|---|---|---|
| INV01 | Hóa đơn mới sau cutover: diem_cong=0, tỷ lệ NULL | Rule false hiệu lực + checkout fail-closed | Test POS rule false/thiếu/chỉ tương lai |
| INV02 | Không có TICH_DIEM mới | Checkout ứng dụng; B3 HOLD | Regression ứng dụng + audit tổng hợp (từ chối RLS chỉ khi B3 được duyệt) |
| INV03 | Không có DIEU_CHINH mới | Controller/service/helper; B3 HOLD | HTTP 403 và test helper trực tiếp |
| INV04 | Ledger lịch sử không đổi | ACL SI + trigger hiện hữu | Fingerprint trước/sau; UPDATE/DELETE bị từ chối |
| INV05 | Thu hồi hóa đơn cũ dùng snapshot gốc | Transaction POS/DT | Regression hủy/trả cũ và retry |
| INV06 | Không thu hồi giả đối với hóa đơn 0 điểm | POS/DT | Regression hủy/trả mới |
| INV07 | Số dư không âm và không thu hồi lặp | Logic nghiệp vụ/constraint | Test transaction + đồng thời |
| INV08 | Runtime không thể tái kích hoạt rule | ACL A + B2 có điều kiện; B1 HOLD | ACL hiệu lực và test ghi âm tính cô lập |
| INV09 | Không mất lịch sử hoặc đổi schema/ACL ngoài phạm vi | Assertions triển khai | Catalog diff và sao lưu/khôi phục |
| INV10 | Giữ KH-05/BC-10/KM | Luồng đọc/nghiệp vụ | Regression và kiểm tra role |

## Kịch bản âm tính bắt buộc
Thiếu rule, chỉ có rule tương lai, rule tương lai bật, rule false ngoài dự kiến, sai role/project, ACL drift, postcondition thất bại, checkout đồng thời, restore/seed rỗng và chạy lại, ledger bị từ chối phải rollback số dư. SELECT đúng role và thu hồi hợp lệ trên bản sao; INSERT/UPDATE/DELETE rule bị từ chối; nextval sequence chỉ kiểm tra từ chối nếu duyệt B1; loại ledger bị từ chối chỉ nếu duyệt B3. Assert SQLSTATE và nguyên nhân lỗi dự kiến, không chỉ bất kỳ exception nào. Không thay credential runtime bằng owner hoặc SET ROLE khi lấy bằng chứng đăng nhập đúng role.

## Yêu cầu bằng chứng
SHA, base/merge SHA, artifact ID, tổng TRX/không bỏ qua, checksum đã kiểm chứng, hồ sơ test, UTC thu thập, cutoff/rule ID được duyệt, catalog trước/sau. 895/895 tại SHA PR #305 đã review chỉ là CI lịch sử, không chứng minh B02 hay thay đổi D5. Smoke live chỉ đọc, VerifyFull phía client cùng current/session identity chính xác, thuộc tính role và rule hiệu lực, số vi phạm tổng hợp từ cutover; không có hóa đơn nghĩa là chưa quan sát vi phạm, không phải nghiệm thu nghiệp vụ. Không test ghi trên Supabase dùng chung.

## DR-06 / DR-07 / DR-08 — Thực thi và đặc tả fingerprint
Bất biến ứng dụng INV01/02/03/05/06/07/10 cần test nghiệp vụ; INV08 cần kiểm tra quyền hiệu lực; INV04 cần ACL/trigger và fingerprint lịch sử; INV09 thuộc triển khai/bằng chứng. B3 và phần WR-06 liên quan chưa được triển khai theo thiết kế này; không tuyên bố thực thi xuyên bảng.

Khi mọi writer đã drain, lấy snapshot chỉ đọc nhất quán trước thay đổi và một snapshot sau COMMIT trước khi mở lại. So sánh manifest chuẩn hóa có phiên bản: danh tính object catalog, owner, định nghĩa, ACL và grant options, policy, constraint/index, quyền role/sequence sắp theo khóa ổn định; dòng rule và ledger sắp theo id; snapshot tích điểm bất biến của hóa đơn (id, id khách, diem_cong, so_tien_mot_diem, thời điểm thanh toán) sắp theo id; id khách và diem_hien_co sắp theo id. Xác minh tên cột theo schema thật tại B04. Serialize giá trị có kiểu dữ liệu, NULL tường minh, timestamp UTC với độ chính xác cố định, thứ tự khóa ổn định, UTF-8 LF; SHA-256 riêng từng tập; ghi số dòng, cutoff và phiên bản thuật toán. Dùng cùng cách serialize trước/sau; chỉ lưu hash tổng hợp/số lượng và catalog không nhạy cảm trên Git, không lưu dữ liệu khách/ledger thô. Giữ backup đầy đủ trong kho hạn chế truy cập đã duyệt. Kỳ vọng: tập rule lịch sử không đổi, thêm đúng một rule false được duyệt (hoặc chạy lại khớp evidence); fingerprint ledger/hóa đơn/số dư giống nhau trước resume; catalog chỉ khác theo allowlist A+B2. Bộ đếm sequence có thể tăng, không coi là schema drift. Sau resume có thể có hóa đơn mới, sự kiện thu hồi và thay đổi khách hợp lệ; so sánh tập lịch sử bất biến và đối soát sự kiện nghiệp vụ thay vì yêu cầu hash toàn bảng luôn bằng nhau. Không có giao dịch sau cutover = NOT_OBSERVED, không phải PASS. Dừng khi có sai lệch chưa giải thích.
