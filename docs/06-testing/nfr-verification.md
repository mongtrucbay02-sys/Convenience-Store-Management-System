# NFR verification — Issue #264

## Trạng thái và nguồn tiêu chí

**Đã đo HTTP proxies; chưa nghiệm thu đầy đủ NFR theo SRS.** Nguồn mã/giới hạn: [SRS dự thảo 29/11 và crosswalk trên PR #301, SHA ecc72e4](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ecc72e43b37bd02a49f1105783c2d6a07a65c26b/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md), giữ tiêu chí v1.0.3. PR #301 còn open/unmerged, chờ final SRS/release review. Không lấy `NFR-02…07` SIMULATED hoặc thời gian chạy toàn bộ CI làm ngưỡng/số đo nghiệp vụ.

Mốc NFR lịch sử sau sửa RV304: source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, base `f102268690e5ae22a571c71e9c4a887ab2258ca9`; [run 46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720), **1/1 PASS chạy benchmark**. [Artifact 15274599301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720/artifacts/15274599301) đã được tải/đọc và kiểm SHA256 `5bf1f527d6cb466c1a25bffb53d270dbbed2006120ad57e845552c9e679875c0`. Trạng thái raw JSON vẫn là `MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE`. Bằng chứng thuộc implementation SHA này; latest PR HEAD được theo dõi trong [rolling QA report](test-reports/2026-11-27-qa-regression.md), bảng final-head ở [PR #308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308) và [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264). Số đo lịch sử ở mục 3 thuộc đúng run ghi tại đó, không được gán cho run mới.

Bản mở rộng tại **c4efad30** đã có [CI NFR 46232366522 / artifact 15298463078](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366522/artifacts/15298463078): **1/1**, schema v2 **740 mẫu đo + 75 warm-up / 33 nhóm actor-operation**, 0 lỗi assertion. [Index bất biến](test-reports/evidence/README.md) và [xác minh raw statistics](test-reports/evidence/pr308-c4efad30-verification.json) giữ source/checkout/base/run/hash. Browser timing tại c4 có artifact riêng, không nằm trong ZIP 139b. Remediation RV308 sau c4 vẫn cần CI mới; không gán các kết quả này cho HEAD chưa chạy. [Đối chiếu nguồn SRS R1](test-cases/srs-reference-review-20261129.json): 9 BM/5 HN/3 TC giữ nguyên từng ô tại ecc72e4, PR301 vẫn open/unmerged.

## 1. HN: phần đã đo và phần còn thiếu

| Official ID | Tiêu chí được dẫn từ SRS | Proxy hiện có | Phần chưa được xác nhận |
|---|---|---|---|
| NFR-HN-01 | Gợi ý sản phẩm POS-01 ≤ 1 giây | HTTP GET `/Pos?search=…`, 5 warm-up + 30 mẫu, kiểm mã sản phẩm trong response | POS hiện dùng form GET/nút Tìm kiếm; chưa có gợi ý khi gõ để đo đúng keypress→render. Cần xử lý/chốt gap UI, staging và mạng thực. |
| NFR-HN-02 | Hoàn tất thanh toán POS-07 ≤ 2 giây | 30 POST checkout riêng; thêm 30 checkout trong workload đồng thời. Browser E2E còn ghi một mẫu/target từ final submit đến receipt visible + hai animation-frame callbacks. | Mẫu browser dùng fixture một sản phẩm, gồm overhead tự động hóa, không thay benchmark staging 1.000/10.000 hoặc loyalty/freeze cuối. |
| NFR-HN-03 | Dashboard/báo cáo BC-01…03 một tháng ≤ 3 giây | Giữ `/Dashboard` proxy; bổ sung BC-02/03 ở cả API và HTML, một tháng cụ thể UTC+7, kiểm tổng hóa đơn/số lượng/doanh thu/giảm trừ/total row | Dashboard hiện không nhận filter tháng; không gửi tham số bị bỏ qua rồi coi là phép đo tháng. Browser render, staging và BC-01 theo phạm vi SRS còn cần xử lý. |
| NFR-HN-04 | AUTH-05/SP-01/NH-07/POS-10 phân trang ≤ 2 giây/trang | Mỗi endpoint trang 1/2 có 5 warm-up + 30 mẫu: accounts API (20), Products (20), NhapHang (50), Invoices (20); kiểm chính xác ID/thứ tự/dữ liệu mỗi trang | AUTH-05 là API vì chưa có trang danh sách tài khoản tương ứng trong source; các trang HTML chưa đo browser render/staging. Proxy Kho lịch sử chỉ giữ để so sánh. |
| NFR-HN-05 | ≥ 5 người đồng thời: 3 TN, 1 NK, 1 AD; vẫn giữ HN-01…04 | Giữ 30 vòng × 5 GET lịch sử; thêm 10 vòng mixed: 3 TN tìm/checkout/receipt, NK danh sách nhập, AD báo cáo BC-02/03; raw samples theo actor/operation/endpoint/round và lỗi | Các workflow actor bắt đầu cùng vòng; không khẳng định mọi request con chồng lên nhau. HN-01/browser/staging/TO-BE và quy tắc nghiệm thu toàn bộ vẫn riêng. |

**Không có dòng HN nào được công nhận full SRS PASS chỉ từ benchmark này.** Workflow xanh chứng minh script hoàn thành, responses/assertions dữ liệu đạt và raw samples được tạo; script chưa áp dụng một statistical acceptance rule được reviewer duyệt.

## 2. Workload tái lập đã triển khai

Source: [PostgreSqlRuntimeTests.NfrBench.cs](../../tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.NfrBench.cs), workflow [qa-nfr-benchmark.yml](../../.github/workflows/qa-nfr-benchmark.yml), category `NFRBench`.

- GitHub Actions Ubuntu 24.04, .NET 10, PostgreSQL 17 riêng; 1.000 sản phẩm, 10.000 hóa đơn synthetic trải trên 180 ngày (xấp xỉ sáu tháng), sau đó 30 checkout tạo thêm hóa đơn.
- Năm phiên hoạt động riêng: 3 cashier, 1 warehouse, 1 admin. Dataset bổ sung 60 tài khoản chỉ phục vụ phân trang (tổng 65 tài khoản) và 101 phiếu nhập nháp; đây không phải 65 người dùng đồng thời. Hai trang có dữ liệu thật, kiểm ID/thứ tự và page size.
- Bản đo mở rộng có 30 checkout đơn lẻ + 30 checkout trong 10 vòng mixed; đối soát 10.060 hóa đơn, tồn sản phẩm 1 từ 1.000 xuống 960, sản phẩm 2/3 xuống 990, 60 giao dịch quỹ và số dư 2.200.000 đồng. Các snapshot hóa đơn/phiếu nhập ban đầu là fixture synthetic, không thay test luồng tạo chứng từ.
- Bộ benchmark dùng fixture PostgreSQL nghiệp vụ thông thường với kết nối admin trong môi trường cô lập. **Chưa phải benchmark dưới effective grants của login `smartmart_backend`.** Suite security riêng mới cung cấp AS-IS role evidence; không gộp hai kết quả.
- Raw JSON `nfr-http-proxies.json` và `nfr.trx` được upload riêng. Schema v2 giữ các key HN01…05 lịch sử, thêm `additionalMeasurements`, `perActorOperation`, `httpSamples`, `warmupSamples`, date range chính xác, seed revision, CPU/memory/runtime/PG và DB login. p50/p95 dùng nearest rank; báo cả failures và max, không lấy p95 thay mọi request.
- JSON ghi trong `finally`, phân biệt `completed`/`failureType`; sample có actor/role, endpoint, round, UTC start, thời gian monotonic, HTTP status, payload bytes và kết quả kiểm dữ liệu. Assertion kiểm nội dung chạy sau khi dừng timer; request chuẩn bị giỏ/nạp tiền nằm ngoài cửa sổ checkout nhưng vẫn tạo tải trong workload mixed.
- Không gửi workload đến shared Supabase; không dùng production PII. Runner hosted và mạng loopback không đại diện cấu hình triển khai.

Schema v2 ghi các metadata môi trường/seed/phạm vi kể trên; source/checkout/run/hash được cung cấp bởi workflow provenance và manifest. Nghiệm thu tiếp theo vẫn cần cấu hình staging, dataset được duyệt, runtime role thích hợp và convention thống kê được reviewer chấp thuận. Nếu ngưỡng quy định mọi request thì không thay bằng p95 mà bỏ qua max.

## 3. Số đo lịch sử đã kiểm tra — không phải số đo revision mới

Source `5325248f028af730008db64c2600cd0fd0c2cc62`; [run 46165517092](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092), [artifact 15271712153](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092/artifacts/15271712153), raw JSON + TRX. Đơn vị: millisecond.

| Proxy | Số mẫu | p50 | p95 | Max |
|---|---:|---:|---:|---:|
| HN-01 POS search HTTP | 30 | 105,4 | 131,3 | 140,7 |
| HN-02 checkout POST | 30 | 62,9 | 78,2 | 109,3 |
| HN-03 dashboard HTTP | 30 | 33,5 | 48,1 | 48,6 |
| HN-04 inventory HTTP | 30 | 24,3 | 33,2 | 34,7 |
| HN-05 5 phiên, gộp 30 vòng | 150 | 171,4 | 217,0 | 233,0 |

Đây là số đo quan sát, không phải phép chứng minh toàn bộ NFR-HN đạt. Không lấy kết quả rất nhanh trên loopback để suy ra browser/HTTPS/deployment cũng đạt.

### 3.1 Snapshot c4efad30 — HTTP proxy, không phải staging acceptance

Mỗi endpoint dưới có 5 warm-up + 30 mẫu. BC-02/03 từ **01–31/10/2026** UTC+7; assertion API/HTML khớp **1.736 hóa đơn/số lượng, 34.720.000 đồng doanh thu**, giảm trừ 0. Đã tính lại percentile từ raw samples theo nearest-rank. Nguồn: [NFR artifact và checksum](test-reports/evidence/README.md), [raw verification summary](test-reports/evidence/pr308-c4efad30-verification.json).

| Phép đo tại c4 | p95 (ms) | Max (ms) |
|---|---:|---:|
| Search submit HTTP | 163,20 | 187,14 |
| Checkout POST khách lẻ | 70,74 | 117,77 |
| BC-02 monthly API / HTML | 71,89 / 67,24 | 76,68 / 84,73 |
| BC-03 monthly API / HTML | 80,77 / 74,91 | 90,57 / 83,65 |
| AUTH-05 API trang 1 / 2 | 28,78 / 22,35 | 28,84 / 23,34 |
| SP-01 HTML trang 1 / 2 | 33,59 / 33,99 | 35,44 / 40,47 |
| NH-07 HTML trang 1 / 2 | 32,62 / 24,14 | 43,47 / 24,21 |
| POS-10 HTML trang 1 / 2 | 27,31 / 26,90 | 29,26 / 29,14 |

Mixed workload: 10 vòng, 3 TN/1 NK/1 AD, 110 mẫu; 30 mixed checkout + 30 receipt có ID10031–10060. Checkout p95/max theo ba TN: **175,63 / 160,57 / 133,07 ms** (mỗi actor 10 mẫu nên p95 nearest-rank bằng max). Tổng cả phần tuần tự: 60 checkout; assertions cuối xác nhận 10.060 hóa đơn, tồn 960/990/990, 60 cash entries, quỹ 2.200.000 đồng. Đó là assertion của test PASS tại source đã đối chiếu, không phải JSON dump của DB. Môi trường: Ubuntu24.04.5, .NET10.0.15, PG17.12, 4 logical CPU, fixture DB login postgres; process-memory field là test runner, không phải peak memory ứng dụng.

[RV308-05 handoff](pr308-remediation-handoff-20261129.md#3-rv308-05--nfr-và-tương-thích-theo-owner-module) giữ typeahead, browser/staging, BC-01 monthly contract, AUTH-05 UI, concurrent acceptance và thiết bị/in ở trạng thái chưa đủ nghiệm thu.

## 4. Security và các nhóm NFR khác

Đối chiếu đủ NFR-BM-01…09 từ SRS PR #301 với [regression 915/915 tại source 139b28dd](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442100/artifacts/15297933194). Các biến thể bên dưới được đếm từ TRX và đọc assertion; method liên quan Passed chưa đủ để tự nghiệm thu toàn bộ tiêu chí. [Mapping tên đầy đủ](test-cases/nfr-bm-method-evidence.json) giữ đúng source/run/artifact và giới hạn.

Tên class được viết tắt để bảng dễ đọc; tên method giữ nguyên: `TK` = `Auth.DichVuTaiKhoanTests`; `XT` = `Auth.DichVuXacThucTests`; `QT` = `Auth.QuyenVaTokenTests`; `QTTK` = `Auth.DichVuTaiKhoanQuanTriTests`; `PG` = `PostgreSql.PostgreSqlRuntimeTests`; `SP01/02/03` = `Modules.Products.Sp01ProductHttpTests` / `Sp02ProductHttpTests` / `Sp03ProductHttpTests`; `KH` = `CustomerRulesTests`. Tiền tố chung là `ConvenienceStore.Web.Tests`.

| Tiêu chí SRS | Method(s) có evidence | Biến thể thực tế Passed trong TRX | Phạm vi xác minh và giới hạn |
| --- | --- | ---: | --- |
| **NFR-BM-01** — Mật khẩu lưu dạng băm bcrypt hoặc tương đương, không lưu dạng rõ. | `TK.Tao_ThanhCong_HoatDong_BatBuocDoiMatKhau_MatKhauDaBam` | **1/1** | Đọc `mat_khau_bam` từ PG fixture, kiểm khác mật khẩu rõ và xác minh lại thành công. Source dùng ASP.NET Identity `PasswordHasher` qua `BamMatKhau`, không gọi đó là bcrypt. Bằng chứng trực tiếp cho luồng tạo tài khoản được kiểm; chưa phải audit mọi luồng lưu trữ/log. |
| **NFR-BM-02** — Tối thiểu 8 ký tự, có chữ và số, khác mật khẩu hiện tại. | `QT.QuyTacMatKhau_BrAuth04`; `XT.DoiMatKhau_KhongDatChinhSach_VaKhongKhop_BaoTungTruong`; `XT.DoiMatKhau_TrungMatKhauHienTai_422`; `XT.DoiMatKhau_ThanhCong_MatKhauCuHetDung_TatCoBatBuoc` | **8/8** = 5 + 1 + 1 + 1 | Năm input của rule gồm 2 hợp lệ, 3 bị từ chối; service kiểm mật khẩu yếu, nhập lại sai, dùng lại mật khẩu hiện tại và thay mật khẩu thành công. Các literal ví dụ SRS `abcdefg1` / `abcdefgh` / `1234567` chưa xuất hiện nguyên văn trong nhóm này; chưa có evidence giao diện đổi mật khẩu tương ứng. |
| **NFR-BM-03** — Sai liên tiếp 5 lần thì khóa 15 phút, hết hạn tự mở. | `XT.DangNhap_Sai4Lan_401_Lan5_KhoaTam15Phut`; `XT.DangNhap_DangKhoaTam_DungMatKhauVan423_KhongDoiBoDem`; `XT.DangNhap_HetKhoaTam_DungMatKhau_ThanhCong_BoDemVe0`; `PG.Auth_CreateLoginChangePasswordLogout_AndLockAfterFiveFailures` | **4/4** = 1 + 1 + 1 + 1 | Kiểm bộ đếm, khóa ở lần 5, mật khẩu đúng vẫn bị chặn (423), thời hạn còn 14–15 phút và đăng nhập được khi hết hạn. Nhánh hết hạn đặt timestamp trong CSDL cô lập; không phải lượt chờ thực tế 15 phút trên browser. |
| **NFR-BM-04** — Phiên hết hạn sau 30 phút không thao tác. | `XT.XacThucPhien_Qua30PhutKhongThaoTac_HetPhien_VaHuyPhien`; `XT.XacThucPhien_29Phut50GiayKhongThaoTac_VanConHieuLuc`; `XT.XacThucPhien_HopLe_TraNguoiDungVaGiaHan` | **3/3** = 1 + 1 + 1 | Kiểm 29 phút 50 giây còn hiệu lực, 31 phút bị hủy, hoạt động hợp lệ gia hạn mốc cuối. Dùng timestamp fixture/service; chưa kiểm bước browser trở về trang đăng nhập sau 31 phút như cách kiểm chứng SRS. |
| **NFR-BM-05** — Máy chủ kiểm quyền cho mọi yêu cầu theo ma trận actor–use case. | `QT.BangQuyen_DungMaTranDacTa`; `PG.ProductionHttp_LoginPermissionsPagesAndReports`; `SP03.RealSessionBlocksUnauthorizedCreation` | **17/17** = 8 + 3 + 6 | Tám ô ma trận quyền; HTTP production local với anonymous/AD/TN trên report/POS; sáu trạng thái actor bị chặn ở API tạo sản phẩm và trang Create. Có 403 trực tiếp khi đủ xác thực nhưng thiếu quyền. Đây là mẫu endpoint/actor được nêu, chưa chứng minh mọi yêu cầu trong toàn ma trận. |
| **NFR-BM-06** — Thông báo đăng nhập sai không phân biệt sai tên hay mật khẩu. | `XT.DangNhap_KhongCoTenDangNhap_401CungCauVoiSaiMatKhau` | **1/1** | So sánh trực tiếp `Message` của hai lỗi service và kiểm mã lỗi/401 cho tên không tồn tại. Chưa đối chiếu hai response HTTP hoặc hai thông báo được render trên browser. |
| **NFR-BM-07** — Chỉ Admin thấy giá vốn; danh sách khách hàng che một phần SĐT với Thu ngân; dữ liệu TN/NK không có trường giá vốn. | `SP01.SearchFiltersStockAndRoleProjectionUsePostgreSql`; `SP02.DetailAndHistoryRespectRoleAndRenderSafely`; `KH.CashierList_MasksPhone`; `PG.Customers_CreateEditDuplicateAdjustAndDelete_PreservesPointHistory` | **10/10** = 3 + 3 + 3 + 1 | Sáu ca HTTP theo AD/NK/TN che giá trị giá vốn và ẩn phần HTML; ba input mask SĐT và một ca đọc danh sách khách hàng từ PG có số đã che. **Khác biệt cần xử lý/chốt contract:** assertions hiện tại đòi property `giaVon` vẫn có nhưng là `null` cho TN/NK, trong khi SRS ghi “không có trường giá vốn”. Mask SĐT ở nhóm này là unit/service, chưa phải bằng chứng mọi response khách hàng với phiên TN. |
| **NFR-BM-08** — Mật khẩu tạm do Admin đặt lại chỉ hiển thị một lần; mở lại tài khoản không còn thấy. | `QTTK.DatLai_TuSinh_DatCoBatBuoc_HuyPhienCu_DangNhapDuocBangMatKhauTam` | **1/1 liên quan; 0 ca kiểm hiển thị lại** | Method chỉ kiểm reset trả mật khẩu tạm, hủy phiên cũ, mật khẩu cũ hết dùng và bắt buộc đổi ở lần đăng nhập sau. **Chưa kiểm** mở lại/refresh trang tài khoản hoặc response sau đó không lộ mật khẩu tạm; chưa đủ evidence cho tiêu chí hiển thị một lần. |
| **NFR-BM-09** — Bản triển khai trực tuyến dùng HTTPS; URL demo bắt đầu `https://`. | Chưa có method xác minh URL demo HTTPS trong TRX này. | **0 ca xác minh web HTTPS** | Chưa có URL triển khai và bằng chứng HTTPS web. `SupabaseSmokeTests.RemoteVerifyFull_PreservesConfiguredCaAndEnforcesSafeguards` chỉ kiểm policy TLS CSDL; secret scan ở source 139b28dd chỉ bổ sung kiểm cấu hình/source, đều không thay thế nghiệm thu HTTPS web. |


| Nhóm tiêu chí | Công việc để nghiệm thu | Trạng thái |
|---|---|---|
| NFR-BM | Map từng ID nguồn, role/session/CSRF/password/denied write; audit secrets; web TLS và DB TLS tách riêng | Một số probes có PASS; toàn nhóm chưa nghiệm thu |
| NFR-TV / NFR-TT | Map chính xác atomicity, rollback/concurrency, công thức/rounding và retained loyalty scope; đối soát DB | Có regression liên quan; thiếu per-criterion acceptance cuối |
| NFR-SD | Người dùng thực hiện tác vụ theo kịch bản/tiêu chí usability được duyệt | Chưa có UAT ký nhận |
| NFR-TC | Chốt browser/OS/thiết bị được hỗ trợ, chạy cùng tác vụ và ghi lỗi hiển thị/chức năng trên từng môi trường | Bốn target và 12 viewport POS đã PASS tại 139b trên Linux; chưa nghiệm thu toàn ứng dụng/OS/máy in hoặc stable-latest |
| NFR-BT / NFR-GH / NFR-PL | Lấy đúng yêu cầu SRS, gắn owner và evidence tương ứng; không suy đoán tiêu chí từ tên nhóm | Chưa có mapping/evidence đầy đủ |

HTTPS website (NFR-BM-09 theo crosswalk nguồn) khác PostgreSQL TLS `VerifyFull`. DB TLS không chứng minh certificate/redirect/cookie của web; #242 chưa có deployment evidence đầy đủ.

## 5. Tương thích NFR-TC — tiêu chí chính thức và phép kiểm tra

Nguồn trực tiếp: mục 5 trong [SRS dự thảo 29/11 tại PR #301, SHA ecc72e4](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ecc72e43b37bd02a49f1105783c2d6a07a65c26b/docs/srs/SRS_ban-cuoi_du-thao_29-11-2026.docx), tiêu chí TC giữ nguyên từ v1.0.3. SRS vẫn là bản đề nghị đang review; cần phân biệt nội dung “đã chốt” trong tài liệu với phê duyệt bản cuối của nhóm.

| Mã | Yêu cầu nguồn | Cách kiểm tra và evidence | Trạng thái nghiệm thu |
|---|---|---|---|
| NFR-TC-01 | Giao diện responsive, dùng được từ 360px đến 1920px; POS tối ưu từ 1366px. Responsive đã chốt, các kích thước là đề xuất trong SRS. | Browser test mở POS ở 360/1366/1920px; đo document/client width; nút thêm hàng phải hiển thị và nằm trong chiều ngang viewport; lưu screenshot từng kích thước; chạy thanh toán ở 1366px và đối soát PG17. | Đã có 4/4 browser và 12 viewport PASS tại c4efad30; [ledger](test-reports/evidence/pr308-c4efad30.json); 139b là snapshot trước receipt timing. HEAD remediation tiếp theo cần CI riêng. Chưa đại diện mọi màn hình, zoom, thiết bị cảm ứng hoặc khoảng chiều rộng liên tục. |
| NFR-TC-02 | Chrome, Edge, Firefox bản mới nhất; trạng thái đã chốt trong SRS. | Cùng method browser E2E chạy với Chrome channel `chrome`, Edge channel `msedge`, Firefox của Playwright; Chromium là môi trường đối chiếu thêm. Lưu browserVersion, Playwright version, OS, kiến trúc, ảnh và trace riêng từng engine/channel. | Đã chạy 4 target tại c4efad30; reviewer còn cần đối chiếu phiên bản với browser stable ở ngày chạy. Firefox Playwright là bản tương thích công cụ, không tự tuyên bố bằng Firefox stable mới nhất. Không suy ra Windows/macOS đã thử từ runner Linux. |
| NFR-TC-03 | Máy trạm không cần cài gì ngoài trình duyệt và driver máy in; trạng thái đã chốt trong SRS. | Chạy tác vụ từ một máy trạm sạch chỉ có browser, xác nhận không yêu cầu .NET/Node/PostgreSQL ở máy trạm; in thử K80 qua driver thực, ghi browser/OS/driver/máy in. Server và CI được phép có SDK/PG vì không phải máy trạm người dùng. | **NOT VERIFIED** đối với máy trạm sạch và máy in thực. Receipt HTML/ảnh/trace không thay evidence driver hoặc bản in giấy. |

Method: `PostgreSqlRuntimeTests.PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation(browserTarget)`; category `BrowserE2E`. Các tham số `chromium`, `chrome`, `msedge`, `firefox` là bốn lượt riêng, mỗi lượt sử dụng database loopback riêng do fixture tạo và xóa. CI phải cài cả bốn browser; thiếu browser, assertion thất bại hoặc lỗi setup đều làm test FAIL, không tự chuyển sang SKIP/fallback Chromium.

Artifact mới lưu `<target>-compatibility.json`, `<target>-pos-360.png`, `<target>-pos-1366.png`, `<target>-pos-1920.png`, `<target>-pos-receipt.png`, `<target>-pos-trace.zip` và `browser.trx`; `provenance.json`/`SHA256SUMS.txt` do workflow ghi. JSON có `completed`, số đo viewport, browser version và giới hạn phạm vi. Bản mở rộng có evidence riêng [run 46231442102, artifact 15297748936](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442102/artifacts/15297748936) , 4/4 PASS,source 139b28dd. Nó tách khỏi Chromium 1/1 của develop b3159dd8. Phép đo receipt thêm sau 139b có bằng chứng riêng tại c4efad30: [run 46232366493, artifact 15298646489](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366493/artifacts/15298646489), 4/4 PASS; Chromium282,60 ms, Chrome281,99 ms, Edge333,90 ms, Firefox347,46 ms. Mỗi browser chỉ một mẫu, không phải percentile hay staging acceptance. Không lấy artifact139b hoặc c4 để khẳng định source remediation mới đã chạy.

Nội dung này hoàn thiện phương pháp và tiêu chí báo cáo NFR-TC cho #245; không đánh dấu cả nhóm NFR-TC PASS khi còn thiếu browser/OS/máy in hoặc review.

## 6. Gate

[QA status](qa-acceptance-status-20261128.md) phân biệt sáu merge requirements RV304 với release HOLD. NFR proxy 139b28dd (artifact 15297359882) là lịch sử; schema v2 có CI riêng tại c4efad30 (artifact 15298463078). Remediation sau review RV308 cần CI ở source mới và [owner/retest plan](pr308-remediation-handoff-20261129.md). Latest-head checks tại PR308 chỉ xác nhận tính tái lập của contribution; acceptance NFR-HN/BM/TC và các nhóm còn lại cần phép đo đúng metric, source criteria và reviewer. Không tạo một “final report” khác ngoài rolling report.
