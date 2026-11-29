# Sổ truy vết bàn giao thiết kế giao diện

**Ngày đối chiếu:** 29/11/2026. **Trạng thái:** tài liệu bàn giao để review; xác nhận nhận bàn giao và nghiệm thu của thành viên **NOT VERIFIED**.

## 1. Trách nhiệm và phạm vi

[Issue #13](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13) giao **Tạ Quang Huy** gửi phần thiết kế đã làm và giải thích quyết định cho **Cao Huyền Trang**. [Quyết định hợp nhất ngày 28/11](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13#issuecomment-7226267172) chuyển phần kiểm chứng này vào [#254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254). #13 đóng với lý do `not_planned`; điều đó không chứng minh hai checkbox đã hoàn thành hoặc chuyển trách nhiệm gốc sang Trang.

Sổ này tập hợp các nguồn có thể kiểm tra và giải thích kỹ thuật hiện tại. Không ghi thay xác nhận của Huy, Trang hoặc reviewer; yêu cầu trợ lý hoàn thiện tài liệu không tạo một chữ ký nghiệm thu mang tên thành viên.

## 2. Sổ bằng chứng

| Mã | Nguồn | Điều có thể xác nhận | Giới hạn |
| --- | --- | --- | --- |
| HD-01 | [Nội dung #13](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13) | Người chịu trách nhiệm gốc và hai tiêu chí gửi thiết kế/giải thích | Hai checkbox trong nội dung chưa được đánh dấu |
| HD-02 | [Hợp nhất vào #254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/13#issuecomment-7226267172) | Huy vẫn cung cấp bằng chứng; Trang phối hợp xác nhận | Đóng việc theo dõi độc lập `not_planned` không phải PASS |
| HD-03 | [Trang gửi ZIP nâng cấp và login tại #55](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/55#issuecomment-6731044229) | Tài khoản Trang đã đăng hai attachment có tên tương ứng | Đây là Trang đăng sản phẩm, chưa chứng minh Huy bàn giao cho Trang |
| HD-04 | [Trang gửi QuickMart_UI.zip tại #55](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/55#issuecomment-6755720572) | Có attachment mang tên QuickMart_UI.zip | Đợt này không tải attachment để so byte với ZIP trong repo; chưa khẳng định hai bản giống hệt |
| HD-05 | [ZIP trong repo](QuickMart_UI.zip), [manifest](trang-ui-source-manifest.json) | Kiểm kê byte/hash của 24 file, gồm 21 SVG, hai TXT và một XLSX | Timestamp trong ZIP hoặc commit chuyển file không chứng minh tác giả từng thiết kế hay ngày được duyệt |
| HD-06 | [Đối chiếu thiết kế–source](trang-ui-design-and-source-map.md) | Giải thích khác biệt mockup, ánh xạ màn hình, component, bản in và CUT ở đúng SHA | Đây là diễn giải từ source hiện có, không phải biên bản cuộc họp cũ |
| HD-07 | [Yêu cầu nội dung báo cáo #254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254#issuecomment-7132920291) | Gộp phần viết khảo sát/bài toán; mockup là tư liệu; khảo sát phải giữ SIMULATED | Không xác nhận nghiên cứu thực địa, phê duyệt Figma hoặc nghiệm thu báo cáo |

## 3. Bộ tài liệu có thể chuyển cho reviewer

| Thành phần | Phiên bản/định danh | Vai trò trong bàn giao |
| --- | --- | --- |
| Mockup gốc | ZIP SHA-256 `98a67635e3b0117adf4b6ceaa16694805b1362062517148e809920d0034df1f0` | Tư liệu hình và ghi chú; hướng dẫn trong ZIP nói rõ là SVG import vào Figma |
| Nguồn khảo sát | Baseline `b3159dd817cd17b0a67c9f93a713def62429344a` | Finding và bài toán giả lập, SIMULATED / NOT FIELD VALIDATED |
| Mã giao diện | Source kiểm thử `f6fa3c524677673c6f40ab07519a7d0066032b83` | Component, POS, mẫu in và responsive của PR #309 |
| Bảng đối chiếu và manifest | Hai tài liệu cùng thư mục | Permalink/source hash để kiểm tra độc lập; không gán tác giả từ thao tác di chuyển tệp |
| [Chương #254](../../10-final-report/trang-khao-sat-giao-dien-254.md) và [Word](../../10-final-report/trang-khao-sat-giao-dien-254.docx) | Đóng góp cho báo cáo tổng hợp #257 | Khảo sát, bài toán, giao diện, ảnh có nguồn và các giới hạn |
| [Hồ sơ kiểm thử](../../06-testing/test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129) | Kết quả gắn source và run CI riêng | Phân biệt self-test với review, native print và thiết bị thật |
| [Phụ thuộc expiry](trang-expiry-alert-dependency.md) | PROPOSED / NOT IMPLEMENTED / NOT APPROVED; EXP NOT RUN | Đưa ra quyết định dữ liệu/backend còn thiếu để #193 có thể tiếp tục |

## 4. Giải thích kỹ thuật hiện tại

Giao diện đang chạy dùng MVC/Razor, Bootstrap và CSS Smart Mart. SVG lịch sử giúp đối chiếu nhóm thông tin và nhu cầu; màu hiện tại xanh lá/cam/kem khác hai họ SVG xanh dương và QuickMart đỏ. Sự khác nhau được ghi nhận thay vì tuyên bố pixel match hoặc Figma đã được duyệt. POS hiện có tiến trình và tiền mặt; nút Google Login, thẻ/QR hay hình dashboard trong mockup không tự làm phát sinh cam kết chức năng. Các giá trị và đường dẫn cụ thể có trong [bản đối chiếu](trang-ui-design-and-source-map.md).

Bảng rộng cuộn trong vùng có nhãn thay vì làm tràn cả trang. Mẫu K80/A4 tách điều khiển màn hình khỏi chứng từ in. Quyền menu phải đi cùng authorization phía server. UI KH-08/DT-03/DT-06 đã được ẩn theo phần sửa frontend, còn khóa endpoint của #305/#307 phải được tích hợp và kiểm thử trên SHA mới. Cảnh báo tồn thấp không chứng minh đã có quản lý HSD/lô hàng. Đây là các giải thích từ source được dẫn, chưa có căn cứ để quy mọi quyết định này cho một cá nhân hoặc cuộc họp lịch sử.

## 5. Các xác nhận còn thiếu

| Tiêu chí | Người có trách nhiệm theo issue | Bằng chứng cần thêm | Trạng thái |
| --- | --- | --- | --- |
| Xác định bộ thiết kế Huy đã chuyển | Huy | Link/file/trao đổi xác định phiên bản và phạm vi đã gửi | NOT VERIFIED |
| Giải thích các quyết định thiết kế ban đầu | Huy | Lời giải thích có nguồn; chỗ còn áp dụng và chỗ đã thay đổi | Giải thích kỹ thuật hiện tại đã có; bàn giao lịch sử NOT VERIFIED |
| Nhận đủ tài liệu | Trang | Xác nhận bằng tài khoản Trang hoặc biên bản có căn cứ | NOT VERIFIED |
| Review shared UI và responsive #69/#193 | Yến + Trung | Review đúng source và các phần còn thiếu của #193 | PENDING |
| Review POS và mẫu in #112/#114 | Yến + Hoài | Review mockup/source, bản in và thử thiết bị phù hợp | PENDING |
| Review chương #254 | Yến + Thăng | Hai review của báo cáo và việc ghép vào #257 | PENDING |

Khi có bằng chứng mới, bổ sung ngày, link, người xác nhận và phạm vi. Không đổi trạng thái lịch sử thành “đã nghiệm thu” chỉ vì đã có báo cáo, ảnh hoặc CI thành công. Sổ này không gửi thông báo, yêu cầu review hay xác nhận thay người có trách nhiệm.
