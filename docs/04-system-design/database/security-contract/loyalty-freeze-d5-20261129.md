# D5 bổ sung — Loyalty FREEZE, KH-07 CUT

> Hồ sơ này là đề xuất lịch sử của #305. Thiết kế để review hiện tại:
> [D5 V2 #306 tại 887736d](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/887736dfa49a9c552dcb3257c6477a619abbf806/docs/04-system-design/database/security-contract/d5-loyalty-freeze/D5-02-security-contract-v2.md).
> Core A + B2 có điều kiện, B1/B3 HOLD; Approved SHA còn chờ con người xác nhận.
> Không dùng tài liệu hoặc test #305 làm phê duyệt ACL/RLS/rollout; xem [bàn giao B02](../../../06-testing/test-reports/2026-11-29-pr305-b02-remediation.md).

Status: **PROPOSED / NOT APPLIED**. Refs #257, #293, #300, #305.
Scope được Trung xác nhận tại [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898); không suy diễn xác nhận scope là approval ACL, migration, backup hoặc rollout live.

Tài liệu này bổ sung quyết định mới, không thay evidence AS-IS/B01/B02 hoặc ma trận lịch sử đã merge ở #300. Các mục D1–D4/D6–D7 và WR-06 không được duyệt gián tiếp bởi D5 này.

| Bảng | Snapshot runtime đã quan sát | Ứng viên D5 sau rollout/review | Điều kiện |
|---|---|---|---|
| `quy_tac_tich_diem` | SIU | S | KH-07 CUT; không có writer cấu hình trong app; owner đã append rule false, xử lý quy tắc tương lai và xác minh seed/repair riêng. Chưa REVOKE I/U. |
| `lich_su_diem` | SI | SI | Phải giữ INSERT cho thu hồi hợp lệ của hóa đơn cũ; append-only, không UPDATE/DELETE. KH-08 bị chặn trong app/helper. |
| `khach_hang` | SIU | Giữ AS-IS trong D5 | Giữ cập nhật số dư do thu hồi và quản lý khách. DELETE có điều kiện thuộc D2, không cấp/thu hồi ở đây. |
| `quy_tien_mat` | SIU | Giữ AS-IS trong D5 | Chưa loại bỏ I khi seed/repair chưa được xác minh; không liên quan tắt điểm. |
| `vai_tro` | S | S | Không mở UPDATE để sửa lỗi khóa. |

S/I/U/D là quyền table. Bảng trên chỉ nêu delta D5, không phải ma trận 31 bảng mới và không cho phép áp các quyền D ứng viên ở D1/D2/D3. Giữ đủ 31 bảng, bảng lịch sử/khóa ngoại và owner/schema hiện có.

## Ranh giới bảo vệ

- KH-08 bị chặn ở controller, CustomerService và CustomerPoints cho loại `DIEU_CHINH`. Không nhầm guard ứng dụng với policy cấm mọi lệnh INSERT trực tiếp của DB client.
- Role runtime cần đọc rule false; công cụ triển khai dùng profile owner tách biệt để append rule. Không đưa credential deploy vào runtime, không chạy bootstrap/migration từ ứng dụng.
- KH-07 không có UI/API writer trong baseline đã audit; CUT nghĩa là không thêm writer, không xóa table/entity/seed/history.
- RLS/grants/functions/sequences/default privileges phải được audit lại ở thời điểm áp D5. Snapshot live cũ không thay preflight mới.
- D5 chưa có migration/GRANT/REVOKE thực thi trong bản sửa này. Nếu được duyệt, Yến cung cấp delta chỉ cho allowlist liên quan, exact-role regression và rollback về snapshot trước đó, không quay về CRUD rộng.

## Gate nghiệm thu

1. SRS/Word cập nhật theo scope; Hoài xác nhận snapshot cũ và mới, Trang review UI, Huy đối chiếu test/evidence.
2. Test isolated: checkout mới 0 điểm/rate NULL/no TICH_DIEM; hủy/trả mới không thu hồi giả; hủy/trả cũ vẫn thu hồi đúng một lần và không âm; BC-10/KH-05 và KM không đổi.
3. Backup/restore đầy đủ dữ liệu demo và ownership/ACL/runtime role phải có evidence; baseline/reference-only của #304 chưa thay được điều kiện này.
4. Approve cutover/window và D5 cụ thể; drain writer, re-audit effective/future rules, append false, verify/read-only smoke. Áp quyền sau khi code/rule và seed/repair đã tương thích.
5. Không test ghi trên Supabase dùng chung. Giữ #266/#293 mở đến khi đủ nghiệm thu.

Runbook: [rollout loyalty freeze](../../../07-deployment/loyalty-freeze-rollout-20261129.md). Các kiểm thử mới chứng minh hành vi khi rule false tồn tại trên PG17 tạm; không tuyên bố rule đã tắt live.
