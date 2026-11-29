# D5-07 — Hồ sơ quyết định kiến trúc (ADR)

Mã quyết định D5-V2-ADR-01. Trạng thái: PROPOSED / CONDITIONAL DESIGN ACCEPTANCE / HUMAN APPROVAL PENDING / NOT APPLIED (đề xuất, chấp nhận thiết kế có điều kiện, chờ người có thẩm quyền duyệt, chưa áp dụng). Commit thiết kế đã review: 178ad27123e6cfd3ebe2522b1b0e6bff5dce05c4. Liên quan #293 #257 #266 #305. Chỉ thay thế phần tích điểm của D5 trước đó sau phê duyệt chính thức; giữ bằng chứng lịch sử #300 và mọi quyết định không liên quan. SHA phê duyệt: PENDING (không tự phê duyệt). Tác giả: Yến; reviewer độc lập đề xuất: Trung (design/merge), Thăng (SRS), Hoài (POS/DT), Huy (QA), Trang (UI khi cần). Chờ xác nhận thực tế đúng HEAD cuối.

| Phương án | Đề xuất | Điều kiện |
|---|---|---|
| A | ACCEPT thiết kế; rule SELECT-only | Assertions quyền hiệu lực và đường ghi gián tiếp |
| B1 | HOLD; giữ ACL sequence | Audit phụ thuộc và phê duyệt riêng |
| B2 | CONDITIONAL ACCEPT; RLS SELECT-only cho rule | Tương thích guard/hồ sơ runtime và test cô lập |
| B3 | HOLD; giữ RLS ledger hiện tại | Phạm vi loyalty/POS/DT #293/#266/#262, bất biến xuyên bảng và test rollback |

Chỉ đề xuất A+B2. Không thay B1/B3 trong target thực thi B04. Nếu B2 không đạt, dừng hoặc phê duyệt rõ A-only; không tự fallback. Kỳ vọng 31 bảng/3 view/20 sequence/3 function/31 policy/17 trigger; cần diff khớp allowlist chính xác.

## Xử lý findings
| Finding | Mức độ | Xử lý trong thiết kế | Điều kiện còn lại |
|---|---|---|---|
| DR-01 | Trung bình | Tách direct/effective ACL trong CSV; NOT_VERIFIED | B04 thu thập ACL hiệu lực mới |
| DR-02 | Trung bình | Bổ sung MAINTAIN PG17 | Assertions B04/B05 |
| DR-03 | Cao | Yêu cầu quyền hiệu lực/gián tiếp/grant option | Kiểm chứng B04/B05 |
| DR-04 | Trung bình | B1 HOLD | Audit phụ thuộc, duyệt riêng |
| DR-05 | Trung bình | B2 có điều kiện, yêu cầu hồ sơ guard | Audit/cập nhật code và test |
| DR-06 | Cao | B3 HOLD; nêu rõ giới hạn | Thiết kế loyalty xuyên bảng riêng; WR-06 phiếu nhập độc lập |
| DR-07 | Cao | Tiêu chí test transaction B3 | Test cô lập nếu triển khai B3 |
| DR-08 | Trung bình | Đặc tả fingerprint chuẩn hóa | Hiện thực/kiểm chứng B04 |
| DR-09 | Trung bình | Máy trạng thái/xử lý COMMIT chưa rõ | Test lỗi B04/B05 |
| DR-10 | Cao | B02 là phụ thuộc chặn phát hành | SHA/CI/seed evidence backend |
| DR-11 | Trung bình | ADR này | Người có thẩm quyền duyệt và SHA được duyệt |

Sửa tài liệu không đồng nghĩa đóng findings kỹ thuật chưa kiểm chứng. Không migration, rollout, phê duyệt hoặc ghi live. B03.8 cần reviewer thực tế chấp nhận đúng SHA cuối và ghi nhận quyết định. Chỉ triển khai B04 trên môi trường cô lập đến khi đạt điều kiện phát hành. AI hỗ trợ soạn/review không thay thế review độc lập của con người; ghi nhật ký theo quy định repository.

## D5-B03.9 — Review remediation (29/11/2026)
| Finding | Xử lý tài liệu | Trạng thái còn lại |
|---|---|---|
| RV01 | Đồng bộ develop b3159dd tại 467f0d0, giữ baseline lịch sử | Review diff/CI HEAD cuối |
| RV02 | README phân biệt #305 snapshot cũ và HEAD 05a38051 | B02 evidence vẫn PENDING |
| RV05 | INV05–07 nêu rõ giới hạn số dư, snapshot, điểm thiếu và test | Owner xác nhận nghiệp vụ, retest NOT RUN |
| RV06 | Tách WR-06 phiếu nhập khỏi thiết kế bất biến loyalty xuyên bảng | B3 HOLD; không đóng WR-06 |
| RV07 | Tách tác giả/reviewer, yêu cầu phê duyệt SHA cuối | HUMAN APPROVAL PENDING |

Design approval: A+B2 có điều kiện, B1/B3 HOLD, chờ người có thẩm quyền. Merge gate: review độc lập và CI tại HEAD hiện hành; không cần rollout live để merge hồ sơ thiết kế. Release gate: HOLD cho tới B02/B04–B08, exact-role tests, backup/restore, phê duyệt triển khai và evidence. Không ghi Approved SHA trước khi có review thực tế. B03.9 chỉ sửa tài liệu, không triển khai ACL/RLS hay migration.
