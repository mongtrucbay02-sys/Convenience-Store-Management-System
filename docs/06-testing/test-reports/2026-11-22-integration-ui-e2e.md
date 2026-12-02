# Tích hợp main/develop — Kiểm thử giao diện và luồng nghiệp vụ

> **Tài liệu lịch sử.** Nội dung ghi lại thời điểm hệ thống còn dùng MySQL (trước 24/11/2026). Từ PR #286 ứng dụng chạy PostgreSQL 17 (`docs/adr/ADR-003-chuyen-csdl-postgresql-supabase.md`); số liệu test, kiểu dữ liệu và câu lệnh MySQL trong tệp này không áp dụng cho bản hiện tại. *(Bổ sung 30/11/2026, F302-R03)* Ghi chú này chỉ áp dụng cho **kết quả chạy và chi tiết schema MySQL**. Yêu cầu nghiệp vụ và ca kiểm thử trong tệp vẫn có thể còn hiệu lực; muốn dùng làm bằng chứng phải chạy lại trên PostgreSQL 17. Phần nào trong tệp đã có bằng chứng PostgreSQL thì ghi rõ commit/run tại phần đó.

> **Trạng thái:** Đang review
>
> **Phụ trách:** #5 Nguyễn Tiến Trung · **Người duyệt:** Chưa có người duyệt độc lập
>
> **PR:** [#232](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/232) · **Cập nhật:** 2026-11-22
>
> **Căn cứ:** Mã nguồn và migration hiện hành; [hợp đồng API](../../04-system-design/api/API_CONVENTIONS.md); [schema tham chiếu](../../db/schema_v1.sql). Chưa xác nhận nghiệm thu theo toàn bộ SRS.
>
> **Có dùng AI:** Có — OpenAI Codex; xem [AI-TRUNG-001 đến AI-TRUNG-003](../../09-ai-usage/ai-usage-log.md).

## 1. Phạm vi và phiên bản

- Nhánh: `fix/integrate-main-develop-20261122`.
- Commit tích hợp `12b6415d3b6b169ce3ed454402ee94344ec6a76a`, có hai parent là develop `4b059d3f63f698cf478d97b49f0363c3727dd27f` và main `e5088ede89f400bad21cc8272a067be2dc37a8bd`.
- Commit sửa lỗi sau kiểm thử: **`963294287f579b39185455f2291d6cccdf52916b`**.
- Đã giải quyết 34 mục xung đột giữa hai đầu nhánh trên; giữ AUTH, `CuaHangDbContext`, cấu hình `CuaHang`, KM/BC và giao diện vận hành của develop; bảo toàn bộ tài liệu nhập từ main.
- Kiểm thử trình duyệt tập trung vào một luồng có dữ liệu kiểm soát: bán hàng → tích điểm → trả hàng; nhập hàng → tồn kho → báo cáo. Không tuyên bố mọi ngoại lệ của mọi module đều đã được thao tác thủ công.

## 2. Môi trường và kết quả tự động

Windows, .NET 10, MySQL Community **8.4.13 native**. Database test `cuahang_test_*` được tạo bằng migration thực, tách khỏi Aiven/database dùng chung. Tài khoản AD/TN và mọi dữ liệu trong ảnh đều là dữ liệu kiểm thử.

| Phiên bản | Hạng mục | Kết quả |
|---|---|---|
| `12b6415` | Build | 0 lỗi, 0 cảnh báo |
| `12b6415` | Toàn bộ test | 692 đạt, 0 lỗi, 0 bỏ qua |
| `12b6415` | HTTP smoke với đăng nhập thật | 37 kiểm tra đạt; gồm quyền AD/TN/anonymous và màn hình KM/BC/POS |
| `9632942` | Build | **0 lỗi, 0 cảnh báo** |
| `9632942` | Toàn bộ test | **697 đạt, 0 lỗi, 0 bỏ qua** |
| `9632942` | Hồi quy MySQL mới | 5/5 đạt: ba trường hợp mức giảm tối đa KM, bộ lọc BC, độ chính xác giá vốn BC-06 |

Hai lượt trên là các phiên bản khác nhau, không cộng tổng số test hoặc dùng HTTP smoke của `12b6415` như một lượt chạy HTTP lại đầy đủ tại `9632942`.

Codex đã dùng công cụ để chạy và thu thập kết quả; chưa có thành viên khác xác nhận độc lập. Chín file mã/test sửa trong `9632942` đã được đối chiếu hash với snapshot được build và kiểm thử trước khi commit.

## 3. Luồng đã thao tác qua trình duyệt

| Ca kiểm thử | Kết quả quan sát và đối chiếu |
|---|---|
| Đăng nhập/đăng xuất | TN và AD đăng nhập bằng mật khẩu, dùng cookie phiên thật; đăng xuất quay về trang đăng nhập; menu hiển thị theo vai trò |
| KH-02/POS-03 | Thêm khách tại quầy, tự gắn vào đơn; số điện thoại được che một phần ở danh sách/lịch sử TN |
| Bán và thanh toán | 2 sản phẩm × 25.000đ = 50.000đ; nhận 100.000đ, thừa 50.000đ; hóa đơn đã thanh toán hiển thị thành công |
| KH-06 | MySQL xác nhận tồn 20 → 18, điểm 0 → 5, chỉ một dòng lịch sử cộng điểm |
| Trả hàng | Trả 1 sản phẩm, nhập lại kho, hoàn 25.000đ; tồn 18 → 19, thu hồi 3 điểm, khách còn 2 điểm |
| Nhập hàng | Lập phiếu 5 × 12.000đ = 60.000đ; khi còn nháp tồn vẫn 19; xác nhận nhập thì tồn thành 24 |
| Giá vốn | Sau nhập, giá vốn bình quân lưu là 10.416,67đ; 24 × 10.416,67 = 250.000,08đ |
| BC-02/03/04/05 | Cùng doanh thu thuần 25.000đ; BC-02 gộp 50.000đ, giảm trừ 25.000đ; tiền mặt thu BC-05 là 50.000đ trước khoản hoàn |
| BC-06 | Sau sửa, giá trị tồn hiển thị 250.000đ, dòng tổng cộng khớp vị trí cột; tồn đầu 20 + nhập 6 − xuất 2 = tồn cuối 24 |
| BC-07 | 1 phiếu, 5 đơn vị, tổng giá trị nhập 60.000đ |
| BC-08 | Thuần 25.000đ, giá vốn hàng bán 10.000đ, lợi nhuận gộp 15.000đ, tỷ suất 60%; dùng giá vốn snapshot, không lấy giá vốn mới sau nhập |
| BC-12 | Tải Excel BC-07 từ trình duyệt; kiểm tra cấu trúc workbook và worksheet có dòng tổng 60.000đ; chưa xác minh giao diện Excel/in máy in thật |
| Ngoại lệ ngày | Ngày đảo ngược và khoảng hơn 366 ngày có thông báo; kỳ không có dữ liệu khóa xuất; preset Hôm nay/Tháng trước không bị ngày cũ ghi đè sau sửa |
| Bộ lọc BC | Danh mục/nhà cung cấp có dữ liệu thực và giữ lựa chọn sau khi bấm Xem |
| KM-02 | Trước sửa tái hiện lỗi CHECK khi bỏ trống mức giảm tối đa; sau sửa tạo nháp thành công và không có dữ liệu dở dang từ lượt lỗi |
| Trang chủ | Kiểm tra trực quan ở desktop 1366×900 và mobile 390×844; hero và bốn ảnh sản phẩm tải được; lần đo mobile không tràn ngang |

## 4. Lỗi đã sửa và hồi quy

| Lỗi | Bản sửa |
|---|---|
| Admin mở POS bị 500 do dịch vụ tạm giữ chỉ nhận TN | Các action bán hàng chỉ nhận TN, trả 403 với AD; vẫn giữ action xem/in hóa đơn theo quyền hóa đơn |
| KM không nhập mức giảm tối đa ghi `0`, vi phạm CHECK MySQL | Adapter ghi `NULL` cho create/update; không thay CHECK hoặc migration |
| Dropdown BC chỉ có Tất cả | `ReportFilterService` đọc danh mục/NCC qua EF, gồm bản ghi lịch sử; đăng ký DI và nạp vào view |
| Footer BC còn ghi demo 60 ngày | Bỏ dòng thông tin đã lỗi thời |
| Chọn preset kỳ bị From/To cũ ghi đè | Form chỉ gửi ngày khi chọn Tùy chọn; giữ nguyên cách API xử lý ngày tường minh |
| BC-06 ghi 250.008đ do làm tròn giá vốn quá sớm | Giữ `decimal` qua phép tính tổng, chỉ làm tròn tiền khi hiển thị; sửa dòng tổng cộng lệch cột |

Test mới tại [PosPageAuthorizationTests.cs](../../../tests/ConvenienceStore.Web.Tests/PosPageAuthorizationTests.cs) và [ReportPromotionMySqlRegressionTests.cs](../../../tests/ConvenienceStore.Web.Tests/ReportPromotionMySqlRegressionTests.cs). Tổng 697 ca bao gồm các test cũ của những module khác.

## 5. Bằng chứng và cách kiểm tra lại

Xem [manifest bằng chứng](../evidence/2026-11-22/verification.json): số liệu TRX, các ca hồi quy và SHA-256 của log/TRX/ảnh. Raw TRX, log và các ảnh bổ sung được giữ cục bộ trong `outputs/ui-e2e-20261122/`; không đưa database dump, mật khẩu hoặc chuỗi kết nối thật vào repo.

Ảnh chọn lọc, đều dùng dữ liệu tổng hợp:

![Hóa đơn và điểm cộng](../evidence/2026-11-22/hoa-don.jpg)

![Lịch sử cộng và thu hồi điểm](../evidence/2026-11-22/lich-su-diem.jpg)

![BC-06 sau sửa giá trị tồn và dòng tổng](../evidence/2026-11-22/ton-kho-sau-sua.jpg)

Trên môi trường đã có MySQL test riêng và quyền tạo/xóa database, đặt `ConnectionStrings__CuaHangTest` bằng cấu hình test của người chạy rồi thực hiện ở gốc repo:

```powershell
dotnet restore .\tests\ConvenienceStore.Web.Tests\ConvenienceStore.Web.Tests.csproj
dotnet build .\tests\ConvenienceStore.Web.Tests\ConvenienceStore.Web.Tests.csproj --no-restore
dotnet test .\tests\ConvenienceStore.Web.Tests\ConvenienceStore.Web.Tests.csproj --no-build --no-restore --logger trx
```

Tiến trình test không được thừa hưởng cổng web cố định hoặc cấu hình môi trường từ script mở giao diện. Một lượt ban đầu bị nhiễm `ASPNETCORE_URLS` và chế độ Development đã có 60 lỗi; kết quả này được lưu riêng để chẩn đoán, không dùng làm kết quả nghiệm thu. Sau khi tách môi trường, đã chạy lại toàn bộ thành công. Không đổi code module khác để né lỗi do cách chạy đó.

## 6. Giới hạn và checklist PR

- **Ảnh khuyến mãi chưa hoàn thành:** form nhận URL nhưng adapter chưa lưu/đọc; schema hiện không có cột ảnh KM. Chưa thêm migration hoặc xác nhận chức năng này đạt.
- Trang chủ hiện có kệ hàng mẫu tĩnh, không phải danh mục truy vấn từ MySQL.
- Chưa nghiệm thu Aiven/staging, CI, email quên mật khẩu, QR hoặc mọi tình huống đồng thời bằng trình duyệt.
- Trang chủ mobile đã xác minh; lượt kiểm tra báo cáo mobile cuối bị ngắt kết nối công cụ, nên chưa xác nhận toàn bộ màn hình mobile đạt.
- Chưa in tới máy in vật lý. Không có người review/nghiệm thu độc lập.
- Các commit sửa của đợt này không đổi schema hay thêm migration; vẫn dùng migration có sẵn để tạo database test. Không xác nhận thay cho nhóm rằng mọi migration cũ đã được duyệt.
- Các sửa lỗi nhằm đưa hành vi về yêu cầu hiện có, không chủ đích thay đặc tả; chưa sửa hoặc phê duyệt SRS. Các quy tắc về dữ liệu lịch sử/nhãn hiển thị còn cần người review đối chiếu SRS đang có hiệu lực.

| Checklist | Trạng thái có bằng chứng |
|---|---|
| Tự chạy thử, build không lỗi | Đã thực hiện bằng công cụ, kết quả cục bộ như mục 2 |
| Có test | Có test tự động và test hồi quy MySQL |
| Đổi CSDL/migration | Không áp dụng cho các sửa mới; không đổi schema |
| Lệch đặc tả/cập nhật SRS | Không chủ đích đổi đặc tả; chưa cập nhật SRS, chờ reviewer đối chiếu |
| Tài liệu đúng vị trí/trạng thái | Báo cáo tại `docs/06-testing/`, trạng thái Đang review |
| Có dùng AI và ghi nhật ký | Đã ghi AI-TRUNG-001…003 |

## 7. Lịch sử thay đổi

| Ngày | Phụ trách | Nội dung |
|---|---|---|
| 2026-11-22 | #5 Nguyễn Tiến Trung; soạn bằng Codex | Tổng hợp kết quả đã chạy, bằng chứng và giới hạn; chờ review độc lập |

<a id="trang-ui-20261129"></a>

## 8. Bổ sung 29/11/2026 — Phần việc UI và báo cáo của Trang (PR #309)

**Trạng thái: SELF TEST PASS trong phạm vi dưới đây; human review, bàn giao và merge vẫn HOLD.** Huy yêu cầu hỗ trợ phần việc được giao cho Cao Huyền Trang; không thay assignee hoặc ghi thay xác nhận của Trang/người duyệt. Có dùng ChatGPT để sửa UI, viết kiểm thử và tổng hợp tài liệu; xem `AI-HUY-TRANG-UI-001` và `AI-HUY-TRANG-254-001` trong [nhật ký AI](../../09-ai-usage/ai-usage-log.md).

Các mục 1–7 ở trên giữ nguyên bằng chứng MySQL ngày 22/11. Mục này ghi một đợt **PostgreSQL 17 CI riêng, ngày 29/11**, không cộng kết quả hai đợt. Việc khôi phục và đóng gói hồ sơ để xuất bản không phải một lượt chạy lại build/test ứng dụng; log build đã khôi phục thuộc lần chuẩn bị trước đó tại nguồn `f6fa3c5`.

### 8.1. Phạm vi và phiên bản được kiểm thử

| Mục | Căn cứ |
|---|---|
| PR | [#309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309), đích `develop`; chưa merge |
| Nguồn ứng dụng đã chạy CI | [`f6fa3c524677673c6f40ab07519a7d0066032b83`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/f6fa3c524677673c6f40ab07519a7d0066032b83) |
| Base của các lượt chạy | [`b3159dd817cd17b0a67c9f93a713def62429344a`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/b3159dd817cd17b0a67c9f93a713def62429344a) |
| Chỉ mục bằng chứng | [README](../evidence/2026-11-29/trang-ui/README.md), [sổ kiểm chứng](../evidence/2026-11-29/trang-ui/verification.json), [SHA256SUMS](../evidence/2026-11-29/trang-ui/SHA256SUMS.txt) |
| Ranh giới phiên bản | Commit tài liệu sau `f6fa3c5` không biến các lượt chạy cũ thành kết quả cho HEAD mới; review DOC/Word và review mã ứng dụng có bằng chứng riêng |

| Issue | Phần đã có bằng chứng | Giới hạn còn lại |
|---|---|---|
| [#69](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/69) | Thành phần UI chung, menu mobile, thông báo, bảng cuộn và hộp xác nhận | Chờ review thiết kế/nghiệm thu độc lập |
| [#112](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/112) | POS giỏ hàng, checkout, tiền mặt, hoàn thành và trạng thái in | Chưa xác nhận khớp mockup được duyệt hoặc bàn giao |
| [#114](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/114) | In media và PDF K80/A4 trong phạm vi fixture | Hộp thoại in hệ điều hành và máy in thật NOT VERIFIED |
| [#193](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/193) | Responsive kho, tồn thấp, báo cáo và các trang liên quan | Cảnh báo hết hạn chưa triển khai; dữ liệu lô/HSD còn thiếu; EXP NOT RUN |
| [#254](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254) | Tổng hợp khảo sát/giao diện, truy vết nguồn và hồ sơ để review | Khảo sát vẫn SIMULATED; human acceptance/bàn giao chưa xác nhận |

Các điều khiển CUT trong KH/DT được kiểm tra theo phạm vi UI hiện hành. Guard backend tương ứng còn ở [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305) (head `05a38051a3834c32765d7864b3e85afccbe3ffb7`) và [PR #307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307) (head `8861eff8fdeef535e507a36c41899d3597d73444`), đều chưa merge khi cập nhật hồ sơ. Ẩn điều khiển UI không chứng minh chặn gọi trực tiếp ở backend.

### 8.2. Môi trường và kết quả CI

Ubuntu 24.04, .NET 10, PostgreSQL 17 tạm trên CI; fixture tạo/xóa database riêng qua loopback và dùng dữ liệu tổng hợp. Các lượt này không ghi Supabase dùng chung. Workflow frontend chọn đúng Chrome/Edge đã cài hoặc Firefox; test không tự thay bằng trình duyệt dự phòng. Xem [workflow tại nguồn đã kiểm thử](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/.github/workflows/qa-trang-frontend.yml) và [provenance frontend](../evidence/2026-11-29/trang-ui/chrome/provenance.json).

| Hạng mục | Lượt chạy | Kết quả tại nguồn `f6fa3c5` |
|---|---|---|
| SmartMart CI | [46258695000](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695000) | SUCCESS; regression **904/904 Passed**, 0 failed, 0 skipped |
| QA Trang frontend | [46258695004](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695004) | SUCCESS; Chrome **158.0.8127.88**, Edge **158.0.4370.45**, Firefox **146.0.1**: mỗi trình duyệt 1 test Passed, 108 quan sát bố cục |
| QA POS browser E2E | [46258695072](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695072) | SUCCESS; **1/1 Passed** |
| QA ACL/RLS fixture isolation | [46258695042](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695042) | SUCCESS; không suy thành xác nhận staging hoặc quyền trên Supabase chung |
| QA NFR isolated benchmark | [46258695080](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258695080) | SUCCESS; phạm vi benchmark cô lập của workflow |
| DB schema and secret guard | [46258694992](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46258694992) | SUCCESS; không thay phê duyệt schema/nghiệp vụ |

**108 quan sát bố cục là 27 trạng thái trang × 4 chiều rộng 360/768/1366/1920 px, cùng cao 900 px; không phải 108 test độc lập.** Mỗi JSON có 122 bản ghi: 108 quan sát bố cục và 14 bản ghi kiểm tra hành vi/in. Ba JSON [Chrome](../evidence/2026-11-29/trang-ui/chrome/frontend-observations.json), [Edge](../evidence/2026-11-29/trang-ui/msedge/frontend-observations.json), [Firefox](../evidence/2026-11-29/trang-ui/firefox/frontend-observations.json) giữ từng quan sát, phiên bản trình duyệt và giới hạn. Không cộng các quan sát vào 904 test regression.

### 8.3. Hành vi đã kiểm tra và đối soát

| Nhóm | Bằng chứng và giới hạn |
|---|---|
| Luồng POS thật | Đăng nhập bằng form thật, thêm hàng, checkout, nhập tiền mặt, xác nhận và hoàn thành qua UI; kiểm tra prompt in/không in. Giỏ rỗng khóa thao tác thanh toán. |
| Route và responsive | Các trang GET được quan sát phải trả HTTP 200 và giữ đúng route cuối, tránh coi trang login/redirect là màn đích. Kiểm tra document không tràn ngang; vùng bảng/biểu đồ cuộn có chủ đích được giữ riêng. Không ghi nhận lỗi JavaScript trong lượt chạy. |
| Vai trò | Menu Admin, Thu ngân và Kho theo phạm vi test; API báo cáo trả 403 cho Thu ngân/Kho. Không suy kết quả này thành kiểm tra mọi endpoint của hệ thống. |
| Menu, bảng và xác nhận | Ở 360 px, mở/đóng menu bằng Escape; vùng bảng có nhãn, focus và cuộn bằng phím. Hủy/Escape đóng hộp xác nhận, trả focus và không đổi ngưỡng 20; đồng ý gửi POST thật có antiforgery, chỉ sản phẩm được chọn đổi sang 99. |
| KH-08 | Form chỉnh điểm thủ công bị ẩn; hai bảng lịch sử mua hàng/biến động điểm còn hiện. Khách fixture chưa có lịch sử; ảnh chỉ chứng minh cấu trúc và trạng thái rỗng, không chứng minh lịch sử có dữ liệu. Guard backend chờ PR #305. |
| DT-03 / DT-06 | Ẩn đường dẫn đổi hàng; preview DT-02 bình thường giữ form, token xác nhận và checkbox tiền mặt bắt buộc. Preview ngoại lệ không có form hoàn thành/token, không tạo phiếu trả hoặc thay quỹ. Guard gọi trực tiếp chờ PR #307. |
| DT-02 và in phiếu trả | Phiếu đã lưu được tạo bằng service sản xuất, sau đó trình duyệt mở danh sách/phiếu in. Đây chưa phải E2E nhập và submit toàn bộ form trả hàng. |
| Đối soát fixture | Sản phẩm chính sau nhập tồn 14; bán 1 × 20.000đ đưa tồn về 13, quỹ 1.020.000đ. Sau trả qua service: tồn 14, quỹ 1.000.000đ, đúng một hóa đơn và một phiếu trả. Các preview không ghi phiếu trả/quỹ. |

Các assertion, dữ liệu và thao tác trên nằm trong [PostgreSqlRuntimeTests.Frontend.cs tại `f6fa3c5`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.Frontend.cs). Xem ảnh chọn lọc trong [screenshots](../evidence/2026-11-29/trang-ui/screenshots/); dữ liệu trong ảnh là tổng hợp.

### 8.4. Mẫu in K80/A4

| Tài liệu | Chrome | Edge | Phạm vi đối chiếu |
|---|---|---|---|
| `pos-k80.pdf` | 1 trang; 80,0947 mm | 1 trang; 80,0947 mm | Hóa đơn từ giao dịch UI vừa hoàn thành |
| `invoice-reprint-k80.pdf` | 1 trang; 80,0947 mm | 1 trang; 80,0947 mm | In lại hóa đơn đã lưu; điều khiển chỉ dùng trên màn hình không xuất hiện trong bản in |
| `return-k80.pdf` | 1 trang; 80,0947 mm | 1 trang; 80,0947 mm | Phiếu trả đã lưu qua service như giới hạn ở mục 8.3 |
| `purchase-a4.pdf` | 4 trang; 209,88865 mm | 4 trang; 209,88865 mm | 35 dòng, tổng 70 đơn vị/350.000đ; có dòng cuối `UI-035` |

[JSON Chrome](../evidence/2026-11-29/trang-ui/chrome/print-verification.json) và [JSON Edge](../evidence/2026-11-29/trang-ui/msedge/print-verification.json) ghi số trang, khổ và kiểm tra text; [PDF gốc](../evidence/2026-11-29/trang-ui/print/) cho phép review trực tiếp. [Bộ kiểm tra PDF tại nguồn f6](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/f6fa3c524677673c6f40ab07519a7d0066032b83/scripts/ci/verify-ui-print.py) xác minh có nội dung, đúng khổ, không lọt điều khiển màn hình, hóa đơn một mặt hàng không tách footer sang trang riêng và phiếu nhập dài có dòng cuối. Các giá trị tổng, tiêu đề lặp và vùng ký trên phiếu nhập cần đọc cùng PDF/fixture, không diễn đạt tất cả là assertion của script này.

Đợt sửa trước nguồn f6 đã xử lý footer in lại bị tách trang, ngắt dòng mã hàng/VNĐ và tiêu đề bảng lịch sử khách hàng bị dồn. Việc đọc ảnh/PDF bằng trợ lý là QA kỹ thuật, chưa thay review thiết kế của con người. **Firefox chỉ kiểm tra print media; không có PDF Firefox trong bộ này. Hộp thoại in hệ điều hành và máy in K80/A4 vật lý NOT VERIFIED.**

### 8.5. Nguồn artifact, tính toàn vẹn và khôi phục hồ sơ

| Artifact CI | ID | Run |
|---|---|---|
| Regression | `15309122097` | `46258695000` |
| Frontend Chrome | `15309007175` | `46258695004` |
| Frontend Edge | `15308589167` | `46258695004` |
| Frontend Firefox | `15308918412` | `46258695004` |
| POS browser | `15308549368` | `46258695072` |

[Sổ kiểm chứng](../evidence/2026-11-29/trang-ui/verification.json) phân biệt kết quả xác minh artifact đã ghi nhận trước đó và các bước khôi phục hiện tại. Hồ sơ gốc đối chiếu digest ZIP, manifest payload, đường dẫn an toàn, `source_head_sha`/`checkout_sha`/PR/run, số đếm TRX với từng kết quả và tính toàn vẹn trace. Khi khôi phục, 44 file bằng chứng gốc được đối chiếu Git blob SHA; artifact regression được tải lại và kiểm tra ZIP/TRX. Không coi khôi phục file là chạy lại ứng dụng hoặc test.

Raw TRX regression có SHA-256 `4b3b4fd64ab55b9566ee456152d32046572afb86a33020a95c1ea97f56efc2ee`. Repo giữ [904 kết quả đọc được](../evidence/2026-11-29/trang-ui/regression/results.json), chỉ gồm các trường `test_id`, `class`, `method`, `outcome`, `duration`; không xuất bản raw TRX regression, tham số, stdout, stack trace hoặc dữ liệu môi trường. File `artifact-SHA256SUMS.txt` ở từng thư mục con mô tả artifact CI đầy đủ, có cả payload không được chọn đưa vào Git; [SHA256SUMS.txt cấp bộ bằng chứng](../evidence/2026-11-29/trang-ui/SHA256SUMS.txt) áp dụng cho các file thực sự được xuất bản.

Theo metadata của các artifact đã thu thập, regression/POS hết hạn ngày 06/12/2026 UTC, frontend ngày 13/12/2026 UTC. Bản chọn lọc trong Git vẫn có thể review; khi cần chạy lại, dùng workflow tương ứng tại đúng source SHA trên PostgreSQL cô lập và lưu provenance mới. Không đưa connection string, mật khẩu hoặc database dump vào hồ sơ.

### 8.6. Các gate còn HOLD

- **Human review và bàn giao:** chưa có xác nhận của Trang, người review theo cặp, mockup được duyệt hoặc nghiệm thu bàn giao #13/#254. [Ma trận nghiệm thu](final-acceptance-matrix.md) giữ trạng thái review/merge PENDING.
- **Hết hạn ở #193:** mô hình hiện hành chưa có dữ liệu lô/HSD. [Đề xuất phụ thuộc](../../04-system-design/ui/trang-expiry-alert-dependency.md) là **PROPOSED / NOT IMPLEMENTED / NOT APPROVED**; EXP-01…06 **NOT RUN**. Ngưỡng ngày, múi giờ và cách xử lý HSD chưa biết chưa được quyết định; cần chủ sở hữu schema/backend theo `CONTRIBUTING.md` §4.1.
- **Guard backend CUT:** PR #305/#307 chưa tích hợp. Sau khi tích hợp phải cập nhật kỳ vọng theo response guard thật và chạy lại test liên quan, đặc biệt preview ngoại lệ; không hạ assertion để giữ kết quả xanh cũ.
- **In thật:** cần người dùng kiểm tra hộp thoại in và phần cứng K80/A4 trước khi xác nhận phạm vi đó đạt.
- **Báo cáo #254:** [phần đóng góp khảo sát/giao diện](../../10-final-report/trang-khao-sat-giao-dien-254.md) giữ nhãn SIMULATED, nguồn lịch sử và thiếu xác nhận bàn giao. CI ứng dụng không thay QA tài liệu hoặc nghiệm thu báo cáo cuối.

Theo [phạm vi #254 đã hợp nhất](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/254#issuecomment-7132920291), #113/#111/#72 là nguồn công việc đã gom; #70/#55/#54 chỉ là nguồn thiết kế lịch sử. Không mở lại CUT #189/#253 hoặc slides #162/#268 trong đợt này. **Bộ hồ sơ đã có bằng chứng để review; chưa đủ căn cứ tự xác nhận nghiệm thu, đóng issue, merge hoặc release.**
