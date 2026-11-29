# Báo cáo khảo sát và thiết kế giao diện Smart Mart

Phần đóng góp cho báo cáo cuối kỳ của Nhóm 7, học phần INFO2005, Trường Đại học CMC. Hồ sơ phục vụ issue #254 và được tổ chức theo năm chương của quy chuẩn tại PR #303. Người phụ trách gốc là Cao Huyền Trang; hai người review được phân công là Phan Hải Yến và Phạm Gia Thăng. Nội dung đang chờ review và tích hợp, chưa phải bản nghiệm thu của Trang hoặc bản nộp chung của cả nhóm. [S01, S02]

Kết quả chính là bộ giao diện dùng chung, luồng POS, mẫu in và các màn hình responsive đã có mã nguồn cùng bằng chứng CI. Phần khảo sát hiện trạng trong repository là **SIMULATED / NOT FIELD VALIDATED**. Kết quả chạy trình duyệt trên dữ liệu thử chứng minh hành vi của phiên bản ứng dụng được kiểm tra; chúng không xác nhận nhu cầu của cửa hàng thật, sự hoàn tất bàn giao thiết kế hoặc khả năng in trên thiết bị vật lý.

Mã nguồn ứng dụng được cố định tại `f6fa3c524677673c6f40ab07519a7d0066032b83`; mốc tài liệu nền là `b3159dd817cd17b0a67c9f93a713def62429344a`. Các ảnh trong báo cáo lấy từ ứng dụng thực thi tại mốc kiểm thử này, với dữ liệu mô phỏng trên PostgreSQL 17 cô lập. Bản Word và Markdown được biên soạn lại từ nguồn đã lưu; không sử dụng số trang hoặc dấu kiểm tra của một bản Word khác. Bảng nguồn, manifest và hồ sơ kiểm tra đi cùng báo cáo giúp đối chiếu phiên bản. [S03, S04]

## 1 Giới thiệu chung

### 1.1 Bối cảnh và mục tiêu

Smart Mart là đồ án quản lý nghiệp vụ của một cửa hàng tiện lợi độc lập. Hồ sơ khảo sát mô phỏng đặt ba vai trò vào các tình huống bán hàng, nhận hàng, kiểm kê và đối soát: chủ cửa hàng, thu ngân và nhân viên kho. Các tình huống cho thấy nhu cầu nghiên cứu về khả năng tra cứu, sự nhất quán của dữ liệu và trách nhiệm xác nhận thao tác. Đây là cơ sở để luyện tập phân tích sản phẩm; chưa có cửa hàng hoặc người tham gia thực tế xác nhận các kết luận đó. [S05, S06]

Trong phạm vi UI/UX, mục tiêu là giúp người dùng nhìn rõ thông tin đang xử lý, phân biệt thao tác đang chờ với giao dịch đã hoàn tất và sử dụng các màn hình có bảng dữ liệu trên nhiều kích thước trình duyệt. Các nhãn tiền, trạng thái, lỗi, điều khiển menu và vùng cuộn bảng phải hỗ trợ thao tác cụ thể. Mẫu in phải giữ được nội dung chứng từ, thay vì mang nguyên bố cục điều hướng của trang web lên giấy.

Phần này liên kết khảo sát với quyết định giao diện, mô tả các thành phần đã triển khai và giới hạn của bằng chứng kiểm thử. Phạm vi gồm #69 về giao diện dùng chung, #112 về POS, #114 về mẫu in, #193 về responsive và cảnh báo kho, cùng #254 về báo cáo, bàn giao thiết kế và đồng bộ các chức năng CUT. Những nội dung kiến trúc, dữ liệu và nghiệp vụ của thành viên khác được dẫn nguồn khi cần giải thích UI; báo cáo này không thay thế phần chuyên môn của họ. [S01, S07]

### 1.2 Ý nghĩa và ranh giới đánh giá

Giá trị kỳ vọng của giao diện là giảm việc người dùng phải tự suy trạng thái, hỗ trợ tra cứu và giữ tính nhất quán giữa các màn hình. Chưa có nghiên cứu đo thời gian thao tác, tỷ lệ lỗi hoặc mức hài lòng của người dùng thật, vì vậy báo cáo không đưa ra phần trăm cải thiện hay kết luận phần mềm đã giảm thất thoát. Tương tự, khả năng hiển thị ở chiều rộng 360 px không đồng nghĩa mọi thiết bị điện thoại đã được chứng nhận tương thích.

