# Dữ liệu demo PG17 và cổng tạo gói ứng viên

Phạm vi: phần việc Huy tại #103, #242, #244 và #264. Đây là quy trình tạo dữ liệu **giả lập** trên PostgreSQL 17 cô lập, kiểm chứng báo cáo, sao lưu/phục hồi và tạo gói ứng viên có điều kiện QA. **Release Gate vẫn HOLD**; tài liệu này không xác nhận đã deploy HTTPS, đổi mật khẩu Admin thực tế, áp migration trên Supabase hoặc hoàn thành các buổi demo sprint lịch sử.

## 1. Bộ dữ liệu có thể tái tạo

`tools/DemoData` nạp dữ liệu vào CSDL mới, có tên bắt đầu bằng `smartmart_demo_`, chỉ chấp nhận `127.0.0.1`, `localhost` hoặc `::1`. Phải đặt `SMARTMART_DEMO_ISOLATED=1`. Tool từ chối schema `smartmart` đã có bảng, không reset/xóa dữ liệu và không hỗ trợ host dùng chung.

Với ngày chốt `2026-11-29`, bộ dữ liệu phủ 60 ngày **01/10–29/11/2026**:

| Thành phần | Giá trị thiết kế cần được kết quả thực thi xác nhận |
| --- | ---: |
| Danh mục / nhà cung cấp | 5 / 5 |
| Sản phẩm | 100 |
| Phiếu nhập đã xác nhận | 20, mỗi 15 ngày có một đợt nhập |
| Hóa đơn thanh toán | 120, hai hóa đơn mỗi ngày |
| Số dòng thẻ kho | 640 |
| Số lượng nhập / bán / tồn cuối | 40.000 / 480 / 39.520 |
| Doanh thu thuần BC-02 và BC-03 | 6.960.000 đồng |
| Quỹ mở / quỹ cuối | 1.000.000 / 7.960.000 đồng |

Phiếu nhập gọi `PurchaseReceiptService`. Mọi thay đổi tồn kho gọi `DichVuKho` trong transaction; ghi quỹ gọi `CashLedgerService`. Loader tạo trực tiếp snapshot hóa đơn giả lập để có lịch sử 60 ngày; vì vậy **đây không phải kiểm thử end-to-end của POS checkout**. POS checkout/browser tiếp tục được kiểm thử riêng trong bộ hồi quy và browser.

Không sửa lịch sử append-only và không vô hiệu hóa trigger. Trên CSDL cô lập mới, loader tạm đặt giá trị mặc định của thời điểm thẻ kho/quỹ trước các INSERT để tạo ngày giả lập, sau đó trả lại chính xác mặc định ban đầu. Tool kiểm tra fingerprint định nghĩa schema trước/sau và 17 trigger vẫn bật. Bằng chứng này không thay thế kiểm thử quyền runtime hoặc Security Contract TO-BE.

Tài khoản `demo_admin`, `demo_cashier`, `demo_warehouse` dùng mật khẩu giả lập duy nhất do người chạy đưa qua `SMARTMART_DEMO_PASSWORD` (ít nhất 16 ký tự). Không có mật khẩu mặc định trong source hoặc artifact. Workflow tạo ngẫu nhiên mật khẩu cho từng lượt; bản dump CI không dùng làm tài khoản triển khai thực tế. Nhà cung cấp sử dụng địa chỉ `example.invalid`; không có dữ liệu khách hàng thật. Không phát sinh điểm hoặc lịch sử điểm.

## 2. Chạy từ checkout sạch

Yêu cầu: Git, .NET SDK 10, Docker đang chạy, Python 3 và Bash. Không cần cấu hình Supabase, tài khoản dịch vụ hoặc credential triển khai.

```bash
git checkout <SHA-can-kiem-tra>
bash scripts/ci/run-demo-rehearsal.sh 2026-11-29 artifacts/demo-rehearsal
```

