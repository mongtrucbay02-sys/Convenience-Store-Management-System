# Loyalty FREEZE — F305-02 follow-up cục bộ

> **Snapshot lịch sử.** Bàn giao hiện hành theo HEAD 42bb543/base 86b1180 và CI 979/979 tại [báo cáo ngày 02/12](2026-12-02-pr305-final-handoff.md). Giữ nguyên số liệu/provenance cũ bên dưới; không coi 895/901/local 946 là CI của HEAD mới. Hồ sơ bổ sung đang cục bộ, không phải approval/rollout.

Ngày 29/11/2026. Refs #266, #257, #293, #305.
Nhánh `fix/bc-kh-km-scope-locks-20261128`. Nội dung follow-up 895 test của báo cáo này đã publish trong HEAD `8284f5450a38454cb6202f9b2a5d2f6c0ead447c`, merge snapshot `be2237f9ec30daf45da1602a9bccb44fca45724a`; CI 46178151033/artifact 15276363538 cũng xác nhận 895/895. Các câu mô tả thao tác cục bộ và JSON trước push là snapshot lịch sử của thời điểm chạy, không phải trạng thái publish hiện tại. Xem [re-review additions](2026-11-29-pr305-rereview-closure.md) cho thay đổi mới sau 8284f54; không ghi Supabase hoặc tự push trong lượt đó.

## Đã sửa / chuẩn bị

- KH-08: giữ khóa controller/service/helper; bỏ form cộng/trừ điểm khỏi KH-05, hiển thị thông báo tạm khóa. Test HTTP dùng session thật AD/TN kiểm tra History vẫn trả 200 và không có action/field điều chỉnh.
- KH-05/BC-10 vẫn KEEP. BC-10 tiếp tục đọc event điểm cũ, không xóa `DIEU_CHINH` lịch sử.
- KH-07 CUT: không thêm UI/API writer cấu hình. [Scope Markdown](../../03-requirements/loyalty-freeze-scope-20261129.md) chuẩn bị cho Thăng đồng bộ Word/MoSCoW.
- [D5 bổ sung](../../04-system-design/database/security-contract/loyalty-freeze-d5-20261129.md): ứng viên rule SELECT-only sau khi tắt điểm và xác minh seed/repair; giữ SI ledger và quyền khách/quỹ cần thiết. Không sửa ma trận/evidence lịch sử của #300, không thay ACL/RLS.
- [Runbook KH-06](../../07-deployment/loyalty-freeze-rollout-20261129.md): preflight, drain writer, rule tương lai, append false, kiểm chứng và rollback append-only. SQL template được đọc nguyên văn từ Markdown để test trên PG17 tạm; không chạy trên Supabase.
- Production checkout giữ nguyên thuật toán chọn rule. Không hardcode tắt điểm hoặc tạo schema/migration mới. Khuyến mãi không đổi.

## Kiểm thử

Release build: **0 lỗi, 0 cảnh báo**. Full suite PostgreSQL 17 tạm: **895 PASS, 0 FAIL, 0 SKIP**, thời gian **5m37s**. Hai cluster đã dừng sau khi chạy.

Các ca mới:

1. Checkout sau rule false: 0 điểm, rate NULL, không TICH_DIEM; số dư/ledger cũ giữ nguyên. Hủy hóa đơn mới không thu hồi giả; BC-10 vẫn đọc được lịch sử.
2. Trả hóa đơn mới không cộng điểm: không phát sinh ledger thu hồi, nhập lại tồn vẫn đúng.
3. Hủy/trả hóa đơn cũ sau freeze: giữ snapshot điểm/tỷ lệ cũ, thu hồi đúng, không lặp/âm.
4. Rule bật tương lai chưa hiệu lực không thắng rule false hiện tại; đây vẫn là rủi ro bật lại về sau, rollout phải dừng để review.
5. SQL template append false đúng một lần, chạy lại không tạo bản trùng, giữ rule cũ và 31 bảng; có rule tương lai thì fail và rollback, không append.

Evidence cục bộ: `C:\Users\Admin\Documents\Codex\2026-11-02\ng-i-ph-tr-ch-5\outputs\loyalty-freeze-20261129\`.
TRX: `isolated-20261129-014147/full-regression.trx`. Cả 7 case mới của `LoyaltyDisabled_*`/`LoyaltyRolloutTemplate_*` đều Passed; chúng thuộc tổng 895, không cộng thêm lần nữa.
TRX SHA256: `b74d987206b3e4d774b280e83727fd227cb9023d8ece607198089b559a5e5112`.
Evidence tóm tắt và bản sao metadata live không chứa credential: [verification.json](../evidence/2026-11-29/loyalty-freeze/verification.json).
Kết quả 888/888 và live SELECT-only ở báo cáo trước là snapshot cũ, không được gắn làm kết quả suite mới này.

## Chưa được coi là hoàn thành triển khai

**KH-06 trên Supabase chưa tắt trong lượt này.** Snapshot live trước cho thấy rule bật; không chạy write probe, seed hay reset để làm evidence. #257 xác nhận scope nhưng nêu rõ chưa phê duyệt live; #304 backup baseline/reference không chứng minh phục hồi đầy đủ demo/ACL/runtime role. Yến/Trung cần chốt rollout/window và backup/restore trước khi owner append rule false. Không hạ TLS hoặc dùng runtime profile để vượt gate.

Đã đọc lại live lúc **01:46:45 ngày 29/11/2026 (UTC+7)**, exact `smartmart_backend`, VerifyFull, READ ONLY, rollback, writes=0: rule id=1 vẫn `enabled=true`, 10.000đ/điểm, không rule tương lai. Metadata SHA256 `7dd4715337e595f4db75f65a7b90394161a0305b94e9e985e777cfff5161310e`. Không thay quyền hoặc dữ liệu trong lần kiểm tra này.

D5 chưa áp, Word/SRS chính thức và review độc lập còn chờ. Không đóng #266/#293; KH-06/KH-07 vẫn là release gate riêng, không tự yêu cầu PR #305 nhận toàn bộ công việc này.