Ba tầng bằng chứng được giữ riêng. Hồ sơ khảo sát cung cấp giả thuyết nhu cầu; source thể hiện hành vi đã lập trình; CI kiểm tra một tập tình huống trên môi trường xác định. Nghiệm thu còn cần người phụ trách và người review đánh giá phạm vi, nội dung thiết kế và bằng chứng trước khi tích hợp theo quy trình của nhóm. [S02, S08]

## 2 Phân tích và thiết kế sản phẩm

### 2.1 Khảo sát hiện trạng và phát biểu bài toán

Kho tài liệu khảo sát có ba biên bản phỏng vấn mô phỏng INT-001 đến INT-003, ba biên bản quan sát mô phỏng OBS-001 đến OBS-003 và chín findings F-SIM-001 đến F-SIM-009. INT và OBS cùng được dựng cho tình huống học tập; việc hai loại biên bản cùng đề cập một vấn đề không tạo ra hai nguồn chứng thực độc lập ngoài đời. Các phiếu hỏi và checklist là công cụ chuẩn bị khảo sát, không phải tập câu trả lời của khách hàng thật. [S05]

Các số liệu được giữ đúng ý nghĩa minh họa. Tình huống bán hàng tính 2 chai nước × 12.000 đồng và 1 snack × 9.000 đồng thành 33.000 đồng, nhận 50.000 đồng và trả lại 17.000 đồng. Tình huống nhập hàng có số giao 12, thực nhận 10; người chủ trong kịch bản đồng ý chỉ ghi nhận 10. Kiểm kê có tồn sổ 18, đếm 17, chênh lệch âm 1 đang chờ đối chiếu. Các ví dụ này không chứng minh hệ thống đã cộng sai tồn hoặc cửa hàng đã mất hàng. [S05, S06]

Phát biểu bài toán tổng hợp là nghiên cứu cách phối hợp thông tin và trách nhiệm giữa ba vai trò khi tra cứu sản phẩm, hoàn tất bán hàng, ghi số thực nhận, xử lý chênh lệch tồn và đối soát doanh thu. Vấn đề chuyển khoản vẫn cần xác minh cách nhận biết tiền đã đến; hồ sơ không mặc định giải pháp kết nối API ngân hàng. Trước khi dùng làm khảo sát thực tế, nhóm cần thu thập biên bản mới, đối chiếu chứng từ và để đại diện cửa hàng xác nhận findings. [S06]

| Vấn đề từ mô phỏng | Nhu cầu giao diện liên quan | Giới hạn suy luận |
| --- | --- | --- |
| Tra cứu khi mã không nhận và tìm lại hóa đơn | Tìm kiếm rõ nhãn, trạng thái kết quả, điều hướng tới chứng từ | Chưa đo tần suất quét lỗi hoặc thời gian tìm kiếm |
| Số giao khác số thực nhận | Phân biệt trường số lượng và trạng thái xác nhận | Chưa chứng minh phần mềm hiện hành ghi sai tồn |
| Tồn sổ khác tồn đếm | Hiển thị chênh lệch và trạng thái chờ duyệt | Nguyên nhân chênh lệch chưa biết |
| Kiểm soát ngoại lệ theo vai trò | Menu phù hợp quyền, thông báo từ chối rõ nghĩa | Ẩn điều khiển không thay thế kiểm tra quyền phía server |
| Thiết bị nhỏ ở kho | Bộ lọc xuống dòng, bảng có vùng cuộn riêng | Chưa có thiết bị mục tiêu được cửa hàng xác nhận |

### 2.2 Người dùng và yêu cầu giao diện

Ba proto-personas trong repository là mô hình vai trò được rút ra từ kịch bản. Chủ cửa hàng quan tâm tổng hợp và phê duyệt ngoại lệ; thu ngân quan tâm luồng bán, nhận tiền và chứng từ; nhân viên kho quan tâm số thực nhận, tồn và chênh lệch. Không bổ sung tuổi, kinh nghiệm, số người dùng hoặc đặc điểm nhân khẩu học khi nguồn chưa có dữ liệu. [S09]

Các nhu cầu này được truy vết qua chuỗi INT/OBS, F-SIM, P-SIM, Problem Statement và N-SIM trước khi trở thành ứng viên yêu cầu. Những tài liệu product vision, scope và acceptance criteria ở giai đoạn mô phỏng vẫn có trạng thái đề xuất. Báo cáo không tự nâng chúng thành yêu cầu khách hàng đã duyệt. Đối với phạm vi bản nộp và phần UI đã làm, nguồn áp dụng là issue, quyết định CUT, source và kết quả CI tương ứng. [S01, S05, S09]