Script chỉ tạo container PostgreSQL 17 mới, bind cổng ngẫu nhiên vào loopback. Nó tạo ba CSDL riêng để nạp, restore và chạy lại từ trống; cuối cùng xóa CSDL và container. Chọn thư mục output mới cho mỗi lần chạy; script từ chối trộn evidence cũ/mới.

Trong môi trường PG17 cô lập đã tự chuẩn bị, có thể chạy tool trực tiếp. Dùng kênh cấu hình an toàn của shell để cấp các biến môi trường, không đặt mật khẩu thật vào câu lệnh lưu trong tài liệu hoặc Git:

```bash
dotnet build tools/DemoData/DemoData.csproj -c Release
# SMARTMART_DEMO_ISOLATED=1
# SMARTMART_DEMO_CONNECTION: loopback, Database=smartmart_demo_<ten-rieng>
# SMARTMART_DEMO_PASSWORD: mật khẩu giả lập duy nhất, tối thiểu 16 ký tự
dotnet tools/DemoData/bin/Release/net10.0/DemoData.dll seed 2026-11-29 artifacts/demo/source.json
dotnet tools/DemoData/bin/Release/net10.0/DemoData.dll verify 2026-11-29 artifacts/demo/verified.json
```

`seed` đòi CSDL trống. `verify` chỉ đọc dữ liệu và ghi báo cáo vào filesystem. Tool không tạo/drop CSDL; vòng đời các CSDL thuộc script runner hoặc người chạy trên môi trường cô lập của mình.

## 3. Kiểm chứng và bàn giao backup

Workflow `QA demo data and restore` thực hiện:

1. Nạp dữ liệu qua tool và đối soát hóa đơn, dòng hóa đơn, quỹ, thẻ kho, tồn; kiểm tra từng sản phẩm của BC-06 và các tổng BC-02/BC-03.
2. Thử nạp lần hai lên cùng CSDL: phải từ chối; đọc lại fingerprint để xác nhận không làm thay đổi dữ liệu.
3. Xác nhận từ chối host ngoài loopback, tên CSDL không thuộc demo và thiếu cờ xác nhận môi trường. Các trường hợp bị từ chối trước khi thử kết nối.
4. Tạo `smartmart-demo-<ngay>-<SHA12>.dump` bằng `pg_dump -Fc --schema=smartmart`; ghi và kiểm SHA-256 trước restore.
5. Restore vào một CSDL trống khác bằng `pg_restore --exit-on-error --no-owner --no-acl`; chạy lại tool `verify`; so sánh toàn bộ JSON bao gồm fingerprint của 31 bảng và định nghĩa schema.
6. Nạp lại trên CSDL trống thứ ba; toàn bộ số liệu nghiệp vụ và báo cáo phải trùng. Salt mật khẩu và thời gian tạo bản ghi setup không được diễn giải là dữ liệu nghiệp vụ phải giống byte.
7. Xóa các CSDL, kiểm không còn tên `smartmart_demo_*`, xóa đúng container ID do lượt chạy tạo và ghi `cleanup.txt`. Tên container bị trùng không được coi là quyền sở hữu hoặc bị xóa. Nếu lệnh xóa lỗi/daemon mất kết nối thì cleanup chưa được xác minh và workflow phải lỗi; giữ mã lỗi ban đầu nếu bước chính đã lỗi.

`test-demo-cleanup.py` kiểm tra 8 tình huống sở hữu container, daemon lỗi và bảo toàn exit status bằng Docker mock, gồm chạy runner thật qua lỗi trùng tên và lỗi start. Đây là kiểm thử nhánh lỗi của cleanup; lượt CI Docker thật vẫn phải chứng minh seed/restore/cleanup thành công.

Artifact `demo-seed-restore-<run_id>-<attempt>` gồm dump, `dump-SHA256SUMS.txt`, `source.json`, `restored.json`, `repeat.json`, log của các trường hợp từ chối, `result.json`, `cleanup.txt`, `provenance.json` và `SHA256SUMS.txt`. Đây là dump dữ liệu giả lập, phù hợp bàn giao kiểm chứng độc lập; không ghi dump thật/credential vào repo.

