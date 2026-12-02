# Runbook KH-06 DISABLE — chờ owner review, chưa chạy live

> **EXPERIMENTAL / B04 HOLD — KHÔNG DÙNG SQL TEMPLATE NÀY TRỰC TIẾP TRÊN LIVE.**
> Bản SQL dưới đây được giữ làm evidence thử nghiệm PG17 của PR #305, không phải executable rollout được duyệt.
> Cần hợp nhất manifest/fingerprint (id, rate, enabled, cutover, approved identity), phát hiện drift và xử lý unknown COMMIT theo D5-B04 trước khi sử dụng.
> Nhánh rerun khi thấy effective FALSE chưa đủ xác minh đó là rule/cutover đã được duyệt; không coi test idempotency hiện tại là PASS cho B04.
>
> Hợp đồng tham chiếu: [D5 V2 #306 tại 887736d](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/887736dfa49a9c552dcb3257c6477a619abbf806/docs/04-system-design/database/security-contract/d5-loyalty-freeze/D5-02-security-contract-v2.md).
> Core A + B2 là đề xuất có điều kiện; B1/B3 HOLD. PR #305 không phê duyệt ACL/RLS, DDL, rollout hoặc phát hành.

Refs #257, #293, F305-02. Scope: append một rule false có hiệu lực, giữ các rule cũ và 31 bảng. Không migration schema, không ACL/RLS trong thủ tục này. Yến phụ trách triển khai; Trung duyệt window/phương án, Hoài đối chiếu POS/DT, Huy kiểm chứng, Thăng đồng bộ SRS. Không tự mở rộng PR #305 thành toàn bộ release.

## Điều kiện bắt buộc trước thao tác

- Có phê duyệt rollout cụ thể; quyết định scope không tự cấp quyền triển khai live.
- Backup có checksum, restore PG17 cô lập, đủ dữ liệu demo/ownership/ACL/runtime role và reviewer evidence. Báo cáo baseline/reference-only không đáp ứng thay thế.
- Đóng nhận checkout/ghi trên **mọi instance**, drain các transaction đang chạy và pool. Không chỉ khóa bảng rule: checkout dùng snapshot/transaction time nên đơn bắt đầu trước cutover có thể vẫn lấy rule cũ. Xác nhận không còn writer trước khi chụp preflight/cutover.
- Dùng deploy profile được duyệt, không runtime `smartmart_backend`. Ghi chính xác **cả current_user và session_user** được duyệt vào manifest rollout, thay hai placeholder trong SQL bằng hai tên đó; không mặc định mọi role khác backend đều được phép. Placeholder chưa điền hoặc một trong hai identity không khớp phải fail trước INSERT. Kiểm tra đúng project/schema, quyền INSERT rule và tổng 31 bảng. Không tạo role hay đổi mật khẩu để vượt quyền.
- Ghi snapshot rule hiện tại (id, rate, enabled, effective timestamp), tất cả rule tương lai, số hóa đơn/ledger và đầu mốc. Nếu có rule tương lai: **STOP**, yêu cầu owner xử lý qua quyết định riêng; không xóa hoặc sửa tự động.
- Hiện đã audit thấy id=1/rate=10000/true và không có rule tương lai, nhưng phải kiểm lại ngay trước rollout.

## SQL tham khảo cho owner review — NOT EXECUTED ON LIVE

Đoạn sau là evidence thiết kế thử nghiệm, không phải EF migration hay lệnh đã được áp. Chỉ chạy trên PostgreSQL cô lập. Không được chuyển thẳng sang live dù đã điền identity/id/rate: B04 còn thiếu fingerprint/cutover được duyệt và xử lý unknown COMMIT. SQL thất bại thì ROLLBACK, không tiếp tục COMMIT và không cấp quyền rộng để chạy lại.

```sql
BEGIN;
SET LOCAL lock_timeout = '3s';
SET LOCAL statement_timeout = '15s';
LOCK TABLE smartmart.quy_tac_tich_diem IN SHARE ROW EXCLUSIVE MODE;
DO $freeze$
DECLARE
    v_expected_id bigint := 1;       -- replace with approved preflight
    v_expected_rate bigint := 10000; -- replace with approved preflight
    v_approved_current_user name := '__APPROVED_DEPLOYMENT_ROLE__';
    v_approved_session_user name := '__APPROVED_DEPLOYMENT_LOGIN__';
    v_rule smartmart.quy_tac_tich_diem%ROWTYPE;
BEGIN
    IF starts_with(v_approved_current_user::text, '__APPROVED_')
       OR starts_with(v_approved_session_user::text, '__APPROVED_')
       OR current_user <> v_approved_current_user OR session_user <> v_approved_session_user
       OR current_user = 'smartmart_backend' OR session_user = 'smartmart_backend' THEN
        RAISE EXCEPTION 'Exact approved deployment identity required';
    END IF;
    IF EXISTS (SELECT 1 FROM smartmart.quy_tac_tich_diem WHERE hieu_luc_tu > NOW()) THEN
        RAISE EXCEPTION 'Future point rules require separate review';
    END IF;
    SELECT * INTO v_rule FROM smartmart.quy_tac_tich_diem
    WHERE hieu_luc_tu <= NOW() ORDER BY hieu_luc_tu DESC, id DESC LIMIT 1;
    IF NOT FOUND THEN RAISE EXCEPTION 'Missing effective point rule'; END IF;
    IF v_rule.dang_bat = FALSE THEN RETURN; END IF; -- do not append duplicates
    IF v_rule.id <> v_expected_id OR v_rule.so_tien_mot_diem <> v_expected_rate THEN
        RAISE EXCEPTION 'Effective rule drift; repeat approved preflight';
    END IF;
    INSERT INTO smartmart.quy_tac_tich_diem(so_tien_mot_diem,dang_bat,hieu_luc_tu)
    VALUES(v_rule.so_tien_mot_diem,FALSE,transaction_timestamp());
END;
$freeze$;
DO $verify$
DECLARE
    v_enabled boolean;
BEGIN
    SELECT dang_bat INTO v_enabled FROM smartmart.quy_tac_tich_diem
    WHERE hieu_luc_tu <= NOW() ORDER BY hieu_luc_tu DESC,id DESC LIMIT 1;
    IF NOT FOUND OR v_enabled IS DISTINCT FROM FALSE THEN
        RAISE EXCEPTION 'Freeze postcondition failed; no COMMIT permitted';
    END IF;
    IF EXISTS (SELECT 1 FROM smartmart.quy_tac_tich_diem WHERE hieu_luc_tu > NOW()) THEN
        RAISE EXCEPTION 'Future rule detected before COMMIT';
    END IF;
END;
$verify$;
SELECT id,so_tien_mot_diem,dang_bat,hieu_luc_tu
FROM smartmart.quy_tac_tich_diem WHERE hieu_luc_tu <= NOW()
ORDER BY hieu_luc_tu DESC,id DESC LIMIT 1;
-- Postcondition above aborts automatically; record the selected id/cutover for audit.
COMMIT;
```

Chọn transaction timestamp để rule đã hiệu lực trong giao tác xác minh; không dùng clock_timestamp() vượt NOW() của chính giao tác. Id descending giải quyết tie thời gian. Không gọi setval, không sửa/xóa rule cũ, không sửa hóa đơn/khách/ledger.
Không bỏ `$verify$` hoặc chạy COMMIT riêng sau lỗi. Hai assertion tự động phải hoàn tất trong cùng transaction; nếu guard/trigger làm rule false không có hiệu lực, transaction phải rollback toàn bộ. Manifest phê duyệt hai identity là điều kiện ngoài SQL; người có quyền sửa script không được tự điền role tùy ý để thay approval.

## Sau commit

- Xác minh lại bằng exact runtime role trong READ ONLY: effective rule false, không rule tương lai, 31 bảng, ledger append-only và quyền cần cho thu hồi còn nguyên. Restart/drain pool theo kế hoạch rồi mở writer sau khi code/UI tương thích.
- Không dùng test ghi trên Supabase. Xác nhận hóa đơn mới của hoạt động thực tế được duyệt bằng SELECT/audit: `diem_cong=0`, `so_tien_mot_diem IS NULL`, không TICH_DIEM; không yêu cầu tạo đơn giả trên live để làm evidence.
- Huy chạy business regression bằng quyền runtime tương đương trên clone cô lập. D5 thu hẹp quyền là thay đổi riêng, chỉ sau seed/repair audit và review.

## Rollback

Trước commit: ROLLBACK. Sau commit: maintenance/drain lại và xin duyệt phương án khôi phục; nếu được phép bật lại thì **append** rule từ snapshot cũ với hiệu lực mới, không xóa rule false. Không reset/khôi phục điểm bằng UPDATE, không cộng bù hóa đơn sau freeze và không sửa hóa đơn cũ. Khôi phục database từ backup là phương án sự cố riêng, phải đánh giá RPO/RTO/dữ liệu phát sinh. Không tự dùng EF Down hoặc restore production.

## Trạng thái bản chuẩn bị

Đã có backend KH-08, frontend ẩn form và test isolated cho rule false. SQL block nguyên văn ở trên đã được test trên PG17 tạm: append đúng một lần, không sửa rule cũ/31 bảng; có rule tương lai thì fail/rollback. Đó không phải chạy deployment lên Supabase. Chưa áp live, chưa đổi ACL/RLS, chưa nghiệm thu release. Giữ #266/#293 mở.