Các tiêu chí kiểm tra giao diện tập trung vào hành vi quan sát được: điều khiển thanh toán bị khóa khi giỏ rỗng; nhãn tiền nhận và tiền thừa rõ ràng; menu mobile đóng mở được và trả focus hợp lý; bảng rộng cuộn trong vùng có nhãn; thông báo không chỉ dùng màu để truyền đạt trạng thái. Bộ ca browser tại source đã cố định kiểm tra thêm quyền menu và một yêu cầu báo cáo bị từ chối với thu ngân. Điều đó chỉ xác nhận tình huống quyền được ghi trong test, không phải kiểm toán toàn bộ authorization của ứng dụng. [S10, S11]

### 2.3 Thiết kế và nguồn mockup

`QuickMart_UI.zip` là tài sản thiết kế được lưu trong repository. Bản này gồm các màn hình SVG và tài liệu đi kèm, được giữ nguyên để bảo toàn lịch sử thiết kế. Gói nguồn dùng tên QuickMart và phong cách màu khác với giao diện Smart Mart hiện hành. Vì vậy, hồ sơ đối chiếu cần phân biệt ý tưởng bố cục, chức năng, nhận diện và phần được triển khai; không ghi giao diện hiện tại khớp từng điểm ảnh với mockup hoặc đã được duyệt trên Figma khi chưa có bằng chứng. [S12, S13]

Ở source kiểm thử, theme Smart Mart định nghĩa xanh đậm `#015d47`, cam `#fd550a`, xanh vàng `#e0f354`, nền kem `#fff7e9` và màu chữ `#133a30`. Một số màn hình POS còn có CSS riêng. Bộ tài liệu thiết kế mô tả thực trạng này và các thành phần đã thống nhất, thay vì khẳng định toàn bộ sản phẩm đã chuyển thành một design system hoàn chỉnh. Typography, độ tương phản và cảm nhận sử dụng vẫn cần được review trên các thiết bị mục tiêu. [S14]

Các nguồn được gắn SHA trong manifest. Hồ sơ bàn giao ghi tài sản nào đã kiểm tra, phần nào còn cần Trang và Huy xác nhận, cùng nơi lưu quyết định thiết kế. Việc tìm thấy ZIP và mã nguồn chứng minh tài sản tồn tại; nó không chứng minh tác giả đã giải thích thiết kế hoặc người nhận đã chấp thuận bàn giao theo #13. [S13]

### 2.4 Tổ chức source và thành phần dùng chung

Giao diện được triển khai bằng Razor trong ứng dụng ASP.NET Core MVC hiện có. Những thành phần mới bám theo cấu trúc đó: `ResponsiveTableTagHelper` và `FormFieldTagHelper` ở `Shared/UI`, partial thông báo và hộp xác nhận trong `Views/Shared`, CSS và JavaScript dùng chung trong `wwwroot`. Cách tổ chức này giúp các màn hình dùng lại hành vi mà không phải chuyển sang một framework frontend mới hoặc thay đổi mô hình dữ liệu. [S10]

| Thành phần | Hành vi đã triển khai | Điểm cần review |
| --- | --- | --- |
| Bảng responsive | Vùng cuộn riêng, nhãn truy cập và khả năng nhận focus | Tên bảng và thứ tự cột có phù hợp nghiệp vụ không |
| Trường biểu mẫu | Bố trí nhãn và nội dung theo nhóm | Thông báo lỗi đã đủ dễ hiểu ở từng màn hình chưa |
| Thông báo | Nội dung trạng thái có chữ và kiểu trình bày thống nhất | Trạng thái nghiệp vụ có bị diễn đạt quá mức không |
| Hộp xác nhận | Giữ nút submit gốc, kiểm tra native và antiforgery | Nội dung xác nhận và thao tác hủy có đúng mong đợi không |
| Menu mobile | Nhãn mở đóng, trạng thái aria, xử lý Escape và focus | Dùng được trên thiết bị và công nghệ hỗ trợ mục tiêu chưa |

