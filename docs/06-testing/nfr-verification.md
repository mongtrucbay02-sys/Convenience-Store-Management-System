# NFR verification — Issue #264

## Trạng thái và nguồn tiêu chí

**Đã đo HTTP proxies; chưa nghiệm thu đầy đủ NFR theo SRS.** Nguồn mã/giới hạn: [SRS v1.0.3 crosswalk trên PR #301, SHA ff68536](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ff68536fd6e8fcae4fed20975c3fcd2487b66101/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md). PR #301 còn open/unmerged, chờ final SRS/release review. Không lấy `NFR-02…07` SIMULATED hoặc thời gian chạy toàn bộ CI làm ngưỡng/số đo nghiệp vụ.

Lượt NFR sau sửa RV304: source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, base `f102268690e5ae22a571c71e9c4a887ab2258ca9`; [run 46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720), **1/1 PASS chạy benchmark**. [Artifact 15274599301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720/artifacts/15274599301) đã được tải/đọc và kiểm SHA256 `5bf1f527d6cb466c1a25bffb53d270dbbed2006120ad57e845552c9e679875c0`. Trạng thái raw JSON vẫn là `MEASURED_HTTP_PROXIES_NOT_FINAL_SRS_ACCEPTANCE`. Bằng chứng thuộc implementation SHA này; latest PR HEAD được theo dõi trong [rolling QA report](test-reports/2026-11-27-qa-regression.md) và bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304). Số đo lịch sử ở mục 3 thuộc đúng run ghi tại đó, không được gán cho run mới.

## 1. HN: phần đã đo và phần còn thiếu

| Official ID | Tiêu chí được dẫn từ SRS | Proxy hiện có | Phần chưa được xác nhận |
|---|---|---|---|
| NFR-HN-01 | Gợi ý sản phẩm POS-01 ≤ 1 giây | HTTP GET `/Pos?search=…`, 5 warm-up + 30 mẫu | Từ nhập phím đến gợi ý thực sự render trên browser; mạng/thiết bị triển khai |
| NFR-HN-02 | Hoàn tất thanh toán POS-07 ≤ 2 giây | 30 POST `/Pos/CompleteOrder` đến response redirect; đối soát thêm 30 hóa đơn và giảm tồn 30 | Receipt tải/render xong, toàn bộ user-visible transaction, scope freeze cuối |
| NFR-HN-03 | Dashboard/báo cáo BC-01…03 một tháng ≤ 3 giây | 30 GET `/Dashboard` sau warm-up | BC-02/03 và filter một tháng; đúng số liệu/report render |
| NFR-HN-04 | AUTH-05/SP-01/NH-07/POS-10 phân trang ≤ 2 giây/trang | 30 GET `/Kho?page=1` sau warm-up | Kho là proxy tham khảo, không thay bốn danh sách SRS; cần trang đầu/sau và page size thực |
| NFR-HN-05 | ≥ 5 người đồng thời: 3 TN, 1 NK, 1 AD; vẫn giữ HN-01…04 | 30 vòng × 5 phiên đăng nhập riêng, 150 HTTP requests khởi phát đồng thời | Workload hỗn hợp/latency theo người và đầy đủ HN trên môi trường được duyệt |

**Không có dòng HN nào được công nhận full SRS PASS chỉ từ benchmark này.** Workflow xanh chứng minh script hoàn thành, responses/assertions dữ liệu đạt và raw samples được tạo; script chưa áp dụng một statistical acceptance rule được reviewer duyệt.

## 2. Workload tái lập đã triển khai

Source: [PostgreSqlRuntimeTests.NfrBench.cs](../../tests/ConvenienceStore.Web.Tests/PostgreSql/PostgreSqlRuntimeTests.NfrBench.cs), workflow [qa-nfr-benchmark.yml](../../.github/workflows/qa-nfr-benchmark.yml), category `NFRBench`.

