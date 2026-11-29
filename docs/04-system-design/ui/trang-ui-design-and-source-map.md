# Đối chiếu thiết kế giao diện với source — Trang

**Ngày biên soạn lại:** 29/11/2026. **Phạm vi:** #69, #112, #114, #193 và phần khảo sát/giao diện của #254. Tài liệu này được dựng lại từ repository và issue hiện có; không phải bản phục hồi byte-identical của một bản nháp chưa xuất bản hoặc biên bản phê duyệt lịch sử.

## 1. Phiên bản và cách đọc bằng chứng

| Mốc | SHA | Dùng để xác nhận |
| --- | --- | --- |
| Baseline tài liệu và mockup | `b3159dd817cd17b0a67c9f93a713def62429344a` | Khảo sát giả lập, quy định repo và ZIP lịch sử |
| Source triển khai được kiểm thử trong PR #309 | `f6fa3c524677673c6f40ab07519a7d0066032b83` | Hành vi Razor/CSS/JS và các bài kiểm thử frontend được dẫn dưới đây |
| Commit đề xuất expiry | `c511b491b50ed7f80b4dc391aa58f7697bf94915` | Văn bản bàn giao phụ thuộc dữ liệu; không bổ sung chức năng runtime |

[Manifest nguồn](trang-ui-source-manifest.json) ghi SHA-256, Git blob SHA, kích thước và permalink cho từng source được dùng, cùng hash từng member của ZIP. Permalink trỏ tới đúng commit, không trỏ theo nhánh có thể dịch chuyển. Hash chứng minh byte của tệp; không chứng minh tác giả, ngày duyệt hoặc nghiệm thu.

Tài liệu khảo sát giữ nhãn **SIMULATED / NOT FIELD VALIDATED**. SVG là tư liệu thiết kế; source chứng minh cấu trúc triển khai; ảnh/PDF/CI chứng minh những phép kiểm tra được ghi trong [báo cáo kiểm thử](../../06-testing/test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129). Không loại nào thay được xác nhận bàn giao #13 hoặc review của thành viên. [Sổ bàn giao](trang-design-handoff-ledger.md) ghi riêng các phần còn thiếu.

## 2. Bộ mockup được bảo toàn

[QuickMart_UI.zip][B09] có SHA-256 `98a67635e3b0117adf4b6ceaa16694805b1362062517148e809920d0034df1f0`. Kiểm kê có **24 file, gồm 21 SVG, hai TXT và một XLSX**; không tính bản ghi thư mục. Các member và hash cụ thể nằm trong manifest.

| Nhóm trong `Figma_UI_Store_Design_Pack/` | Nội dung | Cách sử dụng |
| --- | --- | --- |
| `00_Design_System.svg`, `01_Dashboard.svg` đến `09_Dang_Nhap.svg` | 10 SVG gốc: design system, dashboard, hàng hóa, nhập hàng, khách hàng, khuyến mãi, đổi trả, POS, báo cáo, đăng nhập | Đối chiếu cách nhóm thông tin và luồng ban đầu |
| `Nang_Cap/` | 11 SVG nâng cấp, bổ sung lịch sử và giỏ hàng trong bộ màn hình | Đối chiếu các ý tưởng QuickMart nâng cấp; không tự coi mọi nút là tính năng đã triển khai |
| `HUONG_DAN_IMPORT_FIGMA.txt`, `Nang_Cap/README.txt` | Hướng dẫn import và giới hạn mockup | Xác nhận đây là SVG vector, không phải `.fig` hoặc ứng dụng backend |
| `Nang_Cap/Bang_Yeu_Cau_Nang_Cap_Quan_Ly_Cua_Hang.xlsx` | Bảng tính đi kèm | Đợt khôi phục này chỉ kiểm kê tên, kích thước và hash; chưa kiểm tra nội dung từng ô |

Các SVG có canvas `1440×1024`; riêng `Nang_Cap/09_Dang_Nhap_Nang_Cap.svg` là `1440×900`. Font được khai báo trong SVG là `Arial,sans-serif`. Bộ gốc dùng xanh dương `#2563EB`, nền `#F8FAFC`/`#F1F5F9`, chữ `#0F172A`; bộ nâng cấp dùng đỏ `#E21B2D`, nền nhạt `#FFF1F2`, viền `#D4DCE8`. Đây là thuộc tính đọc từ asset, không phải chứng nhận đúng màu trên mọi thiết bị.