JavaScript xác nhận dùng `requestSubmit` với nút đã chọn, giúp giữ validation và tên/giá trị của nút trong luồng gửi form. Khi người dùng hủy, thao tác không được gửi tiếp; khi hộp đóng, focus quay lại nút còn tồn tại. Menu theo dõi kích thước viewport để tránh giữ focus bên trong nội dung vừa bị ẩn. Đây là các quyết định triển khai có thể đọc và kiểm tra trong source, không thay thế một đánh giá accessibility toàn diện. [S10]

Luồng POS đi từ giỏ hàng sang checkout, nhập tiền mặt, xác nhận và màn hình hóa đơn. Phản hồi thành công xuất hiện sau khi ứng dụng đã hoàn tất luồng thanh toán; người dùng có thể chọn in hoặc không in. Giỏ rỗng không cung cấp đường thanh toán hoạt động. Các bước hiển thị, nhãn tiền và xử lý tên dài làm rõ trạng thái của luồng hiện có; tính tiền, ghi nhận giao dịch và cập nhật tồn vẫn do các service nghiệp vụ xử lý. [S11]

### 2.5 Responsive và mẫu in

Các màn hình kho, báo cáo, khách hàng, khuyến mãi và đổi trả được đối chiếu ở bốn chiều rộng 360, 768, 1366 và 1920 px, chiều cao 900 px. Ở kích thước nhỏ, các nhóm bộ lọc và hành động xuống dòng; bảng rộng giữ cuộn bên trong vùng bảng. Kiểm tra document không tràn ngang giúp phát hiện lỗi bố cục, nhưng không đảm bảo mọi chuỗi dữ liệu thực tế đều dễ đọc hoặc không cần thao tác cuộn. [S03, S04]

Mẫu in tách khỏi điều hướng của ứng dụng. Hóa đơn POS, hóa đơn in lại và phiếu trả sử dụng K80; phiếu nhập sử dụng A4, có chi tiết, tổng và phần chữ ký. Bằng chứng Chrome và Edge tạo PDF headless cho từng mẫu, kiểm tra kích thước trang và nội dung. Firefox được dùng để kiểm tra chế độ CSS in, không có kết quả xuất PDF trong bộ này. Native print dialog và máy in thật giữ trạng thái **NOT VERIFIED**. [S04]

### 2.6 Phạm vi CUT và dữ liệu cảnh báo hết hạn

Phần BL-R06 của #254 yêu cầu UI không cung cấp các chức năng đã cắt khỏi bản nộp. Source đã điều chỉnh các màn hình liên quan KH-08, DT-03 và DT-06, đồng thời giữ lịch sử KH-05/BC-10 và luồng DT-02 thông thường theo phạm vi được kiểm tra. Các issue lịch sử #189 và #253 giữ trạng thái CUT/not planned; không biến lịch sử đóng góp thành một hạng mục đã nghiệm thu trong đợt này. [S01, S15]

Ẩn form hoặc link chỉ xử lý đường thao tác trong giao diện. Các backend guard thuộc PR #305 và #307 chưa được tích hợp vào source kiểm thử f6fa3c5. Vì vậy, báo cáo không kết luận các API trực tiếp đã bị khóa đầy đủ theo CUT. Sau khi tích hợp guard, cần đối chiếu lại kỳ vọng kiểm thử và chạy lại các ca liên quan. [S11, S15]

Phần cảnh báo hết hạn của #193 còn thiếu dữ liệu. Query hiện có chỉ chọn hàng với ngưỡng tồn lớn hơn 0 và số lượng tồn nhỏ hơn hoặc bằng ngưỡng. Các entity được đối chiếu chưa có thông tin lô hoặc hạn sử dụng. Tài liệu phụ thuộc đã nêu các quyết định cần duyệt về đơn vị theo dõi, lượng tồn, ngày hết hạn, ngưỡng, múi giờ, dữ liệu thiếu và quyền truy cập. Toàn bộ EXP-01 đến EXP-06 là **NOT RUN**; tài liệu ở trạng thái **PROPOSED / NOT IMPLEMENTED / NOT APPROVED**. [S16]

## 3 Quy trình cộng tác trên GitHub và sử dụng công cụ AI

### 3.1 Phân công và truy vết công việc

Issue xác định phạm vi và trách nhiệm; commit xác định phiên bản; PR tập hợp thay đổi để review; workflow và artifact lưu bằng chứng chạy. PR #309 đang là nơi bàn giao các sửa đổi UI cùng báo cáo này. Mỗi kết luận phải gắn đúng mốc nguồn: kết quả ở f6fa3c5 không tự trở thành kết quả của một bản merge hoặc release khác. Các thay đổi tài liệu sau mốc đó cần được phân biệt với mã ứng dụng đã chạy. [S03, S07]

