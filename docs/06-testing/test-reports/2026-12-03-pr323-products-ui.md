# PR #323 — Hoàn thiện giao diện Sản phẩm (03/12/2026)

## Phạm vi

- Base cục bộ: `bff8092532cca50e0101221c6548aa6fd9a27b10` + thay đổi chưa commit. Không coi SHA base là SHA của bản sửa mới.
- Chỉ sửa Razor/CSS và hợp đồng kiểm thử UI. Giữ controller/service, giá trị POST/query, antiforgery, phân quyền và CSDL.
- Bỏ khung ValidationSummary rỗng trên form Sản phẩm; lỗi thật vẫn hiển thị.
- Bộ lọc theo cột, chọn danh mục theo tên; giữ ID/lựa chọn khi báo lỗi hoặc ID nằm ngoài 100 danh mục được controller cung cấp.
- Nhãn sắp xếp/trạng thái tiếng Việt và tiền theo vi-VN. CSS giới hạn ở form/bộ lọc Sản phẩm.

## Kiểm chứng cục bộ

- Build solution Release: 0 lỗi, 1 cảnh báo xUnit2031 có sẵn.
- Trình duyệt Edge qua Playwright, viewport 1366x900, PostgreSQL 17 localhost: 127 quan sát/kiểm tra; không phải 127 unit test. Không có JavaScript page error; TN vào Dashboard nhận 403 đúng quyền.
- Assertion bộ lọc danh mục trả đúng hai sản phẩm, giữ lựa chọn sau AJAX; trạng thái/tiền được định dạng; chiều cao bộ lọc khoảng 251 px.
- GET thêm/sửa không có khung đỏ; POST tên rỗng bị server từ chối, hiển thị lỗi và giữ danh mục; không ghi dữ liệu sản phẩm trong ca này.
- Hồi quy menu, form phiếu nhập, xuất Excel tồn kho, thanh toán tiền mặt tới hóa đơn, nút in (1 lời gọi) và PDF có dữ liệu, đăng xuất AD/TN.
- Bộ HTTP Sản phẩm: 66/66 PASS, 0 FAIL, 0 SKIP; xem kết quả và SHA-256 trong `docs/06-testing/evidence/2026-12-03/pr323-products-ui/verification.json`.
- `git -c core.whitespace=cr-at-eol diff --check` sạch.

## Evidence và giới hạn

- Hash các file source, counters/checksum TRX và assertion trình duyệt: thư mục evidence cùng tên.
- Harness và ảnh tại thư mục local `outputs/ui-audit-20261203/fixed/`, ngoài Git. Dữ liệu thanh toán chỉ phát sinh ở PostgreSQL localhost.
- Lượt testhost trong sandbox không chạy được (0 test). Lượt chạy HTTP đầu ngoài sandbox phát hiện 3 assertion còn đòi datalist cũ; cập nhật thành selector danh mục, kiểm tra selected/tiền/nhãn và chạy lại. Không bỏ các assertion nghiệp vụ, XSS hoặc phân quyền.
- Chưa commit/push; CI 1014/1014 và Browser 2/2 của bff8092 là lịch sử, không thay CI của bản sửa mới. Chưa chạy lại toàn bộ suite.
- Chưa nghiệm thu máy in K80 vật lý, Supabase live, staging hoặc mọi thao tác ghi/xóa/duyệt. Không thay ACL/RLS/schema.
