# Phụ thuộc dữ liệu cho cảnh báo hết hạn — #193

**PROPOSED / NOT IMPLEMENTED / NOT APPROVED** · 29/11/2026.

Tài liệu đề xuất phần bàn giao giữa UI và chủ sở hữu dữ liệu/backend. Chưa có thay đổi schema, API, nghiệp vụ hay xác nhận nghiệm thu cảnh báo hết hạn. Mốc khảo sát source: `f6fa3c524677673c6f40ab07519a7d0066032b83`; `develop` tại thời điểm kiểm tra là `b3159dd817cd17b0a67c9f93a713def62429344a`.

## 1. Khoảng thiếu đã xác minh

[#193](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/193) yêu cầu cảnh báo tồn thấp/hết hạn dùng được ở 360 px. Source hiện tại chỉ có cảnh báo theo **ngưỡng tồn > 0 và số lượng tồn ≤ ngưỡng tồn**: `StockOverviewController.Alerts` trả `StockAlertRow`, và view ghi “Cảnh báo tồn kho thấp”. `TonKho`, `SanPham`, `CtPhieuNhap` chưa lưu lô hoặc ngày hết hạn. Vì vậy kết quả kiểm thử tồn thấp của PR #309 chưa đáp ứng phần hết hạn. [S1–S4]

Theo `CONTRIBUTING.md` §4.1, thay đổi cấu trúc CSDL/entity/migration thuộc trách nhiệm Yến và quy trình duyệt thay đổi yêu cầu. Đây là phụ thuộc mới được ghi nhận từ source; không tự coi dòng “không phụ thuộc task khác” trong issue là bằng chứng dữ liệu đã tồn tại. [S5]

## 2. Các quyết định tối thiểu cần chốt

| Quyết định | Nội dung cần chủ sở hữu dữ liệu/backend và người duyệt xác nhận |
| --- | --- |
| Đơn vị theo dõi | Theo lô, dòng nhập hay đơn vị khác? Nếu một sản phẩm có nhiều hạn khác nhau, cách lưu/đọc phải giữ được sự khác biệt và truy ngược nguồn. Chưa chọn mô hình hoặc tên bảng/cột. |
| Số lượng còn lại | Nguồn số lượng theo từng đơn vị theo dõi; cách phản ánh bán, trả, kiểm kê, xuất hủy. Chốt cách đối soát với tồn tổng, tránh đếm một lượng hàng nhiều lần. |
| Ý nghĩa ngày hết hạn | Kiểu dữ liệu ngày hay thời điểm; hàng hết hạn vào đầu/cuối ngày; cách diễn giải ngày trên bao bì. **Chưa quyết định.** |
| Ngưỡng cảnh báo | Số ngày cảnh báo, nơi cấu hình, phạm vi áp dụng; ranh giới có bao gồm ngày hiện tại/ngày cuối ngưỡng không. **Chưa đặt giá trị mặc định hoặc quy tắc.** |
| Ngày nghiệp vụ và múi giờ | Nguồn đồng hồ, múi giờ dùng để xác định “hôm nay”, thời điểm chuyển ngày. **Chưa phê duyệt chính sách.** |
| Thiếu hoặc không áp dụng HSD | Phân biệt dữ liệu chưa biết với sản phẩm không áp dụng HSD; cách nhập dữ liệu lịch sử và hiển thị. Không tự suy ngày hết hạn từ ngày nhập hoặc điền một ngày giả. |
| Quyền và dữ liệu trả cho UI | Xác nhận vai trò được xem, các trường tối thiểu, bộ lọc/phân trang, trạng thái lỗi và dữ liệu chưa sẵn sàng. Đối chiếu chính sách hiện hữu `TheKhoCanhBaoXem`; chưa thiết kế endpoint mới. |

Yến xác nhận phương án dữ liệu và quy trình schema; chủ sở hữu Kho/Nhập hàng xác nhận số lượng, nguồn dữ liệu và quy tắc ngày; Trang đối chiếu nội dung/bố cục; người phụ trách kiểm thử đối chiếu ca nghiệm thu. Bảng trên là đề xuất phối hợp, không thay phân công hoặc phê duyệt trong issue.

## 3. Hành vi UI đề xuất sau khi có dữ liệu

- Hiển thị riêng các trạng thái được chính sách chốt: hết hạn, gần hết hạn, chưa biết HSD, không áp dụng; dùng chữ/nhãn cùng màu. Trường dự kiến để review: mã/tên sản phẩm, đơn vị theo dõi, HSD, số lượng còn lại, trạng thái và nguồn truy vết.
- Phân biệt **không có bản ghi phù hợp**, **chưa có dữ liệu HSD**, **đang tải** và **lỗi truy xuất**. Dữ liệu thiếu không được diễn đạt thành “không có hàng hết hạn”. Chỉ dùng trạng thái tải khi cơ chế tải thực tế cần nó.
- Kế thừa bảng cuộn có nhãn và thao tác bàn phím; bộ lọc giữ lựa chọn. Menu và truy cập trực tiếp phải cùng chịu kiểm tra quyền phía server; ẩn menu không thay thế authorization.
- Đây là màn xem/cảnh báo. Không tự phát sinh xuất hủy, xóa dữ liệu, trừ tồn hoặc quy tắc phân bổ hàng. Nếu cần hành động nghiệp vụ, phải có yêu cầu và quyền riêng đã được duyệt.

## 4. Ca nghiệm thu cần thực hiện sau khi duyệt chính sách

| Mã | Kịch bản và kết quả phải chứng minh |
| --- | --- |
| EXP-01 | Với ngày nghiệp vụ `T` và ngưỡng đã duyệt `W`, kiểm tra HSD ở `T−1`, `T`, `T+W`, `T+W+1`, kể cả trước/sau thời điểm chuyển ngày. Nhãn, lọc và số lượng phải khớp bảng quy tắc được phê duyệt; chưa gán kết quả cho các ranh giới chưa chốt. |
| EXP-02 | Một sản phẩm có hai lô/đơn vị theo dõi khác HSD: mỗi lượng tồn chỉ được tính một lần, kết quả truy ngược được nguồn và đối soát với tồn tổng theo mô hình đã duyệt. |
| EXP-03 | HSD thiếu, không áp dụng và không có hàng phù hợp: ba tình huống có nội dung riêng; dữ liệu thiếu không nhận nhãn an toàn/hết hạn do UI tự suy. |
| EXP-04 | Dữ liệu tên dài, nhiều dòng, lỗi truy xuất và danh sách rỗng: kiểm tra Chrome/Edge/Firefox ở 360/768/1366/1920 px; document không tràn ngang, bảng rộng chỉ cuộn trong vùng được gắn nhãn, điều khiển dùng được bằng bàn phím. |
| EXP-05 | Với từng vai trò được chốt: menu đúng quyền; truy cập trực tiếp khi không đủ quyền bị server chặn theo hợp đồng xác thực hiện hành; thao tác xem/lọc không đổi số lượng hoặc chứng từ. |
| EXP-06 | Bằng chứng cùng source SHA: fixture có HSD/nguồn tồn được mô tả, kết quả phân loại và số lượng, ảnh/browser version/viewport, TRX và checksum. Test ghi dữ liệu chỉ chạy trên PostgreSQL CI cô lập theo quy định repo. |

**Gate tiếp theo:** duyệt các quyết định ở mục 2 → thực hiện dữ liệu/backend theo quy trình repo → tích hợp UI → chạy các ca trên và review #193. Tất cả ca EXP hiện là **NOT RUN**; báo cáo này không đóng #193 hoặc xác nhận cảnh báo hết hạn đã hoạt động.

## Nguồn đối chiếu

- **S1:** [StockOverviewController.cs — query Alerts và StockAlertRow](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Inventory/Controllers/StockOverviewController.cs).
- **S2:** [TonKho.cs](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/TonKho.cs) và [SanPham.cs](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/SanPham.cs).
- **S3:** [CtPhieuNhap.cs](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/CtPhieuNhap.cs).
- **S4:** [Views/Inventory/Alerts.cshtml](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Inventory/Alerts.cshtml).
- **S5:** [CONTRIBUTING.md — §4.1 và §4.4](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/CONTRIBUTING.md).