| Issue | Người phụ trách gốc | Hai người review | Tình trạng bàn giao |
| --- | --- | --- | --- |
| #69 | Trang | Yến và Trung | Có source và bằng chứng CI, chờ review |
| #112 | Trang | Yến và Hoài | Có source và bằng chứng CI, chờ đối chiếu thiết kế |
| #114 | Trang | Yến và Hoài | Có bằng chứng PDF, chưa kiểm chứng máy in thật |
| #193 | Trang | Yến và Trung | Responsive có bằng chứng, phần hết hạn còn phụ thuộc |
| #254 | Trang | Yến và Thăng | Có bộ báo cáo để review, bàn giao thiết kế chưa được xác nhận |

Hồ sơ được chuẩn bị theo yêu cầu của Huy với hỗ trợ ChatGPT để bổ sung phần việc còn thiếu. Điều này không chuyển quyền sở hữu gốc của issue hoặc xác nhận Trang đã tự viết, review hay chấp nhận toàn bộ thay đổi. Khi tổng hợp #257, cần đối chiếu tác giả thiết kế, người sửa source, người chạy kiểm thử, người tích hợp và người review bằng lịch sử repository, thay vì gộp tất cả thành một loại đóng góp. [S01, S02, S13]

### 3.2 Phạm vi sử dụng AI và phương pháp kiểm chứng

AI hỗ trợ rà soát nhiệm vụ, tìm khoảng thiếu trong giao diện, sửa bố cục và thành phần dùng chung, chuẩn bị kiểm thử trình duyệt, tổng hợp bằng chứng và biên soạn báo cáo. Nội dung đề xuất được đối chiếu với source, issue, chính sách đóng góp và kết quả thực thi. Nhật ký AI ghi riêng phần báo cáo và phần UI để người tổng hợp theo dõi. Nhật ký này không thay cho chữ ký review của thành viên. [S17]

Các diễn đạt vượt quá bằng chứng được loại bỏ hoặc thu hẹp: khảo sát mô phỏng không trở thành nghiên cứu thực địa; ảnh viewport không chứng minh máy in; 108 quan sát không trở thành 108 test độc lập; CI PASS không trở thành ACCEPTED; tìm thấy mockup không trở thành bàn giao đã hoàn tất. Phần dữ liệu hạn sử dụng được ghi thành phụ thuộc cần duyệt, không tự bổ sung schema. Quy định thay đổi CSDL của nhóm vẫn áp dụng cho entity, migration và môi trường Supabase dùng chung. [S02, S08, S16]

### 3.3 Bằng chứng và trạng thái nghiệm thu

Ở source f6fa3c5, SmartMart CI ghi 904 test đạt, không lỗi hoặc bỏ qua. Workflow frontend chạy ba browser thực; mỗi browser có một test và 108 quan sát bố cục, tương ứng 27 trạng thái nhân bốn viewport. Mỗi tệp observations có tổng cộng 122 bản ghi, gồm 108 bản ghi bố cục và 14 bản ghi hành vi hoặc in; đây không phải 122 test độc lập. Workflow POS E2E riêng đạt một test. Bằng chứng này được lưu với provenance và checksum để kiểm tra source, workflow và nội dung artifact. [S03, S04, S18]

Các kết quả được ghi là CI PASS trong phạm vi đã chạy. Các bước review, tích hợp và nghiệm thu năm issue của Trang vẫn **HOLD**. Bộ báo cáo không đóng issue, không merge PR và không ghi thay xác nhận người phụ trách. Báo cáo kiểm thử lịch sử ngày 22/11 được giữ riêng; phần bổ sung ngày 29/11 không biến kết quả MySQL cũ thành kết quả PostgreSQL mới. [S02, S03]

## 4 Liên hệ lý thuyết Sommerville và Engineering Software Products

Phần liên hệ sử dụng các chủ đề được yêu cầu trong quy chuẩn PR #303, theo mạch khái niệm, áp dụng, minh chứng và phản biện. Không gán số chương hoặc số trang cho một ấn bản chưa được đối chiếu. Các hàng dưới đây là phân tích quyết định của dự án; không trình bày như trích dẫn nguyên văn của giáo trình. [S02]

