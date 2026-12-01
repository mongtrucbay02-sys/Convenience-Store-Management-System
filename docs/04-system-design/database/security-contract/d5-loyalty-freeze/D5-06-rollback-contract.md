# D5-06 — Hợp đồng hoàn tác (rollback)

PROPOSED. Tách hoàn tác quy tắc/dữ liệu khỏi hoàn tác quyền. Không âm thầm bật lại điểm, sửa hóa đơn/ledger cũ, đặt lại số dư, xóa rule đã thêm, khôi phục quyền diện rộng hoặc chạy EF Down trên live.

## Trước COMMIT
Một transaction được duyệt cho việc thêm rule và các delta ACL/RLS đã chọn; lỗi danh tính, drift, khóa, phụ thuộc hoặc assertion => hủy và rollback; giữ maintenance. nextval có thể để lại khoảng trống sequence dù rollback; không setval. Xác nhận dòng lịch sử và ACL hiệu lực không đổi bằng truy vấn chỉ đọc mới.

## Sau COMMIT
Giữ maintenance nếu smoke runtime thất bại. Lưu bằng chứng sự cố; chẩn đoán phiên bản ứng dụng, rule hiệu lực và catalog. Ưu tiên sửa tiến hoặc quay lại phiên bản ứng dụng tương thích vẫn giữ freeze. Chỉ mở writer khi được duyệt và kiểm tra runtime thành công.

Hoàn tác quyền, nếu được duyệt độc lập: chỉ khôi phục grant/policy thực sự đã đổi từ preflight ngay trước rollout (A INSERT/UPDATE; B1 USAGE nếu từng thu hồi; B2 policy cũ chính xác; B3 chỉ xóa restrictive policy mới). Xác minh grantor/options và không có delta khác. Không chạy mù trên baseline đã drift; cần assertions transaction và regression cô lập. Khôi phục quyền ghi là thao tác nhạy cảm có thể làm yếu freeze; giữ maintenance cho đến khi được duyệt rõ.

Hoàn tác rule riêng biệt: chỉ khi có quyết định nghiệp vụ mới, drain lại và thêm rule có hiệu lực từ snapshot được duyệt; không xóa rule false, không lùi ngày hiệu lực, không cộng điểm hồi tố. Nếu đã áp B3, phối hợp thay đổi policy trước khi bật điểm; test hành vi đúng role. Khôi phục backup dành cho phục hồi thảm họa, không phải undo thường lệ; đánh giá RPO/RTO và giao dịch phát sinh sau đó. Yêu cầu backup/restore được kiểm chứng độc lập trước rollout.

## Ký xác nhận
Ghi ID sự cố/thay đổi, người thao tác, reviewer, fingerprint trước/sau, UTC, lý do, hồ sơ được duyệt và kết quả. Không test ghi live. B04 phải chuyển contract thành runbook thực thi đã kiểm thử; tài liệu này không cấp quyền thực thi.

## DR-09 — Máy trạng thái và COMMIT chưa rõ kết quả
PREPARED -> MAINTENANCE -> PREFLIGHT_PASSED -> TRANSACTION_STARTED -> COMMITTED -> RUNTIME_VERIFIED -> RESUMED. Ghi ID thay đổi, người thao tác, UTC, SHA được duyệt và bằng chứng tại mỗi chuyển trạng thái. Lỗi xác định trước COMMIT => ROLLED_BACK/HOLD; kiểm tra sau COMMIT thất bại => COMMITTED_HOLD. Mất kết nối hoặc COMMIT không rõ kết quả => UNKNOWN_COMMIT/HOLD: không tự chạy lại; kết nối chỉ đọc, so fingerprint/id rule false dự kiến, tập lịch sử và delta ACL/policy chính xác với preflight và ý định triển khai đã ghi. Nếu khớp toàn bộ target, xác nhận COMMITTED sau khi reviewer duyệt; nếu khớp baseline, xác nhận rollback và xin phép chạy lại; trạng thái hỗn hợp/ngoài dự kiến => sự cố, không mở writer. Bảo đảm không writer cũ/mới nào được tiếp nhận suốt quá trình. Chỉ resume sau khi kiểm tra chỉ đọc đúng runtime và SHA ứng dụng được duyệt. B1/B3 HOLD: không đưa SQL rollback của chúng vào biến thể thực thi A+B2. Xác minh rollback chỉ khôi phục thay đổi thực tế đã ghi; nếu phục hồi grant A hoặc policy B2, giữ rule false và maintenance cho đến khi được duyệt rõ.
