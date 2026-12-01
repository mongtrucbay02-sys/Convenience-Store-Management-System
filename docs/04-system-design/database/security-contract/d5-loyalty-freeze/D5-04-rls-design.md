# D5-04 — Các phương án thiết kế ACL/RLS

Chỉ là ví dụ thiết kế, không phải migration có thể triển khai. PostgreSQL 17 kết hợp policy permissive bằng OR, restrictive bằng AND; restrictive cần có permissive phù hợp. Các ngoại lệ owner/superuser/BYPASSRLS vẫn tồn tại. RLS không cấp ACL.

## A — ACL cốt lõi (bắt buộc; chấp nhận thiết kế, chờ thực thi)
```sql
REVOKE INSERT, UPDATE ON TABLE smartmart.quy_tac_tich_diem FROM smartmart_backend;
```
Assert SELECT true; INSERT/UPDATE/DELETE/TRUNCATE/REFERENCES/TRIGGER/MAINTAIN false; không INSERT/UPDATE/REFERENCES cấp cột hay grant options, không đường ghi gián tiếp. Dừng nếu quyền kế thừa/PUBLIC/cấp cột hoặc ownership sai lệch; không tự động thu hồi quyền ngoài phạm vi. Giữ SELECT rule và truy cập ledger/lịch sử.

## B1 — HOLD (chỉ tham khảo; không thuộc rollout mục tiêu)
```sql
REVOKE USAGE ON SEQUENCE smartmart.quy_tac_tich_diem_id_seq FROM smartmart_backend;
```
Giữ SELECT; UPDATE false; nextval cần USAGE hoặc UPDATE. Xác minh không có phụ thuộc ứng dụng/seed, quyền UPDATE hiệu lực hoặc grant options. Owner vẫn có thể thêm rule. Không thao túng giá trị sequence; cho phép khoảng trống sequence sau rollback.

## B2 — CONDITIONAL ACCEPT (mục tiêu đề xuất)
Trong cùng transaction, xác minh chính xác định nghĩa policy cũ, sau đó:
```sql
DROP POLICY smartmart_backend_trusted_server ON smartmart.quy_tac_tich_diem;
CREATE POLICY smartmart_backend_read_only ON smartmart.quy_tac_tich_diem
FOR SELECT TO smartmart_backend USING (CURRENT_USER = 'smartmart_backend');
```
Không tắt RLS. Giữ policy ở bảng khác. Assert số lượng/định nghĩa/role/command của policy và SELECT thực tế bằng runtime.

## B3 — HOLD (chỉ tham khảo; không thuộc rollout mục tiêu)
```sql
CREATE POLICY smartmart_loyalty_freeze_insert ON smartmart.lich_su_diem
AS RESTRICTIVE FOR INSERT TO smartmart_backend
WITH CHECK (loai IN ('THU_HOI_HUY_HOA_DON','THU_HOI_TRA_HANG') AND so_diem < 0);
```
Giữ policy permissive trusted-server hiện hữu; không ảnh hưởng SELECT lịch sử; không cấp UPDATE/DELETE. Từ chối thu hồi dương, TICH_DIEM và DIEU_CHINH; giữ thu hồi âm hợp lệ. Dùng FK/constraint hợp lệ trong test để chứng minh từ chối do RLS thay vì lỗi khác. Nếu helper cập nhật số dư trước, INSERT ledger bị từ chối phải rollback cùng transaction. Policy không kiểm tra chủ sở hữu hóa đơn, điều kiện đủ, replay hay đối soát số dư; không tuyên bố bảo vệ trước role đặc quyền. Giữ nguyên 17 trigger.

## Điều kiện catalog và tương thích
Core A: 31 bảng, 3 view, 20 sequence, 3 function, 17 trigger, 31 policy. B2 không đổi số policy; B3 thêm 1 (tổng 32). Cả 31 bảng bật RLS. Kiểm tra chính xác tên/định nghĩa, không chỉ số lượng. Xác minh đăng nhập runtime thật, không leo thang role, không grant options, không cấp quyền ngoài ý muốn cho anon/authenticated/PUBLIC, quyền truy cập view/function; không mở API mới. Không đổi quyền module khác. Mọi test ghi âm tính chỉ trên PG17 có thể hủy bỏ.

## DR-03 / DR-05 — Tương thích guard và kiểm chứng
B04 phải assert quyền hiệu lực và grant options cấp bảng/cột/schema/sequence, leo thang role qua membership bắc cầu/SET ROLE và role định sẵn, đường ghi gián tiếp có thể gọi và ACL PUBLIC/mặc định. Không thu hồi quyền ngoài phạm vi. Kiểm tra tools/SupabaseSmoke/SmokeRoleGuard.cs, SmokeRunner.cs, contract tại tests/ConvenienceStore.Web.Tests/PostgreSql/supabase-schema-contract.json và SupabaseRuntimeRoleIntegrationTests.cs. Cập nhật ACL rule kỳ vọng và tên/command/role/predicate policy trong PR code phối hợp; bảo toàn 30 policy còn lại, xác minh policy ALL cũ không còn. Guard phải phân biệt hồ sơ trước/sau cutover đã duyệt; không làm yếu guard hoặc phá smoke live trước cutover. Chưa xác minh tương thích thực tế. Test quyền cấp ngoài dự kiến, policy sai, thiếu policy và target đúng trên bản sao cô lập. B1 cần audit nextval/currval/setval và phụ thuộc identity/seed; B3 cần test thu hồi âm hợp lệ, trả một phần, retry, rollback số dư và mô hình đe dọa xuyên bảng loyalty/POS/DT tại #293/#266/#262 (không phải WR-06 phiếu nhập). Thu hồi dương có thể đã vi phạm CHECK hiện tại; không quy kết nhầm lỗi đó cho RLS.

B3 giữ HOLD; tiêu chí tương thích không thay đổi. WR-06 là guard header/detail phiếu nhập độc lập; không lấy kết quả kiểm thử WR-06 để nghiệm thu ledger loyalty.