- GitHub Actions Ubuntu 24.04, .NET 10, PostgreSQL 17 riêng; 1.000 sản phẩm, 10.000 hóa đơn synthetic trải trên 180 ngày (xấp xỉ sáu tháng), sau đó 30 checkout tạo thêm hóa đơn.
- Năm tài khoản ứng dụng riêng: 3 cashier, 1 warehouse, 1 admin. Requests kiểm tra HTTP status/body; checkout xác minh 10.030 hóa đơn và tồn sản phẩm test từ 1.000 xuống 970.
- Bộ benchmark dùng fixture PostgreSQL nghiệp vụ thông thường với kết nối admin trong môi trường cô lập. **Chưa phải benchmark dưới effective grants của login `smartmart_backend`.** Suite security riêng mới cung cấp AS-IS role evidence; không gộp hai kết quả.
- Raw JSON `nfr-http-proxies.json` và `nfr.trx` được upload riêng. Các HN-01…04 lưu count/p50/p95/max/samples; HN-05 lưu 150 samples. p50/p95 dùng nearest rank khi tổng hợp; báo cả lỗi và max.
- Không gửi workload đến shared Supabase; không dùng production PII. Runner hosted và mạng loopback không đại diện cấu hình triển khai.

Lần nghiệm thu tiếp theo cần ghi source/checkout SHA, SRS/seed revision, hash dataset/evidence, PG/SDK/browser, CPU/memory, date range chính xác, account/role, cache warm-up, network path, concurrency model và convention thống kê được duyệt. Nếu ngưỡng quy định mọi request thì không thay bằng p95 mà bỏ qua max.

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

## 4. Security và các nhóm NFR khác

