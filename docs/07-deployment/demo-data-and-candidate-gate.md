# Dữ liệu demo PG17 và cổng tạo gói ứng viên

Phạm vi: phần việc Huy tại #103, #242, #244 và #264. Đây là quy trình tạo dữ liệu **giả lập** trên PostgreSQL 17 cô lập, kiểm chứng báo cáo, sao lưu/phục hồi và tạo gói ứng viên có điều kiện QA. **Release Gate vẫn HOLD**; tài liệu này không xác nhận đã deploy HTTPS, đổi mật khẩu Admin thực tế, áp migration trên Supabase hoặc hoàn thành các buổi demo sprint lịch sử.

## 1. Bộ dữ liệu có thể tái tạo

`tools/DemoData` chỉ nạp dữ liệu qua runner vào PostgreSQL 17 disposable do chính lượt chạy tạo. Guard loopback, prefix `smartmart_demo_` và `SMARTMART_DEMO_ISOLATED=1` vẫn áp dụng nhưng chưa đủ chứng minh isolation: loopback có thể là tunnel. Trước mọi schema/data write, tool còn xác minh container ID đang chạy, token ngẫu nhiên của lượt chạy khớp hash label, PGDATA nằm trên tmpfs và cổng loopback khớp Docker inspect. Marker được runner tạo riêng bằng `docker exec` vào đúng container ID, ràng buộc token, container, PostgreSQL `system_identifier`, thời điểm server start, data directory, tên/OID CSDL và issuer. Thiếu hoặc sai proof phải từ chối trước mutation. Tool vẫn từ chối schema `smartmart` đã có bảng và không reset/xóa dữ liệu.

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
bash scripts/ci/run-demo-rehearsal.sh 2026-11-29 artifacts/demo-rehearsal-<lan-chay-moi>
```

Thay `<lan-chay-moi>` bằng định danh riêng trước khi chạy. Script tạo container PostgreSQL 17 mới với PGDATA tmpfs, bind cổng ngẫu nhiên vào loopback và giữ ID do `docker create` trả về. Nó tạo ba CSDL riêng để nạp, restore và chạy lại từ trống; cuối cùng xóa CSDL và container. Chọn thư mục output mới cho mỗi lần chạy; script từ chối trộn evidence cũ/mới. Chỉ dùng entrypoint runner trên cho thao tác seed; không tự tạo marker để hợp thức hóa một CSDL có sẵn hoặc tunnel.

Reviewer có thể dùng lệnh `verify` chỉ đọc sau khi restore độc lập vào PG17 riêng. Cấp connection qua kênh cấu hình an toàn của shell; không ghi mật khẩu vào câu lệnh được lưu trong tài liệu hoặc Git:

```bash
dotnet build tools/DemoData/DemoData.csproj -c Release
# SMARTMART_DEMO_ISOLATED=1
# SMARTMART_DEMO_CONNECTION: loopback, Database=smartmart_demo_<ten-rieng>
dotnet tools/DemoData/bin/Release/net10.0/DemoData.dll verify 2026-11-29 artifacts/demo/verified.json
```

`verify` chỉ đọc dữ liệu và ghi báo cáo vào filesystem, không tạo schema, seed hay sửa ownership marker. Tool không tạo/drop CSDL; vòng đời các CSDL thuộc runner hoặc quy trình restore độc lập trên môi trường riêng của reviewer. Không dùng `verify` như bằng chứng đã xác minh quyền seed vào một CSDL khác.

## 3. Kiểm chứng và bàn giao backup

Workflow `QA demo data and restore` thực hiện:

1. Xác minh runner ownership trước mutation; chạy negative probes trong CSDL disposable và ghi `ownership.json` riêng. Sau đó nạp dữ liệu qua tool, đối soát hóa đơn, dòng hóa đơn, quỹ, thẻ kho, tồn; kiểm tra từng sản phẩm của BC-06 và các tổng BC-02/BC-03.
2. Thử nạp lần hai lên cùng CSDL: phải từ chối; đọc lại fingerprint để xác nhận không làm thay đổi dữ liệu.
3. Xác nhận từ chối host ngoài loopback, tên CSDL không thuộc demo và thiếu cờ xác nhận môi trường trước khi thử kết nối. Các probes ownership còn kiểm token/container/marker/server/database sai hoặc thiếu; trước/sau phải giữ nguyên catalog, dữ liệu canary và không tạo output seed.
4. Tạo `smartmart-demo-<ngay>-<SHA12>.dump` bằng `pg_dump -Fc --schema=smartmart`; ghi và kiểm SHA-256 trước restore.
5. Restore vào một CSDL trống khác bằng `pg_restore --exit-on-error --no-owner --no-acl`; chạy lại tool `verify`; so sánh toàn bộ JSON bao gồm fingerprint của 31 bảng và định nghĩa schema.
6. Nạp lại trên CSDL trống thứ ba; toàn bộ số liệu nghiệp vụ và báo cáo phải trùng. Salt mật khẩu và thời gian tạo bản ghi setup không được diễn giải là dữ liệu nghiệp vụ phải giống byte.
7. Xóa các CSDL, kiểm không còn tên `smartmart_demo_*`, xóa đúng container ID do lượt chạy tạo và ghi `cleanup.txt`. Tên container bị trùng không được coi là quyền sở hữu hoặc bị xóa. Nếu lệnh xóa lỗi/daemon mất kết nối thì cleanup chưa được xác minh và workflow phải lỗi; giữ mã lỗi ban đầu nếu bước chính đã lỗi.

`test-demo-cleanup.py` kiểm tra 8 tình huống sở hữu container, daemon lỗi và bảo toàn exit status bằng Docker mock, gồm chạy runner thật qua lỗi trùng tên và lỗi start. Đây là kiểm thử nhánh lỗi của cleanup; lượt CI Docker thật vẫn phải chứng minh seed/restore/cleanup thành công.

Kiểm tra cục bộ của RV308-03 đã chạy **16 ownership negative cases** cùng seed/restore/repeat trên PostgreSQL 17 thật; Docker inspect/exec được mô phỏng vì máy cục bộ không có Docker. `test-demo-ownership-preflight.py` còn kiểm **10 unsafe metadata cases** dưới Python `-O`, phải chặn trước mọi fixture call. Kết quả đó xác minh logic SQL/seed và từ chối mutation, chưa thay lượt hosted CI dùng Docker thật tại HEAD remediation. Không dùng evidence c4 cũ để nhận ownership proof mới.

Artifact `demo-seed-restore-<run_id>-<attempt>` gồm dump, `dump-SHA256SUMS.txt`, `source.json`, `restored.json`, `repeat.json`, `ownership.json`, log của các trường hợp từ chối, `result.json`, `cleanup.txt`, `provenance.json` và `SHA256SUMS.txt`. Ownership evidence chỉ chứa hash token, không ghi raw token hoặc mật khẩu. Để riêng ownership metadata giúp JSON nghiệp vụ source/restored vẫn so sánh được toàn bộ. Đây là dump dữ liệu giả lập, phù hợp bàn giao kiểm chứng độc lập; không ghi dump thật/credential vào repo.

Reviewer tải ZIP, tính SHA-256 ZIP theo thông tin bàn giao, giải nén và chạy:

```bash
sha256sum -c SHA256SUMS.txt
sha256sum -c dump-SHA256SUMS.txt
```

Tiếp tục kiểm `source_head_sha`, `checkout_sha`, run/attempt; đối chiếu `source.json` và `restored.json`; kiểm `ownership.json`, `result.json` và `cleanup.txt`. Muốn thử restore độc lập, dùng PG17 riêng và CSDL mới `smartmart_demo_*`; không nhập dump này vào Supabase chung. Marker nằm ngoài schema `smartmart`, được tạo riêng tại đích bởi runner, không phục hồi/adopt từ business dump.

`--no-owner --no-acl` giới hạn kết quả ở phục hồi dữ liệu/định nghĩa schema baseline. Ownership, ACL, RLS TO-BE, triển khai migration và backup của dữ liệu demo thật trước bảo vệ vẫn cần quy trình #293/#242 và reviewer phù hợp. Trung còn phải xác nhận độc lập số liệu BC-02/03/06 tại #103.

## 4. Gói ứng viên bị chặn khi QA lỗi

Workflow `QA release candidate gate` **chỉ chạy qua `workflow_dispatch`** trên ref đã chọn. Nó gọi lại ba workflow ở cùng source SHA và cùng run/attempt:

- `SmartMart CI`: build, kiểm runtime PostgreSQL, hồi quy và xác minh TRX.
- `QA POS browser E2E`: browser thực, TRX và trace; lỗi test làm job thất bại.
- `QA demo data and restore`: dữ liệu demo và phục hồi như trên.

PR thông thường giữ một suite regression và một lượt ma trận 4 browser; job Python policy nhẹ kiểm logic gate, còn demo có PR trigger theo paths liên quan. Candidate không chạy tự động lần hai cho mỗi PR push. Muốn bàn giao candidate mới, owner chạy toàn workflow qua Actions trên đúng ref/source và lưu run ID; chưa chạy thì ghi **NOT RUN**.

Job `policy` kiểm **266 verdict cases**, mọi tổ hợp success/failure/cancelled/skipped của bốn gate, thiếu/malformed verdict và SHA sai. Bộ artifact validation có **15 unittest methods, 107 rejected artifact inputs**. Parser cũng đã kiểm ngoại tuyến ba ZIP c4 hợp lệ (2, 26 và 15 payload) qua adapter metadata; đây là kiểm tương thích artifact lịch sử, chưa là CI của policy mới. Các ca lỗi được kỳ vọng bị từ chối, không cố ý làm đỏ required check hoặc giả lập deployment.

Job `Package candidate after all QA gates` có `needs: [regression, browser, demo, policy]` và chỉ đi tiếp khi **cả bốn verdict là `success`**. Ngoài verdict, reusable job xuất artifact ID, ZIP digest và binding source/checkout/run/attempt cùng checksum provenance/manifest. Trước `dotnet publish`, `require-candidate-gates.py` dùng quyền `actions: read` tải bytes theo artifact ID từ GitHub API rồi kiểm:

- Artifact metadata thuộc đúng repository/run/source, tên và attempt dự kiến, chưa expired; số bytes và SHA-256 ZIP khớp API và output do job phát hành.
- ZIP không có đường dẫn nguy hiểm hoặc payload lặp; manifest đủ coverage, từng payload khớp SHA-256.
- Provenance khớp source SHA, checkout SHA, run ID và attempt hiện tại; base/PR đúng event thật. Với dispatch, `base_sha` hoặc `pull_request` có thể `null`, không gán provenance PR giả.
- TRX, browser và kết quả demo/cleanup chứng minh outcome hợp lệ của từng gate. Thiếu artifact/output, mismatch hoặc lỗi tải đều phải chặn package.

`candidate_evidence.py` thực hiện kiểm tra; `emit-candidate-evidence.py` xuất binding; `test-candidate-evidence.py` kiểm các trường hợp âm. Khi hợp lệ mới ghi `gates.json` với `qa_evidence` của từng gate: artifact ID/name, ZIP SHA, binding, provenance và toàn bộ payload SHA. Không lấy green check hoặc artifact khác SHA/run làm bằng chứng thay thế.

`run_attempt` phải khớp attempt hiện tại. Nếu chỉ rerun failed jobs nhưng gate thành công giữ artifact ở attempt trước, package bị chặn có chủ ý; cần rerun toàn workflow hoặc đủ các gate để cùng attempt. Concurrency của browser chứa tên workflow gọi, nên lượt độc lập và candidate không tự hủy nhau. Những policy tests không chứng minh GitHub đã nhận lệnh hủy thực hoặc một CD đã chặn deployment.

Artifact ứng viên gồm app publish, `gates.json`, provenance và manifest. `gates.json` giữ `release_gate: HOLD`, `deployed: false`. Không có bước deployment, deploy secret hoặc tự chạy migration trong workflow này.

[Index c4efad30](../06-testing/test-reports/evidence/README.md) giữ demo/candidate đã xác minh trước RV308-01/03; package đó không chứng minh policy/ownership mới. CI hosted và candidate dispatch ở HEAD remediation cần evidence mới trước review lại. [Handoff RV308-04/05/06/08](../06-testing/pr308-remediation-handoff-20261129.md) ghi owner, giới hạn và điều kiện retest còn mở.

Đây là cổng tạo gói phục vụ review và chuẩn bị triển khai. **#244 chưa được tuyên bố hoàn thành tiêu chí “test lỗi thì không deploy” trên một CD thực tế** cho tới khi pipeline triển khai được phê duyệt tại #242 sử dụng đúng cổng này và có bằng chứng fail/pass. Required checks/branch protection do chủ repo cấu hình; một workflow xanh không chứng minh nhánh đã được bảo vệ.

## 5. Điều kiện trước triển khai thực tế

Trung/Yến chốt phạm vi online/HTTPS và môi trường triển khai; duyệt SHA, migration/adoption, deployment role riêng, backup/restore, rollback, post-deploy smoke và Security Contract. Huy nối bước deployment được duyệt sau cổng QA, lưu URL/run và bằng chứng trường hợp lỗi bị chặn. Không chạy migration bằng runtime role hoặc khi ứng dụng khởi động; không tự đổi Release Gate từ HOLD.
