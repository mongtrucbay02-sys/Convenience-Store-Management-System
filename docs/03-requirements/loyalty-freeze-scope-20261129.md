# Phạm vi Loyalty cuối kỳ — bổ sung ngày 29/11/2026

Refs #257, #266, #293, #305. Căn cứ: [quyết định DISABLE & FREEZE](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563) và [Trung xác nhận](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898).
Đây là bản Markdown đồng bộ scope để Thăng đưa vào SRS/MoSCoW/Word cuối; không tự xác nhận bản Word hoặc release đã nghiệm thu.

| Use case | Phạm vi cuối | Yêu cầu thực hiện |
|---|---|---|
| NH-09, BC-09/10/11, KM-05/06 | KEEP | Giữ chức năng; không đồng nhất KEEP với PASS nghiệm thu. |
| DT-03, DT-06 | CUT | Không tích hợp thêm luồng đổi/duyệt ngoại lệ. Giữ lịch sử chứng từ đang tồn tại và luồng trả thường còn trong scope. |
| KH-01–05 | KEEP | Quản lý khách, lịch sử mua/điểm; tiếp tục che thông tin theo quyền và bảo toàn lịch sử. |
| KH-06 | DISABLED / FREEZE | Sau cutover được duyệt, hóa đơn mới có `diem_cong=0`, `so_tien_mot_diem=NULL`, không có event `TICH_DIEM`. Không reset số dư, sửa hóa đơn cũ hoặc cộng bù. |
| KH-07 | CUT | Không phát triển UI/API cấu hình tích điểm. Không xóa bảng/quy tắc cũ; seed/repair thuộc deployment owner. |
| KH-08 | LOCKED / FREEZE | Chặn điều chỉnh thủ công ở endpoint, service và helper; bỏ form/nút gửi điều chỉnh trên UI. |

## Quy tắc giữ lịch sử

1. Hủy/trả hóa đơn đã cộng điểm trước cutover vẫn dùng snapshot điểm/tỷ lệ của hóa đơn gốc, có transaction và chống thu hồi lặp; không làm điểm âm.
2. Hủy/trả hóa đơn mới không cộng điểm thì không phát sinh thu hồi điểm giả.
3. KH-05 và BC-10 vẫn đọc cả lịch sử `TICH_DIEM`, `THU_HOI_*`, `DIEU_CHINH`; không đổi/xóa nhãn của event lịch sử. BC-10 sau cutover không được diễn giải rằng tích điểm hiện đang bật chỉ vì báo cáo có dữ liệu cũ.
4. Khuyến mãi/thành viên không thay đổi. Dừng điểm không đồng nghĩa tắt ưu đãi thành viên hay xóa khách khỏi POS.
5. Giữ nguyên 31 bảng. Không DROP, reset hoặc thu hồi INSERT của toàn bộ ledger.

## Điều kiện triển khai và trạng thái

Backend KH-08 đã có bản sửa cục bộ; form điều chỉnh được bỏ trong bản bổ sung này. KH-05/BC-10 vẫn hoạt động. Quy tắc KH-06 false được kiểm thử trên PG17 tạm, **không tự áp lên Supabase dùng chung**.
Quan sát live gần nhất ở [báo cáo kiểm chứng](../06-testing/test-reports/2026-11-29-pr305-caller-live-verification.md) vẫn thấy rule id=1 bật, 10.000đ/điểm; đó là snapshot, không phải xác nhận đã tắt live.

[D5 bổ sung](../04-system-design/database/security-contract/loyalty-freeze-d5-20261129.md) và [runbook rollout](../07-deployment/loyalty-freeze-rollout-20261129.md) là phần riêng của release gate F305-02, chờ Yến/Hoài/Huy/Thăng review theo phân công. Không sửa evidence lịch sử của #300, không tự đóng #187/#186/#189/#266/#293 hay nộp comment GitHub.
