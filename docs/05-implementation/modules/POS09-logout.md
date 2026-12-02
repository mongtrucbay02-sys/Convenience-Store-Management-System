# POS-09: bản sửa từ develop

> **Tài liệu lịch sử.** Nội dung ghi lại thời điểm hệ thống còn dùng MySQL (trước 24/11/2026). Từ PR #286 ứng dụng chạy PostgreSQL 17 (`docs/04-system-design/adr/ADR-003-chuyen-csdl-postgresql-supabase.md`); số liệu test, kiểu dữ liệu và câu lệnh MySQL trong tệp này không áp dụng cho bản hiện tại. *(Bổ sung 30/11/2026, F302-R03)* Ghi chú này chỉ áp dụng cho **kết quả chạy và chi tiết schema MySQL**. Yêu cầu nghiệp vụ và ca kiểm thử trong tệp vẫn có thể còn hiệu lực; muốn dùng làm bằng chứng phải chạy lại trên PostgreSQL 17. Phần nào trong tệp đã có bằng chứng PostgreSQL thì ghi rõ commit/run tại phần đó.

PR #129 dùng Session và bảng pos_cancelled_orders không còn phù hợp ERD v1. Bản này tách từ origin/develop bd4b7b5, không đưa bảng hoặc SQL rời đó sang.

Nút hủy và đăng xuất TN dùng chung HuyGioDangBan. Khóa dòng giỏ DANG_BAN, chuyển DA_HUY, lưu THU_NGAN_HUY, huy_luc, gia_tri_khi_huy trong gio_hang. Giữ chi tiết giỏ để đối soát; không cập nhật kho, điểm hoặc hóa đơn. Bỏ qua giỏ rỗng. Đăng xuất hủy giỏ và thu hồi phiên trong một transaction. Gửi lại logout của phiên đã hủy không tác động giỏ mới. AD/NK chỉ thu hồi phiên.

Không đổi cấu trúc CSDL. Develop đã có global using Xunit; không cần mang project test cũ sang.

Test: DichVuXacThucTests gồm 26 ca đạt, kiểm tra MySQL thật với hai provider, giỏ rỗng/có hàng, giá trị lưu, lý do, thời điểm, giỏ của người khác và logout lặp lại. CSDL test tạm riêng, không dùng CSDL nghiệp vụ.

Cần reviewer duyệt và CI/staging trước khi công nhận hoàn thành. Không tự merge hoặc đóng PR #129. Đề xuất đóng PR cũ với lý do đã thay bằng luồng ERD trên develop, và mở PR mới chỉ cho phần thiếu này.

Nhánh: fix/pos-09-develop. Đẩy từ terminal Visual Studio:

    git push -u origin fix/pos-09-develop

PR mới đích develop. Tiêu đề: fix(pos-09): cancel active cart atomically on cashier logout
Liên quan #36. Nhánh feature/dt-01 vẫn được giữ nguyên.
Toàn bộ test: 170 đạt, 1 lỗi có sẵn trên develop: DanhMucConcurrencyTests.TwoContexts_StaleUpdateThrowsConcurrencyException (dòng 85). Lỗi này đã tái hiện trên develop bd4b7b5 độc lập; không sửa lẫn trong POS-09. Chưa chạy staging hoặc được reviewer duyệt.