Reviewer tải ZIP, tính SHA-256 ZIP theo thông tin bàn giao, giải nén và chạy:

```bash
sha256sum -c SHA256SUMS.txt
sha256sum -c dump-SHA256SUMS.txt
```

Tiếp tục kiểm `source_head_sha`, `checkout_sha`, run/attempt; đối chiếu `source.json` và `restored.json`; kiểm `result.json` và `cleanup.txt`. Muốn thử restore độc lập, dùng PG17 riêng và CSDL mới `smartmart_demo_*`; không nhập dump này vào Supabase chung.

`--no-owner --no-acl` giới hạn kết quả ở phục hồi dữ liệu/định nghĩa schema baseline. Ownership, ACL, RLS TO-BE, triển khai migration và backup của dữ liệu demo thật trước bảo vệ vẫn cần quy trình #293/#242 và reviewer phù hợp. Trung còn phải xác nhận độc lập số liệu BC-02/03/06 tại #103.

## 4. Gói ứng viên bị chặn khi QA lỗi

Workflow `QA release candidate gate` gọi lại ba workflow ở cùng commit của PR:

- `SmartMart CI`: build, kiểm runtime PostgreSQL, hồi quy và xác minh TRX.
- `QA POS browser E2E`: browser thực, TRX và trace; lỗi test làm job thất bại.
- `QA demo data and restore`: dữ liệu demo và phục hồi như trên.

Job `policy` kiểm tra 266 tình huống của quy tắc chặn gói: mọi tổ hợp success/failure/cancelled/skipped của bốn gate, thiếu/malformed verdict, verdict không được công nhận và SHA sai. Các trường hợp lỗi được kỳ vọng bị từ chối; không cố ý làm đỏ required check hoặc giả lập rằng đã deploy.

Job `Package candidate after all QA gates` có `needs: [regression, browser, demo, policy]` và chỉ chạy khi **cả bốn kết quả là `success`**. `failure`, `cancelled` hoặc `skipped` ở browser/hồi quy/demo đều không tạo artifact ứng viên. Trước cả bước `dotnet publish`, `require-candidate-gates.py` xác minh lại verdict và so sánh checkout với source SHA đầy đủ; chỉ khi hợp lệ mới ghi `gates.json`. Không dùng kết quả của SHA cũ.

Concurrency của browser chứa tên workflow gọi, nên lượt browser độc lập và lượt browser bên trong candidate không tự hủy nhau. Kiểm tra policy là bằng chứng ở cấp cổng package; không diễn giải thành bằng chứng GitHub đã nhận một lệnh hủy thực hoặc CD thực tế đã chặn deployment.

Artifact ứng viên gồm app publish, `gates.json`, provenance và manifest. `gates.json` giữ `release_gate: HOLD`, `deployed: false`. Không có bước deployment, deploy secret hoặc tự chạy migration trong workflow này.

Đây là cổng tạo gói phục vụ review và chuẩn bị triển khai. **#244 chưa được tuyên bố hoàn thành tiêu chí “test lỗi thì không deploy” trên một CD thực tế** cho tới khi pipeline triển khai được phê duyệt tại #242 sử dụng đúng cổng này và có bằng chứng fail/pass. Required checks/branch protection do chủ repo cấu hình; một workflow xanh không chứng minh nhánh đã được bảo vệ.

## 5. Điều kiện trước triển khai thực tế

Trung/Yến chốt phạm vi online/HTTPS và môi trường triển khai; duyệt SHA, migration/adoption, deployment role riêng, backup/restore, rollback, post-deploy smoke và Security Contract. Huy nối bước deployment được duyệt sau cổng QA, lưu URL/run và bằng chứng trường hợp lỗi bị chặn. Không chạy migration bằng runtime role hoặc khi ứng dụng khởi động; không tự đổi Release Gate từ HOLD.
