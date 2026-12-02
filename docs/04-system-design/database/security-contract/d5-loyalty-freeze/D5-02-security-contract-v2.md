# D5-02 — Đề xuất hợp đồng bảo mật V2

Trạng thái PROPOSED (đề xuất), không phải phê duyệt phát hành. Phạm vi D5: KH-06 DISABLED/FREEZE; KH-07 CUT; KH-08 LOCKED; KH-01–05/BC-10/KM KEEP; giữ 31 bảng và toàn bộ hóa đơn, quy tắc, sổ lịch sử điểm. Thu hồi hợp lệ khi hủy/trả hóa đơn cũ vẫn được phép. DT-03/06 CUT; không mở quy trình ngoại lệ mới. Không mở lại D1–D4/D6–D7 hoặc WR-06 (phiếu nhập header/detail).

## Hồ sơ quyền và ranh giới
Vai trò ứng dụng AD/TN/NK không phải danh tính triển khai database. Chỉ máy chủ dùng smartmart_backend. Không cấp credential cho client, mở API công khai mới, dùng SECURITY DEFINER, cấp quyền diện rộng hay chạy migration/seed repair bằng runtime. Chủ thể triển khai phải được phê duyệt rõ theo project/database/danh tính và tách biệt với runtime. Ownership của postgres là quan sát thực tế, không phải mặc nhiên phê duyệt. Không đổi owner, membership, quyền schema/toàn cục hay ACL module khác.

## Core A — Thay đổi bắt buộc
- Quyền hiệu lực của bảng rule chỉ SELECT; thu hồi INSERT/UPDATE, xác nhận không có DELETE/TRUNCATE/REFERENCES/TRIGGER/MAINTAIN, grant options và quyền ghi cấp cột. Đề xuất A+B2 có điều kiện: thay policy bảng rule thành SELECT-only sau khi kiểm tra tương thích guard và người có thẩm quyền phê duyệt. Nếu không được duyệt, dừng hoặc phê duyệt rõ phương án A-only như một hợp đồng phát hành khác.
- Giữ ledger SI, khách hàng SIU, quỹ SIU, vai trò S và quyền tất cả object còn lại. Giữ trigger bảo vệ lịch sử.
- Thêm rule false tại mốc chuyển đổi (cutover) được duyệt; giữ nguyên dòng cũ và giá trị snapshot. Không có rule tương lai; chỉ chạy lại khi khớp danh tính triển khai và fingerprint rule đã ghi nhận.
- Điều kiện B02: thiếu rule/chỉ có rule tương lai => 0 điểm, tỷ lệ NULL, không TICH_DIEM; fixture lịch sử có rule bật vẫn kiểm thử được; seed bản freeze không mặc định TRUE. Audit EF default TRUE và các đường bootstrap/repair/restore, không chỉ reference SQL. Xác minh SHA ứng dụng triển khai live.

## B — Phòng vệ nhiều lớp (cần review rõ ràng)
B1 HOLD: giữ ACL sequence, chờ audit phụ thuộc. B2 CONDITIONAL ACCEPT: thay policy permissive ALL của rule thành SELECT-only sau khi xác minh tương thích guard. B3 HOLD: giữ policy ledger, chờ thiết kế bất biến loyalty/POS/DT tại #293/#266/#262 và kiểm thử rollback bằng đúng role. Không phương án B nào mặc nhiên được duyệt cùng A. Nếu B3 được duyệt sau này, phải drain writer và phối hợp cutover rule false trong cùng transaction hoặc khi maintenance vẫn được duy trì. B3 không thực thi bất biến xuyên bảng hóa đơn/ledger/số dư; thuộc thiết kế loyalty/POS/DT được phê duyệt riêng (#293/#266/#262), không phải WR-06.

## Mô hình đe dọa
Ngăn tái kích hoạt do sai cấu hình hoặc vô ý và ngăn runtime ghi trực tiếp rule; bảo toàn thu hồi hợp lệ. Runtime là máy chủ tin cậy; ACL/RLS không bảo đảm bất biến trước owner/superuser/BYPASSRLS hoặc UPDATE khách hàng tùy ý. Không tuyên bố toàn vẹn ledger hoàn toàn ở tầng database. Review đường ghi gián tiếp (view/function/schema khác), phạm vi API và quyền hiệu lực trước phát hành.

## Nghiệm thu
Bằng chứng B02, SHA code/CI được duyệt, sao lưu+khôi phục, không writer cũ hoặc mới, assertions trước/sau, kiểm thử cô lập đúng role, hồ sơ và cửa sổ triển khai được duyệt độc lập, smoke runtime chỉ đọc VerifyFull, audit tổng hợp sau cutover và ký nghiệm thu. Không đạt = STOP/HOLD. Mọi phép thử ghi chỉ thực hiện trên môi trường cô lập.

## DR-03 / DR-10 — Assertions phát hành
Yêu cầu SELECT hiệu lực không kèm grant option, mọi quyền bảng khác false (gồm MAINTAIN), không INSERT/UPDATE/REFERENCES cấp cột, không SELECT grant option cấp cột, không đường ghi gián tiếp hoặc leo thang role. Xác minh current/session identity, membership bắc cầu và quyền qua role định sẵn; dừng nếu sai lệch. Yêu cầu SHA B02 đã merge/được duyệt, CI và audit seed/bootstrap/repair/restore (gồm EF default TRUE). Cutover là timestamp UTC có hiệu lực của rule false được duyệt; không writer nào kéo dài qua ranh giới này. Ghi riêng thời điểm quan sát COMMIT, SHA/digest ứng dụng của từng instance và thời điểm mở lại writer. A+B2 không cấm mọi ghi ledger hoặc số dư ở database; ứng dụng thực thi freeze sự kiện mới. Không đánh dấu bất biến database đầy đủ là PASS khi B3 và thiết kế bất biến loyalty xuyên bảng vẫn HOLD.

## D5-RV05/RV06 — Ranh giới nghiệp vụ
Giữ hành vi thu hồi điểm hiện có theo INV05–INV07 và source develop b3159dd: giới hạn theo số dư khả dụng, snapshot gốc, lịch sử thu hồi; không sửa công thức hay tạo điểm âm. WR-06 trong #300 là guard ghi chi tiết phiếu nhập theo trạng thái cha, không phải mã bất biến loyalty. B3 giữ HOLD; nếu cần mở lại phải review riêng #293/#266/#262, QA #264. Không đóng WR-06 hoặc coi loyalty là thay thế WR-06.