Các probes sau nằm trong suite thường có TRX PASS tại implementation source `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, [CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725), [artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350), 904/904 PASS. Chúng là evidence một hành vi; chưa tự map thành toàn bộ NFR-BM-01…09.

| Hành vi có test liên quan | Method/class để tra TRX | Giới hạn nghiệm thu |
|---|---|---|
| Tạo sản phẩm bị từ chối khi chưa xác thực/sai quyền | `Sp03ProductHttpTests.RealSessionBlocksUnauthorizedCreation` (các biến thể) | Không chứng minh mọi module/endpoint hoặc TO-BE ACL |
| Session hết hạn sau 30 phút; logout hủy phiên | `DichVuXacThucTests.XacThucPhien_Qua30PhutKhongThaoTac_HetPhien_VaHuyPhien`; `DangXuat_HuyPhien_KhongDungLaiDuoc` | Cần gắn đúng tiêu chí và xác nhận toàn bộ entry points |
| API đổi trả cần XSRF token | `ReturnOrderHttpTests.ApiRequiresXsrfAndReturnsSharedValidationEnvelope` | Không thay kiểm tra CSRF toàn ứng dụng |
| Password không lưu plaintext, hash verify được | `DichVuTaiKhoanTests.Tao_ThanhCong_HoatDong_BatBuocDoiMatKhau_MatKhauDaBam` | Chưa thay security design/config review hay audit lịch sử secrets |
| Tra cứu hóa đơn dùng tham số và phân trang ổn định | `InvoiceLookupPostgreSqlTests.ExactSearchIsParameterizedAndPagedPhoneResultsAreStable` | Probe SQL-injection ở luồng này; không phải pentest toàn hệ thống |
| AS-IS PostgreSQL login/ACL/RLS/denied write | Suite observed ACL/security + runtime-role trong [test plan](test-plan.md); [isolation run 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819) tại 9460e39 | A 2/2, B 5/5, order/fault 15/15 PASS; hai thứ tự có 33 baseline checks/fingerprint không đổi, không dư DB/role. TO-BE và WR-06–10 vẫn là gate riêng |

| Nhóm tiêu chí | Công việc để nghiệm thu | Trạng thái |
|---|---|---|
| NFR-BM | Map từng ID nguồn, role/session/CSRF/password/denied write; audit secrets; web TLS và DB TLS tách riêng | Một số probes có PASS; toàn nhóm chưa nghiệm thu |
| NFR-TV / NFR-TT | Map chính xác atomicity, rollback/concurrency, công thức/rounding và retained loyalty scope; đối soát DB | Có regression liên quan; thiếu per-criterion acceptance cuối |
| NFR-SD | Người dùng thực hiện tác vụ theo kịch bản/tiêu chí usability được duyệt | Chưa có UAT ký nhận |
| NFR-TC | Chốt browser/OS/thiết bị được hỗ trợ, chạy cùng tác vụ và ghi lỗi hiển thị/chức năng trên từng môi trường | Chỉ một Chromium CI đã chạy; chưa có ma trận tương thích được nghiệm thu |
| NFR-BT / NFR-GH / NFR-PL | Lấy đúng yêu cầu SRS, gắn owner và evidence tương ứng; không suy đoán tiêu chí từ tên nhóm | Chưa có mapping/evidence đầy đủ |

HTTPS website (NFR-BM-09 theo crosswalk nguồn) khác PostgreSQL TLS `VerifyFull`. DB TLS không chứng minh certificate/redirect/cookie của web; #242 chưa có deployment evidence đầy đủ.

## 5. Tương thích NFR-TC — tiêu chí chính thức và phép kiểm tra

Nguồn trực tiếp: SRS v1.0.3 mục 5 trong [Word tại PR #301, SHA ff68536](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ff68536fd6e8fcae4fed20975c3fcd2487b66101/docs/srs/SRS_ban-cuoi_du-thao_28-11-2026.docx). SRS vẫn là bản đề nghị đang review; cần phân biệt nội dung “đã chốt” trong tài liệu với phê duyệt bản cuối của nhóm.

| Mã | Yêu cầu nguồn | Cách kiểm tra và evidence | Trạng thái nghiệm thu |
|---|---|---|---|
| NFR-TC-01 | Giao diện responsive, dùng được từ 360px đến 1920px; POS tối ưu từ 1366px. Responsive đã chốt, các kích thước là đề xuất trong SRS. | Browser test mở POS ở 360/1366/1920px; đo document/client width; nút thêm hàng phải hiển thị và nằm trong chiều ngang viewport; lưu screenshot từng kích thước; chạy thanh toán ở 1366px và đối soát PG17. | Có test tự động cho bề mặt POS trong revision này; chờ kết quả CI đúng SHA. Chưa đại diện mọi màn hình, zoom, thiết bị cảm ứng hoặc khoảng chiều rộng liên tục. |
| NFR-TC-02 | Chrome, Edge, Firefox bản mới nhất; trạng thái đã chốt trong SRS. | Cùng method browser E2E chạy với Chrome channel `chrome`, Edge channel `msedge`, Firefox của Playwright; Chromium là môi trường đối chiếu thêm. Lưu browserVersion, Playwright version, OS, kiến trúc, ảnh và trace riêng từng engine/channel. | Chờ CI đúng SHA và reviewer đối chiếu phiên bản với bản phát hành browser ở ngày chạy. Firefox Playwright là bản tương thích công cụ, không tự tuyên bố bằng Firefox stable mới nhất. Không suy ra Windows/macOS đã thử từ runner Linux. |
| NFR-TC-03 | Máy trạm không cần cài gì ngoài trình duyệt và driver máy in; trạng thái đã chốt trong SRS. | Chạy tác vụ từ một máy trạm sạch chỉ có browser, xác nhận không yêu cầu .NET/Node/PostgreSQL ở máy trạm; in thử K80 qua driver thực, ghi browser/OS/driver/máy in. Server và CI được phép có SDK/PG vì không phải máy trạm người dùng. | **NOT VERIFIED** đối với máy trạm sạch và máy in thực. Receipt HTML/ảnh/trace không thay evidence driver hoặc bản in giấy. |

Method: `PostgreSqlRuntimeTests.PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation(browserTarget)`; category `BrowserE2E`. Các tham số `chromium`, `chrome`, `msedge`, `firefox` là bốn lượt riêng, mỗi lượt sử dụng database loopback riêng do fixture tạo và xóa. CI phải cài cả bốn browser; thiếu browser, assertion thất bại hoặc lỗi setup đều làm test FAIL, không tự chuyển sang SKIP/fallback Chromium.

Artifact mới lưu `<target>-compatibility.json`, `<target>-pos-360.png`, `<target>-pos-1366.png`, `<target>-pos-1920.png`, `<target>-pos-receipt.png`, `<target>-pos-trace.zip` và `browser.trx`; `provenance.json`/`SHA256SUMS.txt` do workflow ghi. JSON có `completed`, số đo viewport, browser version và giới hạn phạm vi. Bản test mở rộng này **không nằm trong** evidence Chromium 1/1 tại merge SHA `b3159dd8` ([run 46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163)); cần artifact mới trước khi ghi kết quả.

Nội dung này hoàn thiện phương pháp và tiêu chí báo cáo NFR-TC cho #245; không đánh dấu cả nhóm NFR-TC PASS khi còn thiếu browser/OS/máy in hoặc review.

## 6. Gate

[QA status](qa-acceptance-status-20261128.md) phân biệt sáu merge requirements RV304 với release HOLD. NFR đã được chạy lại và kiểm artifact tại implementation SHA 9460e39; latest-head checks theo PR table chỉ giải quyết tính tái lập của contribution; acceptance NFR-HN/BM/TC và các nhóm còn lại cần phép đo đúng metric, source criteria và reviewer. Không tạo một “final report” khác ngoài rolling report.