Hướng dẫn trong ZIP nêu dữ liệu/số liệu chỉ minh họa, cần kiểm tra SRS trước khi dùng chính thức; SVG cần được import và chuẩn hóa thêm nếu muốn tạo component/auto layout trong Figma. README nâng cấp nêu Google Login, export Excel, thanh toán và CRUD cần được lập trình. Không dùng hình mockup để tuyên bố các tích hợp này đã chạy. [Trang đăng attachment tại #55](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/55#issuecomment-6755720572) là bằng chứng lịch sử riêng; đợt này không tải attachment để khẳng định nó giống từng byte với ZIP trong repo.

## 3. Từ khảo sát giả lập tới lựa chọn UI

Các điểm sau là **diễn giải thiết kế từ kịch bản giả lập**, không phải kết luận nghiên cứu người dùng thật. Nguồn trực tiếp: [survey findings][B02], [problem statement][B03], [traceability][B04], [execution record][B05], [validation][B06] và [evidence register][B07]. [Questionnaire][B08] là công cụ khảo sát, không chứng minh đã có người thật trả lời.

| Finding trong hồ sơ giả lập | Hệ quả để đối chiếu UI | Giới hạn của kết luận |
| --- | --- | --- |
| F-SIM-001: nhu cầu xem báo cáo/đối soát tiền | Nhóm chỉ số, bộ lọc và chi tiết báo cáo có đường truy vết | Không có số đo thời gian đối soát hoặc hiệu quả tài chính thực tế |
| F-SIM-002: cần tìm theo tên khi quét không thành công | POS có vùng tìm sản phẩm và kiểm tra giỏ trước thanh toán | Không chứng minh đã thử máy quét vật lý |
| F-SIM-003: cần kiểm tra chuyển khoản thực nhận | Nội dung trạng thái thanh toán phải bám nghiệp vụ đã triển khai | Không suy ra có API ngân hàng, QR tự đối soát hoặc giao dịch thật |
| F-SIM-004/005: đối chiếu nhận hàng, tồn và chứng từ | Bảng nhập/tồn/lịch sử cần thông tin định danh và liên kết chứng từ | Không kết luận nguyên nhân thất thoát hay độ chính xác tồn thực tế |
| F-SIM-006: phân quyền | Menu hiển thị theo quyền; route/action vẫn cần authorization server | Ẩn mục menu không chứng minh endpoint đã bị khóa |
| F-SIM-007: lưu và in lại hóa đơn | Tách lưu hóa đơn khỏi quyết định in, có view chứng từ đã lưu | Không ghi nhận đã in lại trên máy in thật |
| F-SIM-008: xem mã/tên/đơn vị/tồn ghi/tồn đếm/chênh lệch, mong dễ nhập trên điện thoại hoặc máy gần kho | Gợi ý tổ chức thông tin kho và control rõ nhãn trên màn hẹp | Không chứng minh mọi nhu cầu kiểm kê trong kịch bản đã được triển khai hoặc dùng trên thiết bị thật |
| F-SIM-009: mong triển khai đơn giản trên máy quầy, xem được bằng điện thoại, tránh chi phí duy trì phức tạp | Cơ sở để cân nhắc giao diện web hiện có và bố cục màn nhỏ; phạm vi báo cáo responsive cụ thể đến từ #193 | Đây là kỳ vọng vận hành giả lập, không phải số đo chi phí hoặc finding riêng về báo cáo mobile |

Không đưa vào báo cáo số người được phỏng vấn, mức giảm sai sót, thời gian tiết kiệm hoặc doanh thu khi hồ sơ chưa có phép đo tương ứng. Việc viết phần bài toán/khảo sát đã được [hợp nhất vào #254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254#issuecomment-7132920291).

## 4. Màu, chữ và thành phần ở source hiện tại

Giao diện Smart Mart hiện tại sử dụng MVC/Razor, Bootstrap và các stylesheet theo phạm vi. Màu xanh lá/cam/kem của source khác hai họ SVG xanh dương/đỏ. Bảng này mô tả code hiện hữu; chưa có bằng chứng về một design system thống nhất đã được nhóm phê duyệt hoặc yêu cầu pixel match với mọi SVG. Layout và link CSS được đối chiếu ở [_AdminLayout][I01] và [_Layout][I02].

| Phạm vi CSS | Giá trị đang có | Ý nghĩa khi review |
| --- | --- | --- |
| [Admin layout][I10] | Xanh `#015D47`, xanh đậm `#063F31`, cam `#FD550A`, kem `#FFF5E4`, viền `#E5D8C3`; font Arial/Helvetica | Vỏ trang quản trị và các khu vực kế thừa stylesheet này |
| [Smart Mart theme][I11] | Xanh `#015D47`, cam `#FD550A`, lime `#E0F354`, nền `#FFF7E9`, chữ `#133A30`; `DM Sans`, system-ui | Theme có phạm vi riêng; không ghi rằng mọi trang đã dùng cùng một font |
| [Auth][I21], [site][I22], [storefront][I23] | CSS riêng cho màn đăng nhập và các trang dùng layout tương ứng | Khi sửa cần kiểm tra layout/stylesheet thực sự nạp trên trang |
| [Shared UI][I12] | `min-width:0` cho container, focus-visible, bảng cuộn, menu hẹp, dialog | Hành vi responsive và bàn phím dùng chung; chưa phải chứng nhận accessibility toàn hệ thống |

| Thành phần | Source | Hành vi và ràng buộc |
| --- | --- | --- |
| Khung/menu | [_AdminLayout][I01], [JS][I09] | Có skip link, trạng thái trang hiện hành và điều khiển menu hẹp; giữ menu theo quyền hiện hữu |
| `sm-table` | [TagHelper][I06], [CSS][I12] | Render vùng có `role=region`, nhãn, `tabindex=0`; bảng rộng tối thiểu `40rem`, cuộn ngang trong vùng; không che overflow của cả document |
| `sm-field` | [TagHelper][I07] | Nhãn liên kết với control; dùng cùng control/model binding Razor hiện hữu |
| Thông báo | [UiNotice model][I08], [partial][I03] | Phân loại nội dung và dùng alert/status phù hợp; không tự biến thông báo UI thành bằng chứng nghiệp vụ thành công |
| Xác nhận | [Dialog partial][I04], [JS][I09] | Native dialog với `showModal`, có fallback `window.confirm`; giữ validation và submitter của form; antiforgery vẫn nằm trong form server |
| Bảng lọc/phân trang/báo cáo | [CSS][I12] | Nút/bộ lọc wrap; report metrics một cột ở ≤767 px, hai cột ở 768–1199 px; chart rộng cuộn riêng |

Menu hẹp dùng breakpoint `620px`. JS mới đặt trạng thái đóng ban đầu trên mobile; Escape trong menu đóng và trả focus về toggle. Trong CSS, nhiều điều khiển mobile/dialog có chiều cao tối thiểu `44px`, focus có outline rõ, tiêu đề bảng giữ một dòng còn ô dữ liệu được ngắt từ. Đây là các thuộc tính đã đọc từ [JS][I09]/[CSS][I12], không tuyên bố đã audit đầy đủ mọi tiêu chí WCAG.

## 5. Ánh xạ mockup sang màn hình Razor

Tên SVG mô tả điểm xuất phát để so bố cục. Một SVG có thể tương ứng nhiều view; một view có thể bổ sung kiểm soát nghiệp vụ không có trong hình. Không gán mã màn hình SRS mới chỉ từ thứ tự tên tệp.

| Nhóm mockup | Source tương ứng tại bản được kiểm thử | Điểm cần giữ khi đối chiếu |
| --- | --- | --- |
| Đăng nhập `09_*` | [login.html][I63], [auth CSS][I21] | Giao diện đăng nhập hiện có; nút trong SVG không chứng minh tích hợp nhà cung cấp ngoài |
| Dashboard `01_*` | [Dashboard/Index][I62], [Reports/Dashboard][I49] | Nhóm chỉ số và chart bám dữ liệu/runtime hiện tại, không sử dụng số minh họa như số kinh doanh thật |
| Hàng hóa/sản phẩm `02_*` | [Products/Index][I38], [Management/Index][I39], [Details][I40], [Categories/Index][I41] | Tìm/lọc, dữ liệu dài và bảng quản trị theo source; không suy ra mọi thao tác của mockup đã được nghiệm thu |
| Nhập hàng `03_*` | [Purchasing/Index][I31], [Details][I32], [_PurchaseReceipt][I33] | Bảng danh sách/chi tiết và chứng từ in cùng nguồn dữ liệu |
| Khách hàng `04_*`, lịch sử `10_*` | [Customers/Index][I42], [Edit][I44], [History][I43]; [Inventory/History][I36] | Giữ lịch sử KH-05/BC-10; không mở lại cấu hình/điều chỉnh điểm ngoài scope |
| Khuyến mãi `05_*` | [Index][I45], [Form][I46], [Usage][I47], [Delete][I48] | Shared form/bảng và xác nhận phải giữ validation/quyền server |
| Đổi trả `06_*` | [Index][I52], [New][I53], [Preview][I54], [Receipt][I55], [RefundReceipt][I56] | Chỉ trình bày luồng trong scope; các nhánh CUT không được đưa lại từ SVG |
| POS `07_*`, giỏ `11_Gio_Hang.svg` | [Index][I24], [Checkout][I25], [Cash][I26], [Receipt][I27], [_PosSteps][I28] | Các bước giỏ/thanh toán/hoàn tất có trạng thái; giỏ rỗng không cho tiếp tục; lưu hóa đơn tách khỏi lựa chọn in |
| Báo cáo `08_*` | [Dashboard][I49], [Report][I50], [ReportDetail][I51] | Bảng, chỉ số, bộ lọc và chart cần đọc được ở màn hẹp; không suy chức năng từ hình minh họa |
| Tồn/cảnh báo bổ sung từ yêu cầu hiện hành | [Stock][I34], [Alerts][I35], [Thresholds][I37] | Cảnh báo tồn thấp đã có; hết hạn cần dữ liệu/backend riêng, xem mục 7 |
| Hóa đơn và danh sách phiếu | [Invoices/Index][I29], [Details][I30], [SlipList][I57], [SlipDetails][I58], [SlipPrint][I59] | Truy xuất chứng từ và bản in từ dữ liệu đã lưu; không tạo lại dữ liệu chỉ để in |

POS dùng [pos.css][I13]/[pos-flow.css][I14]; hóa đơn dùng [receipt.css][I15]/[invoices.css][I16]; đổi trả dùng [return-order.css][I19]/[return-lookup.css][I20]. Các stylesheet này cùng layout xác định kết quả, không chỉ một file theme.

## 6. Thiết kế chứng từ in — #114

| Loại | Source | Thuộc tính kiểm tra được từ code | Giới hạn nghiệm thu |
| --- | --- | --- | --- |
| K80 POS/in lại | [_ReceiptPaper][I05], [k80-print.css][I17], [POS Receipt][I27], [Invoice Details][I30] | `@page size:80mm 200mm`, margin 0; giấy có padding 3 mm; Arial 11 px, table 10 px; ẩn điều khiển khi in, lặp header và tránh ngắt hàng/khối tổng | Chiều cao 200 mm hữu hạn; đơn dài có thể phân trang. Không suy ra hỗ trợ cuộn vô hạn hoặc máy in thật |
| Phiếu nhập A4 | [_PurchaseReceipt][I33], [purchase-receipt.css][I18] | A4 dọc, lề 12 mm; bề rộng nội dung 186 mm; bản xem màn hình cuộn trong vùng riêng; tránh tách hàng/tổng/chữ ký | PDF/render phải được gắn đúng source và fixture; native dialog/driver cần bằng chứng riêng |
| Phiếu trả K80 | [Receipt][I55], [_SlipReceipt][I60], [SlipPrint][I59], [k80-print.css][I17] | Cùng khổ 80×200 mm; nội dung chứng từ tách khỏi nút điều khiển, giữ thông tin trạng thái và giá trị hoàn tiền; phiếu hoàn tất có xác nhận nhận tiền theo view tương ứng | Không coi render tự động là người dùng đã in thử hoặc reviewer đã đồng ý; chứng từ dài có thể phân trang |

Bằng chứng của #114 phải đọc cùng yêu cầu [in thử qua hộp thoại trình duyệt](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/114), không chỉ CSS. [Script kiểm tra PDF][I70], [bài test frontend][I68] và [workflow CI][I69] chỉ cho biết cách kiểm tra; kết quả chạy và giới hạn nằm trong báo cáo kiểm thử. Không tạo kết quả mới chỉ từ việc đọc test.

## 7. Responsive, CUT và phụ thuộc backend

[#193](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/193) yêu cầu tồn kho, cảnh báo và báo cáo dùng được từ 360 px, có bảng cuộn/thẻ và kiểm tra Chrome/Edge/Firefox. Các cơ chế ở mục 4 hỗ trợ yêu cầu đó. Số ca, viewport, browser version, ảnh và SHA đã chạy phải lấy từ hồ sơ kiểm thử, không dùng các kích thước canvas SVG để suy kết quả responsive.

Tại source kiểm thử, [StockOverviewController][I64] chỉ cảnh báo khi **ngưỡng tồn > 0 và số lượng tồn ≤ ngưỡng tồn**. `StockAlertRow` có định danh sản phẩm, số lượng, ngưỡng và nhà cung cấp gần nhất; [TonKho][I65], [SanPham][I66] và [CtPhieuNhap][I67] chưa có dữ liệu lô/HSD. Vì vậy phần hết hạn của #193 còn thiếu. [Đề xuất phụ thuộc expiry][D01] là **PROPOSED / NOT IMPLEMENTED / NOT APPROVED**; các ca EXP là **NOT RUN**. Chưa chốt schema, endpoint, ngưỡng ngày hoặc chính sách thời gian. Việc thay entity/migration phải theo [CONTRIBUTING §4.1][B01].

Phạm vi CUT được giữ như yêu cầu #254/BL-R06: không bổ sung UI KH-07, DT-03, DT-06; không mở lại DT-08/#253. [Customer History][I43] không còn form điều chỉnh KH-08 nhưng giữ lịch sử. [Returns Index][I52]/[New][I53] không còn liên kết Exchange; [Preview][I54] không hiển thị form Create ở nhánh NeedsApproval; luồng trả thường và dữ liệu lịch sử được giữ. View [Exchange][I61] còn trong source, cho thấy việc ẩn UI chưa tự khóa đường dẫn trực tiếp.

Các khóa server/direct route liên quan [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305) và [PR #307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307) chưa được tích hợp vào source kiểm thử nêu trên và còn chờ merge tại thời điểm biên soạn. Sau tích hợp cần kiểm tra lại trên SHA mới. Giữ lịch sử đóng góp #189 và dữ liệu KH-05/BC-10; không biến thay đổi giao diện thành xóa dữ liệu hoặc sửa nghiệp vụ không được giao.

## 8. Trách nhiệm review và phần còn lại

| Issue | Phạm vi của tài liệu/source | Hai reviewer theo issue | Chưa thể kết luận chỉ từ bộ tài liệu này |
| --- | --- | --- | --- |
| [#69](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/69) | Layout/menu, bảng, form, dialog, notification | Yến + Trung | Hai review, nghiệm thu bản tích hợp |
| [#112](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/112) | Giỏ, thanh toán, hoàn tất POS; đối chiếu mockup | Yến + Hoài | Xác nhận góp ý thiết kế và review nghiệp vụ/quyền |
| [#114](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/114) | K80, phiếu nhập, phiếu trả | Yến + Hoài | Hộp thoại in, thiết bị thật và chấp thuận bản in |
| [#193](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/193) | Tồn/cảnh báo/báo cáo responsive | Yến + Trung | Cảnh báo hết hạn, kiểm thử sau tích hợp và hai review |
| [#254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254) | Chương khảo sát và giao diện, ảnh/nguồn | Yến + Thăng | Bàn giao #13, review chương và ghép vào #257 |

Chủ việc frontend là Trang theo các issue. Bộ hồ sơ không ghi thay chữ ký, không tự đóng issue, không mở lại slides #162/#268. [README](README.md), [sổ bàn giao](trang-design-handoff-ledger.md), [manifest](trang-ui-source-manifest.json) và [chương báo cáo](../../10-final-report/trang-khao-sat-giao-dien-254.md) là các tài liệu để reviewer đọc cùng source và bằng chứng.

## Nguồn cố định theo commit

Các liên kết ký hiệu dưới đây được tạo cùng manifest từ đúng Git object; các link issue là nguồn yêu cầu và lịch sử, không phải source runtime bất biến.

[B01]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/CONTRIBUTING.md
[B02]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/analysis/survey-findings.md
[B03]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/analysis/problem-statement.md
[B04]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/analysis/source-traceability.md
[B05]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/survey-execution-record.md
[B06]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/validation/survey-validation.md
[B07]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/evidence-register.md
[B08]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/01-survey/survey-questionnaire.md
[B09]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/04-system-design/ui/QuickMart_UI.zip
[I01]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Shared/_AdminLayout.cshtml
[I02]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Shared/_Layout.cshtml
[I03]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Shared/_UiNotice.cshtml
[I04]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Shared/_UiConfirmDialog.cshtml
[I05]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Shared/_ReceiptPaper.cshtml
[I06]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Shared/UI/ResponsiveTableTagHelper.cs
[I07]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Shared/UI/FormFieldTagHelper.cs
[I08]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Shared/UI/UiNotice.cs
[I09]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/js/ui-components.js
[I10]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/admin-layout.css
[I11]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/smartmart-theme.css
[I12]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/ui-components.css
[I13]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/pos.css
[I14]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/pos-flow.css
[I15]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/receipt.css
[I16]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/invoices.css
[I17]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/k80-print.css
[I18]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/purchase-receipt.css
[I19]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/return-order.css
[I20]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/return-lookup.css
[I21]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/auth-rieng.css
[I22]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/site.css
[I23]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/storefront.css
[I24]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos/Index.cshtml
[I25]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos/Checkout.cshtml
[I26]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos/Cash.cshtml
[I27]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos/Receipt.cshtml
[I28]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Pos/_PosSteps.cshtml
[I29]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Invoices/Index.cshtml
[I30]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Invoices/Details.cshtml
[I31]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Purchasing/Index.cshtml
[I32]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Purchasing/Details.cshtml
[I33]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Purchasing/_PurchaseReceipt.cshtml
[I34]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Inventory/Stock.cshtml
[I35]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Inventory/Alerts.cshtml
[I36]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Inventory/History.cshtml
[I37]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Inventory/Thresholds.cshtml
[I38]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Products/Views/Products/Index.cshtml
[I39]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Products/Views/Management/Index.cshtml
[I40]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Products/Views/Management/Details.cshtml
[I41]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Products/Views/Categories/Index.cshtml
[I42]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Customers/Views/Customers/Index.cshtml
[I43]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Customers/Views/Customers/History.cshtml
[I44]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Customers/Views/Customers/Edit.cshtml
[I45]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Promotions/Views/Promotions/Index.cshtml
[I46]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Promotions/Views/Promotions/Form.cshtml
[I47]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Promotions/Views/Promotions/Usage.cshtml
[I48]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Promotions/Views/Promotions/Delete.cshtml
[I49]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Reports/Views/Reports/Dashboard.cshtml
[I50]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Reports/Views/Reports/Report.cshtml
[I51]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Reports/Views/Reports/ReportDetail.cshtml
[I52]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/Index.cshtml
[I53]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/New.cshtml
[I54]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/Preview.cshtml
[I55]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/Receipt.cshtml
[I56]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/RefundReceipt.cshtml
[I57]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/SlipList.cshtml
[I58]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/SlipDetails.cshtml
[I59]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/SlipPrint.cshtml
[I60]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/_SlipReceipt.cshtml
[I61]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Returns/Views/Exchange.cshtml
[I62]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Views/Dashboard/Index.cshtml
[I63]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/login.html
[I64]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Modules/Inventory/Controllers/StockOverviewController.cs
[I65]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/TonKho.cs
[I66]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/SanPham.cs
[I67]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/Data/Entities/CtPhieuNhap.cs
[I68]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.Frontend.cs
[I69]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/.github/workflows/qa-trang-frontend.yml
[I70]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/scripts/ci/verify-ui-print.py
[D01]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/c511b491b50ed7f80b4dc391aa58f7697bf94915/docs/04-system-design/ui/trang-expiry-alert-dependency.md