| STT | Khái niệm | Quyết định áp dụng | Minh chứng GitHub | Phản biện |
| --- | --- | --- | --- | --- |
| 1 | Product vision và MVP | Giữ phạm vi một cửa hàng; ghi rõ phần CUT và phụ thuộc | [Scope và vision](../02-product-definition/product-vision.md), [#254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254) | Nhu cầu từ khảo sát vẫn mô phỏng; chưa chứng minh product fit |
| 2 | Personas và scenarios | Dùng ba vai trò để giải thích luồng quầy và kho | [Proto-personas](../02-product-definition/personas-and-roles.md) | Vai trò giả định chưa thay thế nghiên cứu người dùng thật |
| 3 | Bảo trì và tái sử dụng | Dùng helper, partial và CSS/JS chung trong MVC hiện có | [Shared UI](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Shared/UI) | Còn CSS riêng; cần review khi thay thành phần dùng chung |
| 4 | Lập trình tin cậy | Giữ validation, xác nhận thao tác và trạng thái hoàn tất | [UI JavaScript](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/js/ui-components.js) | Client không thay thế quy tắc nghiệp vụ và quyền server |
| 5 | Kiểm thử | Gắn browser, viewport, TRX và PDF với một source SHA | [Frontend CI](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695004) | Môi trường cô lập không bao quát máy in và người dùng thật |
| 6 | Review và quản lý phiên bản | Bàn giao qua PR, giữ nguồn và trạng thái HOLD | [PR #309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309) | Kết quả tự kiểm tra chưa thay quyết định của người review |

Các quyết định trên giảm sự phụ thuộc vào mô tả miệng bằng cách làm cho thay đổi và bằng chứng có thể truy lại. Đổi lại, tài liệu có SHA không tự bảo đảm thiết kế đúng nhu cầu. Nhóm vẫn cần phản hồi người dùng, review giữa các module và kiểm tra lại sau khi các nhánh backend thay đổi hành vi. Đây là giới hạn cần giữ khi trình bày kết quả học phần.

## 5 Kết quả thực hiện

### 5.1 Giao diện kho và báo cáo

Các ảnh dưới đây là ảnh ứng dụng thực thi trên fixture kiểm thử, không phải hình dựng lại từ mockup. Ở màn hình kho 360 px, nhóm lọc được bố trí theo chiều dọc và bảng giữ vùng cuộn riêng. Ảnh báo cáo tồn minh họa cách số liệu và điều khiển được đặt trong không gian nhỏ. Tên sản phẩm dài và dữ liệu giả lập được dùng để kiểm tra bố cục; không coi tên hoặc số điện thoại trong fixture là dữ liệu khách hàng thực tế. [S04]

![Hình 1 Màn hình kho tại viewport 360 × 900 px trên Chrome](../06-testing/evidence/2026-11-29/trang-ui/screenshots/inventory-360-viewport.png)

Hình 1. Màn hình kho ở chiều rộng 360 px. Nguồn ứng dụng f6fa3c5, dữ liệu mô phỏng của workflow frontend. Vùng bảng có thể cuộn độc lập.

![Hình 2 Báo cáo tồn kho tại viewport 360 × 900 px trên Chrome](../06-testing/evidence/2026-11-29/trang-ui/screenshots/report-inventory-360-viewport.png)

Hình 2. Báo cáo tồn kho ở chiều rộng 360 px. Hình minh họa bố cục đã kiểm tra, không chứng minh số liệu nghiệp vụ của một cửa hàng thật.

### 5.2 Luồng POS và trạng thái hoàn tất

Luồng browser thực hiện một giao dịch bán với tổng 20.000 đồng, nhập 100.000 đồng tiền mặt và nhận kết quả tiền thừa 80.000 đồng. Test đối chiếu hóa đơn, tồn giảm một đơn vị và quỹ tiền mặt tăng 20.000 đồng trên CSDL cô lập. Các giá trị này thuộc fixture của test, khác ví dụ khảo sát 33.000 đồng ở Chương 2. [S11]

![Hình 3 Thanh toán tiền mặt tại viewport 1366 × 900 px trên Chrome](../06-testing/evidence/2026-11-29/trang-ui/screenshots/pos-cash-1366-viewport.png)

Hình 3. Màn hình nhập tiền mặt trong luồng POS. Bằng chứng tại f6fa3c5 giúp đối chiếu nhãn và bố cục của bước thanh toán.

![Hình 4 Lựa chọn in hóa đơn sau hoàn tất tại viewport 360 × 900 px](../06-testing/evidence/2026-11-29/trang-ui/screenshots/pos-completion-prompt-360-viewport.png)

Hình 4. Hộp lựa chọn in sau khi hoàn tất giao dịch. Test kiểm tra nhánh không in và trạng thái phản hồi; không xác nhận native print dialog hoặc máy in vật lý.

### 5.3 Lịch sử khách hàng và trạng thái ngoài phạm vi

Hai bảng lịch sử khách hàng đã được đưa về thành phần bảng dùng chung. Ảnh dưới đây là trạng thái dữ liệu lịch sử rỗng trong fixture; nó minh họa cấu trúc và thông báo hiện tại, không chứng minh các hàng lịch sử có dữ liệu đều đã được quan sát trong ảnh này. Phần ngoài phạm vi cần diễn đạt rõ để người dùng không hiểu một form bị ẩn là lỗi tải dữ liệu. [S11, S15]

![Hình 5 Lịch sử khách hàng với dữ liệu lịch sử rỗng tại viewport 1366 × 900 px](../06-testing/evidence/2026-11-29/trang-ui/screenshots/customer-history-1366-viewport.png)

Hình 5. Hai vùng lịch sử trong màn hình khách hàng. Nội dung ảnh dùng dữ liệu thử; trạng thái rỗng cần được phân biệt với khả năng truy xuất lịch sử trong những fixture khác.

![Hình 6 Thông báo xem trước đổi trả ngoài phạm vi tại viewport 360 × 900 px](../06-testing/evidence/2026-11-29/trang-ui/screenshots/return-preview-unavailable-360-viewport.png)

Hình 6. Thông báo tại đường xem trước không được cung cấp trong giao diện bản nộp. Bằng chứng này giới hạn ở UI; các guard backend liên quan còn phụ thuộc tích hợp PR #305 và #307.

### 5.4 Kết quả mẫu in

Chrome và Edge tạo ba mẫu K80, mỗi mẫu một trang, với chiều rộng PDF đo được khoảng 80,0947 mm. Phiếu nhập A4 có bốn trang, chiều rộng khoảng 209,8887 mm; dữ liệu thử gồm 35 dòng hàng, 70 đơn vị và tổng 350.000 đồng. Các kết quả kích thước và kiểm tra nội dung được ghi trong `print-verification.json` của từng browser. [S04]

![Hình 7 Trang PDF hóa đơn in lại K80 từ Chrome](../06-testing/evidence/2026-11-29/trang-ui/print-preview/invoice-reprint-k80-1.png)

Hình 7. Bản xem trước trang PDF hóa đơn in lại K80. Đây là ảnh render từ PDF của browser, không phải ảnh chụp giấy in thật.

![Hình 8 Trang đầu của phiếu nhập A4 gồm bốn trang từ Chrome](../06-testing/evidence/2026-11-29/trang-ui/print-preview/purchase-a4-1.png)

Hình 8. Trang đầu trong bốn trang của phiếu nhập A4. Toàn bộ PDF đi kèm bằng chứng để kiểm tra các trang tiếp theo, tổng và phần chữ ký.

Phiếu trả trong fixture được tạo qua service nghiệp vụ rồi trình duyệt đọc và in chứng từ đã lưu. Do đó, bằng chứng phiếu trả này không được gọi là kiểm thử E2E đầy đủ của form nhập DT-02. Việc tách rõ cách tạo dữ liệu, phần tương tác browser và nội dung được assert giúp người review hiểu chính xác phạm vi PASS. [S11]

### 5.5 Tổng hợp kết quả và việc cần hoàn thành

| Hạng mục | Kết quả tại source f6fa3c5 | Giới hạn |
| --- | --- | --- |
| Regression | 904/904 test đạt | Chỉ tập test và môi trường của run được dẫn |
| Frontend Chrome | 1 test đạt, 108 quan sát bố cục | Chrome 158.0.8127.88 |
| Frontend Edge | 1 test đạt, 108 quan sát bố cục | Edge 158.0.4370.45 |
| Frontend Firefox | 1 test đạt, 108 quan sát bố cục | Firefox 146.0.1; không xuất PDF |
| POS browser riêng | 1 test đạt | Không thay thế mọi luồng nghiệp vụ POS |
| Mẫu in Chrome và Edge | K80 và A4 đạt kiểm tra PDF | Native dialog và máy in thật chưa kiểm chứng |
| Nghiệm thu năm issue của Trang | HOLD | Còn review, phụ thuộc và tích hợp |

Thứ tự công việc tiếp theo là review bộ báo cáo và đối chiếu thiết kế, xác nhận bàn giao #13 theo #254, hoàn tất các guard backend và kiểm tra lại phần CUT, rồi xử lý cảnh báo hết hạn theo mô hình dữ liệu được duyệt. Với mẫu in, cần thử thiết bị thực và ghi rõ trình duyệt, driver, khổ giấy, tỉ lệ in và kết quả. Với khảo sát, cần biên bản thực địa mới nếu nhóm muốn đưa ra kết luận nghiên cứu người dùng thật. [S01, S13, S16]

Bộ hiện tại đủ để người tổng hợp truy vết phần UI đã làm và các giới hạn còn lại. Nó chưa cung cấp căn cứ để ghi ACCEPTED cho cả năm issue, tuyên bố cảnh báo hết hạn đã hoạt động, hoặc ghi rằng khách hàng thật đã xác nhận sản phẩm.

## Tài liệu tham khảo

- **S01.** [Issue #254 và phạm vi bàn giao](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254), gồm yêu cầu khảo sát, thiết kế, bàn giao #13 và BL-R06. Phạm vi bản nộp chung: [issue #257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257).
- **S02.** [Quy chuẩn báo cáo tại PR #303](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/303#issuecomment-7225951259), năm chương và quy tắc phân biệt CI PASS với ACCEPTED.
- **S03.** [Báo cáo kiểm thử phần bổ sung 29 tháng 11](../06-testing/test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129) và [ma trận nghiệm thu](../06-testing/test-reports/final-acceptance-matrix.md).
- **S04.** [Bộ bằng chứng UI ngày 29 tháng 11](../06-testing/evidence/2026-11-29/trang-ui/README.md), [verification](../06-testing/evidence/2026-11-29/trang-ui/verification.json) và [checksum](../06-testing/evidence/2026-11-29/trang-ui/SHA256SUMS.txt).
- **S05.** [Hồ sơ khảo sát mô phỏng](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/README.md) và [findings](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/analysis/survey-findings.md).
- **S06.** [Phát biểu bài toán từ mô phỏng](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/analysis/problem-statement.md) và [cổng xác minh khảo sát](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/validation/survey-validation.md).
- **S07.** [PR #309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309) và các nhiệm vụ [#69](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/69), [#112](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/112), [#114](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/114), [#193](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/193).
- **S08.** [Quy trình đóng góp tại mốc nền](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/CONTRIBUTING.md), quy trình review, đóng issue và quyền đổi cấu trúc CSDL.
- **S09.** [Proto-personas](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/02-product-definition/personas-and-roles.md), [product vision](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/02-product-definition/product-vision.md) và [acceptance criteria ứng viên](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/03-requirements/acceptance-criteria.md).
- **S10.** [Thành phần Shared UI](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Shared/UI), [CSS dùng chung](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/ui-components.css) và [JavaScript dùng chung](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/js/ui-components.js).
- **S11.** [Source kiểm thử frontend tại f6fa3c5](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.Frontend.cs) và [Views POS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos).
- **S12.** [Tài sản QuickMart UI tại mốc nền](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/04-system-design/ui/QuickMart_UI.zip).
- **S13.** [Đối chiếu thiết kế và source](../04-system-design/ui/trang-ui-design-and-source-map.md), [manifest nguồn](../04-system-design/ui/trang-ui-source-manifest.json) và [hồ sơ bàn giao](../04-system-design/ui/trang-design-handoff-ledger.md).
- **S14.** [Theme Smart Mart tại f6fa3c5](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/smartmart-theme.css).
- **S15.** Lịch sử CUT [#189](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/189), [#253](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/253); các guard backend [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305) và [PR #307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307). Tình trạng tích hợp phải đối chiếu theo phiên bản được nêu trong báo cáo.
- **S16.** [Phụ thuộc dữ liệu và ca nghiệm thu cảnh báo hết hạn](../04-system-design/ui/trang-expiry-alert-dependency.md), trạng thái đề xuất và EXP NOT RUN.
- **S17.** [Nhật ký sử dụng AI](../09-ai-usage/ai-usage-log.md), các dòng `AI-HUY-TRANG-254-001` và `AI-HUY-TRANG-UI-001`.
- **S18.** [SmartMart CI](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695000), [QA Trang frontend](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695004) và [QA POS browser E2E](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695072), tất cả gắn với source f6fa3c5.
