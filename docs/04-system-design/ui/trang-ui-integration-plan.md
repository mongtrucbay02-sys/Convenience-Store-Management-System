# Kế hoạch tích hợp giao diện Trang với guard KH/DT

**Ngày đối chiếu:** 29/11/2026. **Trạng thái:** kế hoạch đề xuất để Huy, Trang và owner module review; **NOT INTEGRATED**. Các ca tích hợp và in thủ công bên dưới đều **NOT RUN**. Tài liệu đáp ứng phần chuẩn bị bàn giao của F309-R01/R02/R06 trong [review PR #309][review309]; không xác nhận đã merge, chạy regression tích hợp, nghiệm thu phần cứng hay ký thay thành viên.

## 1. Nguồn và phạm vi của lần đối chiếu

| Nguồn | SHA đã đọc | Trạng thái tại lần đọc | Mục đích |
| --- | --- | --- | --- |
| PR #309 | [`dca85e758cedca05aae59f55b89c6b2ea268c2c0`][sha309] | PR hiện tại của Trang | Đối chiếu bốn view; tài liệu/evidence bổ sung trên nhánh này |
| Source ứng dụng của evidence UI | [`f6fa3c524677673c6f40ab07519a7d0066032b83`][sha-ui] | Snapshot lịch sử đã kiểm thử | Nguồn của bộ UI/PDF lưu trong repo; không phải SHA tích hợp #305/#307 |
| PR #305 | [`05a38051a3834c32765d7864b3e85afccbe3ffb7`][sha305] | OPEN, chưa merge; base `f102268690e5ae22a571c71e9c4a887ab2258ca9` | KH-08, CustomerPoints và view lịch sử |
| PR #307 | [`8861eff8fdeef535e507a36c41899d3597d73444`][sha307] | OPEN, chưa merge; base `b3159dd817cd17b0a67c9f93a713def62429344a` | DT-03/DT-06, controller/service và ba view |
| SHA tích hợp sẽ kiểm thử | **Chưa có — NOT INTEGRATED** | Chưa tạo hay merge nhánh tích hợp trong công việc này | Huy phải ghi SHA đầy đủ, head từng PR, base và run/artifact ID khi thực hiện |

Đã đọc metadata PR, diff và Git object của các SHA trên; không suy kết quả merge từ việc hai PR có trạng thái mergeable. Một head mới phải được đối chiếu lại. Các quyết định dữ liệu của #305/#306, D5, xử lý phiếu lịch sử và expiry thuộc owner tương ứng; kế hoạch này không phê duyệt hay triển khai chúng.

Phân công dựa trên [CONTRIBUTING tại SHA #309][contributing]: Trang phụ trách UI/in; Huy phụ trách tích hợp và QA; Trung phụ trách KH/KM/BC; Hoài phụ trách POS/DT; Yến phụ trách schema/migration và review được phân công. Phân công ở đây là đầu mối đề xuất thực hiện, **chưa phải xác nhận họ đã nhận hoặc hoàn thành việc**.

## 2. Quyết định tích hợp cụ thể cho bốn file

Đường dẫn trong bảng đều tương đối với `src/ConvenienceStore.Web/Modules/`. So sánh dùng toàn bộ nội dung file tại hai head, không chỉ danh sách changed files. Chưa thực hiện thử merge nên không gọi các khác biệt này là conflict đã được tái hiện.

| File | Khác biệt thực tế giữa các head | Kết quả cần giữ khi tích hợp | Owner giải quyết và kiểm tra |
| --- | --- | --- | --- |
| `Customers/Views/Customers/History.cshtml` | [#305][history305] và [#309][history309] đều bỏ form điều chỉnh điểm và giữ thông báo tạm khóa. #309 bổ sung hai `sm-table` có nhãn, class bảng và `scope="col"`; #305 vẫn dùng wrapper `overflow-x:auto`. | Giữ wrapper có nhãn và header của #309 **cùng** thông báo KH-08 tạm khóa; giữ vòng lặp hóa đơn/lịch sử điểm, liên kết `/Invoices/{id}` và trạng thái rỗng. Không tái tạo form `Adjust`; không thay controller/service/guard của #305 khi giải quyết view. | Trang giữ bố cục; Trung kiểm tra KH-05/KH-08 và dữ liệu lịch sử; Huy kiểm diff và route; Yến + Trung review phần shared UI. |
| `Returns/Views/Index.cshtml` | [#307][index307] và [#309][index309] **giống byte** ở hai head đã đọc. | Giữ một nút **Trả hàng** chỉ khi hóa đơn chưa hủy và có dòng `SoLuongConDuocTra > 0 && HopLe`; giữ copy ngoại lệ không thể trả, bảng và lý do. Không đưa lại Exchange hoặc liên kết lập phiếu chờ duyệt. | Trang + Hoài kiểm tra view; Huy chạy lookup hợp lệ/ngoại lệ/hóa đơn hủy ở SHA tích hợp. |
| `Returns/Views/New.cshtml` | [#307][new307] và [#309][new309] **giống byte** ở hai head đã đọc. | Giữ form POST `Preview`, binding `Request.*`, antiforgery của tag helper, số lượng/lý do/ghi chú/tình trạng/xử lý hàng; giữ cảnh báo danh mục cấm để số lượng 0 và E1 hàng ngừng kinh doanh. Không đưa lại liên kết DT-03. | Hoài sở hữu hợp đồng form/backend; Trang giữ khả năng đọc và thao tác trên mobile; Huy kiểm validation. |
| `Returns/Views/Preview.cshtml` | [#307][preview307] còn một câu ở `line.Exception`: “Ngoại lệ — cần quản lý duyệt.”; [#309][preview309] là “Ngoại lệ — không thể trả.”. Những phần còn lại giống nhau, kể cả nhánh `NeedsApproval` và form hợp lệ. | Giữ câu của #309 cho nhất quán CUT. Khi preview ngoại lệ còn được render, không có form `Create`, hidden confirmation token hay nút gửi chờ duyệt. Với giao dịch hợp lệ, giữ token, các dòng đã tính, checkbox `CashConfirmed` bắt buộc, POST `Create` và đường quay lại. Nếu guard tích hợp trả lỗi sớm, không bỏ guard để buộc view này xuất hiện. | Trang giữ wording/bố cục; Hoài xác nhận hành vi DT-02/DT-06; Huy tách test preview hợp lệ và test guard. Yến + Hoài review POS/in. |

**Bất biến xuyên suốt:** giữ UI responsive của #309, khóa server của owner module, dữ liệu đọc/in lịch sử và hợp đồng nghiệp vụ đang được review. Không áp dụng chọn toàn bộ “ours/theirs” cho controller/service; không giải quyết conflict bằng cách mở lại KH-08, DT-03 hay DT-06. Source của các file phụ trợ `sm-table`, CSS, guard và test phải nằm trong cùng SHA tích hợp, không chép view đơn lẻ rồi gọi đó là bản đầy đủ.

## 3. Trình tự tích hợp đề xuất

1. **Huy chụp lại head/base và trạng thái review của #305, #307, #309.** Owner xử lý các finding của từng PR theo phạm vi riêng. Đây không phải yêu cầu hoàn tất rollout D5 hoặc thử máy in thật trước khi merge riêng phần UI.
2. **Chuẩn bị nhánh/worktree tích hợp riêng từ base được nhóm chấp thuận.** Thứ tự đề xuất là guard KH #305, guard DT #307, rồi UI #309 để giữ rõ nguồn hợp đồng server và phần trình bày. Thứ tự này là phương án kiểm thử, không phải lệnh merge vào `develop`, phê duyệt ba PR hay quyết định triển khai. Nếu head/base đổi, Huy đối chiếu lại thay vì dùng SHA cũ trong bảng làm mặc định.
3. **Huy phối hợp Trang/Trung/Hoài xử lý bốn file theo §2.** Kiểm cả sự vắng mặt của `Exchange` action/view từ #307; không khôi phục chúng do #309 được xây trên base cũ. Ghi diff giải quyết và người review, bảo toàn các thay đổi ngoài bốn file của owner.
4. **Chốt một SHA tích hợp có thể tái tạo.** Trước khi chạy, Hoài/Trung/Huy ghi route, status, error code và vị trí guard thực tế theo §4; điều chỉnh test dựa trên source đã tích hợp. Một lần chạy phải ghi cùng SHA checkout cho ứng dụng, test và tài nguyên UI.
5. **Chạy ma trận §5 trên PostgreSQL 17 cô lập và bàn giao kết quả.** Lưu source SHA, base/heads, phiên bản trình duyệt, run ID, artifact ID/hash, snapshot trước/sau và ảnh phù hợp. Giữ bộ evidence f6fa3c5 nguyên trạng; thêm record mới, không đổi nhãn evidence cũ thành tích hợp.
6. **Reviewer/owner quyết định merge/release theo gate riêng.** Các ca chưa chạy vẫn ghi NOT RUN; release còn phụ thuộc nghiệp vụ/DB/QA/human acceptance. Tài liệu này không đóng issue và không thay review REQUEST CHANGES thành APPROVED.

## 4. Hợp đồng response: tách UI tại một SHA và guard đã tích hợp

[Frontend test hiện tại][frontend-test] dùng helper `SubmitReturnPreviewFrontendAsync` đòi HTTP 200 cho cả preview hợp lệ và preview ngoại lệ để quan sát view ẩn form. Điều đó kiểm tra UI tại f6fa3c5; không tự chứng minh route trực tiếp đã bị chặn ở backend. [Bộ evidence][evidence-ui] cũng nói rõ phiếu dùng để đọc/in được tạo qua service, chưa đi hết form DT-02 trong browser; các số lượng/tổng fixture in tại §6 lấy từ snapshot này.

| Hành vi | Source đã đọc và kỳ vọng hiện tại | Cách chuyển thành assertion trên SHA tích hợp |
| --- | --- | --- |
| KH-08 `POST /Customers/Adjust` | [#305 controller][customer-controller305] gắn `LockedFeature("KH-08")`; [attribute][locked-feature305] trả 403 với code `CHUC_NANG_DANG_KHOA` trước model binding/domain I/O. Service và CustomerPoints cũng thuộc phạm vi #305. | Dùng phiên admin hợp lệ để chứng minh khóa tính năng, kiểm status + code; thêm case gọi service theo test owner. Không dùng một lỗi chưa đăng nhập hoặc CSRF làm bằng chứng guard KH-08. |
| DT-02 hợp lệ: `POST /Returns/Preview` rồi `/Returns/Create` | [#307 controller][return-controller307] render preview khi hợp lệ; Create chuyển hướng sang `/Returns/Receipts/{id}`. [Service][return-service307] tính lại token, bắt xác nhận tiền mặt và dùng transaction. | Preview 200; bắt đúng response POST Create và Location/receipt, không chỉ status 200 cuối cùng sau redirect. API tương ứng có 201 khi tạo hợp lệ; không trộn với assertion MVC. |
| DT-06 ngoại lệ: quá hạn, danh mục cấm, vượt ngưỡng | Tại **đúng head #307 8861eff8** đã đọc, preview vẫn có thể trả 200. `CreateAsync` từ chối `NeedsApproval` bằng **422 / `DOI_TRA_NGOAI_LE_TAM_NGUNG`** trước cấp mã/ghi dữ liệu. [HTTP test của #307][http-test307] kiểm cả MVC/API với token hợp lệ. | Kỳ vọng snapshot này là preview 200 nhưng không có hành động tạo, và Create 422. Đây là source inspection, **chưa phải test tích hợp đã chạy**. Nếu owner đưa guard sớm trả **403** vào head tích hợp mới, Huy phải ghi source/contract mới và assert đúng 403 + mã lỗi; ca đó không còn dùng helper đòi 200 hay đòi heading preview. Không viết assertion “200 hoặc 403/422 đều đạt”. |
| DT-03 `GET /Returns/Exchange?invoiceId=...` | #307 bỏ action và view; HTTP test của #307 đòi **404** với phiên có quyền. | Đường dẫn trực tiếp không mở chức năng; giữ 404 khi hợp đồng tích hợp còn như snapshot này. Nếu owner đổi sang guard rõ ràng, lưu hợp đồng mới và assert chính xác; không phục hồi route để test cũ đạt. |
| DT-07 dữ liệu/phiếu lịch sử | Tra cứu/xem/in lịch sử được giữ; trạng thái `CHO_DUYET`/`DA_DUYET` có thể ảnh hưởng số lượng còn trả. Kế hoạch này không quyết định cách xử lý dữ liệu lịch sử đó. | GET chỉ đọc, vẫn theo phạm vi AD/TN của source tích hợp; không tự đổi trạng thái, xóa phiếu hay tạo một luồng duyệt mới để chuẩn bị fixture. Dữ liệu mô phỏng lịch sử chỉ được seed trong môi trường cô lập theo test owner. |

Không sửa backend của #305/#307 chỉ để giữ status mà test UI cũ mong đợi. HTTP 403, 422 và 200 mô tả các contract khác nhau; cần xác minh action, identity, token, body/code và dữ liệu trước/sau để biết đúng nhánh đã chạy.

## 5. Ma trận regression bàn giao Huy/Hoài trên SHA tích hợp

**Tiền điều kiện chung:** `integrated_sha = chưa có`; môi trường PostgreSQL 17 tạm, dữ liệu SIMULATED, kiểm tra fixture chỉ dùng loopback/cô lập theo CONTRIBUTING. Không seed, migration, ghi thử hoặc áp ACL/RLS trên Supabase dùng chung. Bộ này là kế hoạch cần triển khai/chạy sau tích hợp, không phải danh sách test đã thêm trong PR #309.

| ID | Ca và thao tác bắt buộc | Assertion và evidence cần lưu | Đầu mối; trạng thái |
| --- | --- | --- | --- |
| IT-01 | Lookup hợp lệ → New → nhập số lượng/lý do/tình trạng/`NHAP_LAI` → Preview → tick xác nhận tiền mặt → **bấm Hoàn tất phiếu trả trong browser**. | Preview 200; token không rỗng; POST Create và redirect đúng receipt; một phiếu `HOAN_TAT`, chi tiết/tiền hoàn lấy từ hóa đơn gốc; tồn và thẻ kho tăng đúng lượng, quỹ/ledger giảm đúng tiền, điểm theo snapshot chính sách được owner xác nhận. Không gọi service Create thay bước bấm form. | Huy chạy, Hoài kiểm nghiệp vụ, Trang kiểm UI; **NOT RUN** |
| IT-02 | Lặp luồng hợp lệ với `HUY`; E1 sản phẩm ngừng kinh doanh; biên ngày cuối/ngưỡng bằng chính sách. | `HUY` không tăng tồn, giá trị hủy đúng giá vốn gốc; E1 không tự thành ngoại lệ cần duyệt; biên dùng contract hiện hành. Lưu response + snapshot, không chỉ ảnh. | Huy + Hoài; **NOT RUN** |
| IT-03 | Form thiếu lý do/tình trạng/ghi chú khi `KHAC`, số lượng vượt còn lại, bỏ checkbox, token thiếu/cũ; thử POST trực tiếp với phiên/antiforgery hợp lệ để vượt HTML validation. | Browser hiện lỗi đúng; server từ chối theo 422/409 thực tế trong source, không tạo phiếu hoặc thay đổi tồn/quỹ/điểm. Tách 400 thiếu antiforgery và 401/403 quyền khỏi lỗi nghiệp vụ. | Huy + Hoài; **NOT RUN** |
| IT-04 | Ba fixture DT-06 độc lập: quá hạn, danh mục cấm, vượt ngưỡng. Thử lookup/New/Preview, rồi gửi trực tiếp MVC Create và API Create với token hợp lệ theo contract §4. | Không nút tạo/chờ duyệt/Exchange; nếu preview còn render thì không có form Create/token trong DOM. Assert chính xác status/code guard; snapshot nghiệp vụ trước/sau bằng nhau. Không có phiếu `CHO_DUYET` mới. | Huy + Hoài, Trang kiểm view; **NOT RUN** |
| IT-05 | Khách có lịch sử: mở History với dữ liệu và trạng thái rỗng; admin gọi trực tiếp KH-08; gọi lại các entry service do test #305 quy định. | Hai bảng có nhãn/header và dữ liệu đúng; không form Adjust. POST admin nhận 403/code khóa; balance và `lich_su_diem` không đổi. Giữ lookup/invoice links và đọc lịch sử hợp lệ. | Huy + Trung, Trang kiểm UI; **NOT RUN** |
| IT-06 | Direct route DT-03; các route Returns với chưa đăng nhập, sai vai trò/quyền và phiên hợp lệ; GET list/detail/print phiếu lịch sử trong phạm vi actor. | Exchange 404 tại contract 8861eff8; auth lỗi đúng contract riêng; DT-07 đọc được khi được phép, không lộ dữ liệu ngoài phạm vi; GET/reprint không ghi tiền/tồn/điểm. Không gán lỗi auth là PASS cho CUT. | Huy + Hoài; **NOT RUN** |
| IT-07 | Lặp submit, token cũ sau một lần trả, hai yêu cầu cạnh tranh cùng phần số lượng, partial return; tạo thất bại do hoàn tiền không thành công trong fixture. | Không trả/hoàn tiền/thu hồi điểm hai lần cho cùng phần số lượng; conflict/rollback theo service đã tích hợp. So sánh cả phiếu/chi tiết/tồn/thẻ kho/quỹ/ledger/điểm/counter; ghi kết quả từng nhánh. | Huy + Hoài; **NOT RUN** |
| IT-08 | Hóa đơn lịch sử có đủ/thiếu/0 điểm và hóa đơn mới sau freeze theo contract #305 đã được owner chấp thuận; đọc/in phiếu lịch sử. | Huy phối hợp Trung/Hoài xác nhận tính lại điểm, rollback, phần lịch sử và không mở KH-08. Đây là phụ thuộc tích hợp; không tự quyết policy freeze/seed B02 hay xử lý `CHO_DUYET`/`DA_DUYET`. | Huy + Trung + Hoài; **NOT RUN** |
| IT-09 | Chạy UI Chrome/Edge/Firefox ở 360/768/1366/1920 px, trọng tâm bốn view, menu/bảng/POS và trạng thái guard mới; xuất PDF Chrome/Edge. | Không tràn cả tài liệu, bảng cuộn trong vùng có nhãn, trường/nút đọc và dùng được; không JS error; CUT vắng mặt; PDF khổ/nội dung/total theo verifier hiện hành. Cập nhật số trạng thái thực chạy nếu guard thay trang, không tự sao chép số 27 × 4 của snapshot cũ. | Huy + Trang; **NOT RUN** |

### Snapshot để chứng minh “không có tác dụng phụ”

Với mỗi request bị chặn, ghi snapshot sau setup và trước request, so với snapshot ngay sau response trong cùng fixture cô lập. Phạm vi tối thiểu: `phieu_doi_tra`, `ct_phieu_doi_tra`, số lượng `ton_kho` và thẻ kho liên quan, `quy_tien_mat`, `giao_dich_tien_mat`, `khach_hang.diem_hien_co`, `lich_su_diem`, `bo_dem_chung_tu` của phiếu trả; giữ cả hóa đơn gốc và số lượng reserved không đổi. [Test PostgreSQL của #307][pg-test307] đã có mẫu snapshot counter/quỹ/ledger/điểm và kiểm phiếu/tồn để tái sử dụng, nhưng chưa chứng minh bộ kết hợp #305/#307/#309 đã chạy.

So sánh giá trị và các hàng liên quan, không chỉ đếm số phiếu. Không đưa secret, connection string, thông tin khách thật hoặc log môi trường vào artifact. Khi một ca chưa có contract được duyệt, ghi **BLOCKED + owner/issue**, không biến thành PASS và không tự tạo policy để chạy cho xong.

## 6. Kế hoạch in thủ công/native print — F309-R06

K80 hiện khai báo `@page { size: 80mm 200mm; margin: 0; }` trong [CSS K80][k80css]; đây là chiều dài trang hữu hạn để chứng từ dài phân trang. A4 trong [CSS phiếu nhập][a4css] khai báo portrait, margin 12 mm. PDF/print-media tự động chưa kiểm được hộp thoại in hệ điều hành, lựa chọn driver, vùng in thật, cắt giấy hoặc chữ trên giấy. Vì vậy cần người có máy in phù hợp thực hiện các ca dưới đây; không suy PASS từ PDF đã xuất.

**Đầu mối đề xuất:** Trang kiểm bố cục; Huy ghi môi trường/evidence; Hoài đối chiếu chứng từ POS/DT; Yến + Hoài review #114. Chỉ dùng fixture mô phỏng hoặc bộ dữ liệu thử được owner cho phép; không tạo giao dịch thật để có giấy in.

| ID | Thao tác bàn giao | Kết quả cần kiểm và cách lưu | Trạng thái |
| --- | --- | --- | --- |
| NP-01 | Trên Chrome và Edge desktop, mở hóa đơn POS vừa hoàn tất; bấm nút In, mở native print preview rồi Cancel. Làm tương tự reprint và phiếu trả. | Dialog mở từ nút đúng; chọn đúng printer/paper K80, ghi OS/browser/driver, scale/margins/header-footer thực tế; preview không có menu/sidebar/nút. Cancel không tạo hoặc lặp giao dịch; các giá trị không đổi. Ảnh dialog phải gắn source SHA và fixture ID. | **NOT RUN** |
| NP-02 | In thật K80: hóa đơn POS, hóa đơn in lại và phiếu trả; thêm fixture tên dài/nhiều dòng theo dữ liệu thử. | Ghi model máy, driver, cuộn giấy/printable width và cấu hình đã dùng. Đối chiếu đủ mã, dòng hàng, tiếng Việt, tiền/tổng, nhãn in lại và vùng ký/footnote phù hợp; không cắt ngang chữ/tổng, không in điều khiển web. Ghi ảnh toàn bộ tờ/cuộn và mọi trang tiếp theo; kiểm feed/cut thực tế, không chỉ trang đầu. | **NOT RUN** |
| NP-03 | In phiếu nhập A4 dài bằng Chrome/Edge, mở preview rồi in thật trên A4 portrait. | Với fixture hiện tại: đủ 35 dòng phân biệt, 70 đơn vị, 350.000 đồng, header bảng lặp và tổng/chữ ký đầy đủ. Kiểm trên mọi trang việc cắt chữ, dòng bị tách và lề; ghi số trang thực tế cùng scale/driver, không mặc định máy thật phải đúng bốn trang của PDF CI. | **NOT RUN** |
| NP-04 | Kiểm native print trên Firefox nếu nằm trong trình duyệt nghiệm thu của nhóm, với một K80 và A4 dài. | Ghi preview và giấy thật riêng cho Firefox; kiểm nội dung như NP-02/03. Snapshot CI hiện chỉ kiểm print media Firefox, nên chưa có native/PDF/giấy thật để suy diễn. | **NOT RUN** |
| NP-05 | In lại cùng chứng từ; hủy dialog; printer offline/hết giấy nếu bộ thiết bị cho phép thử có kiểm soát. | Bản in lại giữ snapshot nghiệp vụ; hủy/lỗi máy in không tạo thêm invoice/return, không hoàn tiền/tồn/điểm lần hai. Ghi rõ trạng thái “đã mở dialog” và “đã ra giấy”; không gọi mở dialog thành in thành công. | **NOT RUN** |

Cấu hình 100% scale, chọn đúng khổ và tắt header/footer của browser là **điểm bắt đầu để đối chiếu**, không phải cấu hình đã xác nhận cho mọi driver. Người chạy ghi cấu hình thực dùng và sai lệch. Không sửa CSS/backend hoặc nới tiêu chí nghiệp vụ chỉ để một driver ra giấy; lỗi phát hiện phải có ảnh, fixture và issue cho owner xử lý.

Thiếu phần cứng giữ mục native/device **NOT VERIFIED** và bàn giao trong #114/#264. Theo [F309-R06][review309], thử thiết bị thật là evidence release còn thiếu, **không tự nó là điều kiện chặn merge riêng thay đổi UI #309**. Kế hoạch này đáp ứng phần lập kế hoạch, chưa hoàn thành nghiệm thu in.

## 7. Ghi nhận sau khi thực hiện và xác nhận con người

Mỗi lần bàn giao bổ sung một record gồm: ngày; integrated SHA; base/head #305/#307/#309; người chạy; ca IT/NP; môi trường; expected/actual response; artifact/run/link/hash; kết quả PASS/FAIL/NOT RUN/BLOCKED; người review và phạm vi họ xác nhận. Không điền tên người chạy hoặc chữ ký khi chưa có bằng chứng.

| Yêu cầu còn chờ | Nơi/đầu mối theo dõi | Trạng thái trong tài liệu này |
| --- | --- | --- |
| F309-R01: Huy/Trang review phương án tích hợp; Trung/Hoài giữ hợp đồng owner | Kế hoạch này, #309 và QA #264 | Plan prepared; acceptance **PENDING**; integration **NOT INTEGRATED** |
| F309-R02: hoàn chỉnh DT-02 bằng browser trên source tích hợp | IT-01 đến IT-08; Huy/Hoài, Trung khi liên quan KH | **NOT RUN** |
| F309-R06: native print và thiết bị K80/A4 | NP-01 đến NP-05; #114/#264 | **NOT RUN / NOT VERIFIED** |
| F309-R05/R12: Trang xác nhận bộ source/design và đóng góp; Huy cung cấp bàn giao; Trang xác nhận nhận | [Sổ bàn giao](trang-design-handoff-ledger.md), #13 gộp vào #254 | Human acceptance **PENDING**; không suy từ issue đóng hoặc công việc của trợ lý |
| F309-R13: Thăng review nội dung học thuật #303/#254; review đúng cặp | #254/#257 và sổ bàn giao | **PENDING** |

[review309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309#pullrequestreview-6103016719
[sha309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/commit/dca85e758cedca05aae59f55b89c6b2ea268c2c0
[sha-ui]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/commit/f6fa3c524677673c6f40ab07519a7d0066032b83
[sha305]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/commit/05a38051a3834c32765d7864b3e85afccbe3ffb7
[sha307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/commit/8861eff8fdeef535e507a36c41899d3597d73444
[contributing]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/CONTRIBUTING.md
[history305]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/05a38051a3834c32765d7864b3e85afccbe3ffb7/src/ConvenienceStore.Web/Modules/Customers/Views/Customers/History.cshtml
[history309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/src/ConvenienceStore.Web/Modules/Customers/Views/Customers/History.cshtml
[index307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/src/ConvenienceStore.Web/Modules/Returns/Views/Index.cshtml
[index309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/src/ConvenienceStore.Web/Modules/Returns/Views/Index.cshtml
[new307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/src/ConvenienceStore.Web/Modules/Returns/Views/New.cshtml
[new309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/src/ConvenienceStore.Web/Modules/Returns/Views/New.cshtml
[preview307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/src/ConvenienceStore.Web/Modules/Returns/Views/Preview.cshtml
[preview309]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/src/ConvenienceStore.Web/Modules/Returns/Views/Preview.cshtml
[frontend-test]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.Frontend.cs
[evidence-ui]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/06-testing/evidence/2026-11-29/trang-ui/README.md
[customer-controller305]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/05a38051a3834c32765d7864b3e85afccbe3ffb7/src/ConvenienceStore.Web/Modules/Customers/Controllers/CustomersController.cs
[locked-feature305]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/05a38051a3834c32765d7864b3e85afccbe3ffb7/src/ConvenienceStore.Web/Shared/Security/LockedFeatureAttribute.cs
[return-controller307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/src/ConvenienceStore.Web/Modules/Returns/Controllers/ReturnOrdersController.cs
[return-service307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/src/ConvenienceStore.Web/Modules/Returns/Services/ReturnOrderService.cs
[http-test307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/tests/ConvenienceStore.Web.Tests/Returns/ReturnOrderHttpTests.cs
[pg-test307]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/8861eff8fdeef535e507a36c41899d3597d73444/tests/ConvenienceStore.Web.Tests/Returns/ReturnOrderPostgreSqlTests.cs
[k80css]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/k80-print.css
[a4css]: https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/src/ConvenienceStore.Web/wwwroot/css/purchase-receipt.css
