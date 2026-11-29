# Ma trận kiểm thử 27 Must theo SRS chính thức — Issue #264

**Nguồn:** [Ma trận 27 Must/NFR của Thăng, PR #301, commit ff68536](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/ff68536fd6e8fcae4fed20975c3fcd2487b66101/docs/03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md); SRS v1.0.3 mục 3.2 / use case mục 3.4–3.12. **PR #301 đang OPEN, chưa merge/được nghiệm thu cuối**. Đây là 27 ID Must do Thăng cung cấp, khác 27 ca TC ứng viên ban đầu. Tên tệp giữ `candidate-regression.md` để các liên kết PR không gãy.

Cột “test liên quan” lấy từ ma trận của Thăng và test HTTP mới của #304; **không phải chứng cứ từng use case đã nghiệm thu**. Source ghi 25/27 có test liên quan tại baseline 877/877; 2 chưa có test riêng. Không đồng nhất số ca PASS với coverage luồng chính/ngoại lệ. Để xác nhận từng dòng phải bổ sung method/actor, expected, PASS/FAIL/SKIP, SHA, TRX hoặc screenshot, và hai reviewer.

**Cảnh báo sửa mã sai:** NH-03 *chính thức* = ngừng hợp tác/xóa NCC; xác nhận nhập kho = **NH-06**. POS-08 *chính thức* = tạm giữ/gọi lại đơn; bán đồng thời món cuối thuộc **POS-07**. Không dùng nhãn TC-09(NH-03), TC-21(POS-08) cũ làm official trace. Những ca cũ vẫn là ý tưởng hồi quy, không được coi là use case Must chính thức.

| ID test | UC Must chính thức | Issue | Test tự động có liên quan (baseline/historical) | Lớp và việc còn thiếu | Trạng thái nghiệm thu |
|---|---|---|---|---|---|
| MUST-01 | AUTH-01 Đăng nhập | #23 | DichVuXacThucTests; PostgreSqlRuntimeTests.Auth_CreateLoginChangePasswordLogout_AndLockAfterFiveFailures | PG integration + HTTP — Đúng/mất mật khẩu, khóa tạm, session; role | PENDING per-UC evidence |
| MUST-02 | AUTH-02 Đăng xuất | #24 | DichVuXacThucTests; PostgreSqlRuntimeTests.Auth_*Logout* | PG integration — Hủy session/giỏ hợp lệ, deny protected request after logout | PENDING per-UC evidence |
| MUST-03 | AUTH-03 Đổi mật khẩu | #25 | DichVuTaiKhoanTests; PostgreSqlRuntimeTests.SM01_* | PG integration — Mật khẩu cũ/mới, forced-change, revoke old session | PENDING per-UC evidence |
| MUST-04 | AUTH-05 Xem tài khoản | #26 | DichVuTaiKhoanQuanTriTests | PG integration; HTTP TODO — Danh sách Admin, TN/NK bị từ chối | PENDING per-UC evidence |
| MUST-05 | AUTH-06 Tạo tài khoản | #27 | DichVuTaiKhoanQuanTriTests; KhoiTaoAdminDauTienTests | PG integration; exact role TODO — Tạo role hợp lệ, SĐT tùy chọn, bootstrap đồng thời WR-07 | PENDING per-UC evidence |
| MUST-06 | AUTH-10 Gán vai trò và phân quyền | #28 | QuyenVaTokenTests; DichVuTaiKhoanTests.GanVaiTro_* | Unit + PG integration — 27 mã quyền, actor AD, không UPDATE vai_tro trái ACL | PENDING per-UC evidence |
| MUST-07 | SP-01 Xem/tìm/lọc sản phẩm | #56 | Sp01ProductHttpTests; Sp01ProductPostgreSqlTests | HTTP + PG — Tìm dấu tiếng Việt, lọc danh mục và trạng thái | PENDING per-UC evidence |
| MUST-08 | SP-03 Thêm sản phẩm | #58 | Sp03ProductHttpTests; Sp03ProductPostgreSqlTests | HTTP + PG — SP+giá+tồn 0 atomic; role; WR-03 guard | PENDING per-UC evidence |
| MUST-09 | SP-04 Sửa sản phẩm | #59 | Sp04ProductHttpTests; Sp04ProductPostgreSqlTests | HTTP + PG — Validation, version và quyền | PENDING per-UC evidence |
| MUST-10 | SP-05 Cập nhật giá bán | #60 | Sp05PricingHttpTests; Sp05PricingPostgreSqlTests | HTTP + PG — Không sửa giá quá khứ, hiệu lực giá | PENDING per-UC evidence |
| MUST-11 | SP-07 Danh sách danh mục | #62 | CategoryHttpFeatureTests; CategoryPostgreSqlTests | HTTP + PG — Danh mục; phân trang/role | PENDING per-UC evidence |
| MUST-12 | SP-08 Thêm/sửa danh mục | #63 | Sp08CategoryHttpTests; Sp08CategoryPostgreSqlTests; DanhMucConcurrencyTests | HTTP + PG — Version/race, quyền CRUD | PENDING per-UC evidence |
| MUST-13 | KHO-01 Xem tồn kho hiện tại | #89 | DichVuKhoTests.LayTonKho_KhongKhoa_TraDungThuTuVaCoDuoiNguong; Kho01_HttpStockListFiltersAndNoMutation (new) | Service + HTTP: PASS tại 9460e39, đã retest negative HTML-decoding fix RV304-01 — Trang tồn, ngưỡng cảnh báo, role, không mutation | PENDING per-UC evidence |
| MUST-14 | NH-01 Xem danh sách NCC | #65 | PurchasingParityTests | HTTP + PG — Danh sách, lọc; role | PENDING per-UC evidence |
| MUST-15 | NH-02 Thêm/sửa NCC | #66 | Nh02_HttpCreateEditDuplicatePhoneStaleVersionAndCsrf (new) | HTTP test PASS tại 9460e39; negative role/manual coverage còn pending — Create/edit NCC, duplicate code/phone, permission and version | PENDING per-UC evidence |
| MUST-16 | NH-04 Tạo phiếu nhập nháp | #92 | PurchaseReceiptFlowTests (indirect); Nh04_HttpCreateDraftPersistsLinesAndDoesNotMoveStock (new) | Service + HTTP; PASS tại 9460e39, WR-06 exact-role/race vẫn pending — NHAP persisted, lines/totals, stock unchanged until confirm | PENDING per-UC evidence |
| MUST-17 | NH-06 Xác nhận nhập kho | #94 | TichHopDichVuKhoTests.Nh06_*; PurchaseReceiptFlowTests; PostgreSqlRuntimeTests.Purchasing_ConfirmTwice* | PG integration — Stock+ledger exactly once, rollback & concurrency | PENDING per-UC evidence |
| MUST-18 | NH-07 Tra cứu phiếu nhập | #95 | PurchasingParityTests | HTTP + PG — Lọc NCC/ngày/trạng thái, role | PENDING per-UC evidence |
| MUST-19 | POS-01 Tạo đơn/tìm/thêm giỏ | #33 | PostgreSqlRuntimeTests.Cart_ConcurrentFirstRequests*; PosPromotionDatabaseTests | PG integration + HTTP — Session cashier, thêm hàng, chính sách giá | PENDING per-UC evidence |
| MUST-20 | POS-02 Sửa giỏ hàng | #34 | PosHeldOrderTests; PosPromotionDatabaseTests (indirect); PosHttp_CashierCheckoutToReceipt (partial); Pos02_HttpEditRemoveAndInvalidQuantity_DoNotChangeStockOrCreateInvoice (new) | HTTP test PASS tại 9460e39; browser negative/concurrency còn pending — Sửa số lượng, xóa dòng, vượt tồn, concurrent update | PENDING per-UC evidence |
| MUST-21 | POS-05 Thanh toán tiền mặt | #35 | PostgreSqlRuntimeTests.Checkout_CommitsInvoiceStockPointsAndCash*; PosHttp_CashierCheckoutToReceipt | PG integration + HTTP — Tiền trả thiếu, tiền thừa, atomic cash/stock/points theo #257 | PENDING per-UC evidence |
| MUST-22 | POS-07 Hoàn tất đơn/in hóa đơn | #97 | TichHopDichVuKhoTests.Pos07_*; PostgreSqlRuntimeTests.ConcurrentCheckout*; PosInvoiceReceiptRenderTests | PG integration + render — Không bán quá tồn, hóa đơn và retry, in lại không ghi | PENDING per-UC evidence |
| MUST-23 | POS-09 Hủy đơn đang bán | #36 | DichVuXacThucTests.Pos09_*; PosHeldOrderTests | PG integration — Dọn giỏ, không hủy hóa đơn đã thanh toán | PENDING per-UC evidence |
| MUST-24 | POS-10 Tra cứu hóa đơn | #98 | PosInvoiceDetailsTests; PosInvoiceStoreTests | Unit + PG — Tìm hóa đơn, không phát sinh bán mới | PENDING per-UC evidence |
| MUST-25 | BC-01 Dashboard tổng quan | #45 | DashboardServiceTests | Unit only; HTTP TODO — Tổng hợp chính xác theo BR-BC-02 sau quyết định REC-D01 | PENDING per-UC evidence |
| MUST-26 | BC-02 Doanh thu thời gian | #105 | OperationalReportsServiceTests; PostgreSqlRuntimeTests.Reports_UseVietnamMidnightForUtcPaidAt | Unit + PG — Ngày UTC+7, cancel/refund; REC-D01 | PENDING per-UC evidence |
| MUST-27 | BC-03 Doanh thu sản phẩm/bán chạy | #106 | OperationalReportsServiceTests; ReportSnapshotPostgreSqlTests | Unit + PG — Dữ liệu bán thực, lịch sử danh mục | PENDING per-UC evidence |

## Evidence bốn HTTP tests — sau sửa RV304

Cùng source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`; [CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725), [TRX artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350), **904/904 PASS, 0 FAIL/SKIP**, toàn suite thường. Cả bốn method dưới có named result Passed sau correction RV304. ZIP SHA256 `eb0dee886a7c6135b80611ce849a29a9d3de35cecfd593d7c49c64e8f588e941`. Đây là fixture PostgreSQL nghiệp vụ và app login thật, không thay bằng chứng effective grants `smartmart_backend`.

| UC / method trong PostgreSqlRuntimeTests | Actor đã chạy | Assertions chính | Acceptance còn thiếu |
|---|---|---|---|
| NH-02 / `Nh02_HttpCreateEditDuplicatePhoneStaleVersionAndCsrf` | AD `pg_admin` | Create/edit, duplicate phone không thêm NCC, stale 409, thiếu CSRF 400, DB giữ nguyên | Role âm, criteria ngoại lệ/SRS và review |
| POS-02 / `Pos02_HttpEditRemoveAndInvalidQuantity_DoNotChangeStockOrCreateInvoice` | TN `pg_cashier` | Add/update/remove, âm/vượt tồn không đổi giỏ, thiếu token khi đã đăng nhập bị từ chối; tồn/hóa đơn/thẻ kho không đổi | Concurrent update/browser negative; comment RV304-03 đã đúng actor |
| KHO-01 / `Kho01_HttpStockListFiltersAndNoMutation` | AD `pg_admin` | Low-stock page, filter, invalid page, tồn/thẻ kho/hóa đơn không mutation | RV304-01 negative assertion đã retest PASS; NK/TN role cases và reviewer còn thiếu |
| NH-04 / `Nh04_HttpCreateDraftPersistsLinesAndDoesNotMoveStock` | AD `pg_admin` | Header NHAP, 1 dòng 4 × 9.000 = 36.000, stock giữ 8, không thẻ kho, details đọc được | NK/role âm, nhiều dòng/invalid input và WR-06 terminal/race exact-role |

Bốn method đã được retest tại implementation SHA 9460e39; kết quả này không tự là nghiệm thu toàn bộ UC hoặc PASS của commit tài liệu về sau. Latest-head checks và reviewer decision theo [report](../test-reports/2026-11-27-qa-regression.md), [QA status](../qa-acceptance-status-20261128.md) và bảng final-head ở PR #304.

### Bốn khoảng trống review QA-02 của Thăng — đã có test HTTP bổ sung, nghiệm thu còn pending
1. **NH-02 (MUST-15)**: đã thêm test HTTP tạo/sửa NCC, trùng SĐT, stale version, CSRF; cần negative role và per-UC reviewer.
2. **POS-02 (MUST-20)**: đã thêm test HTTP sửa/xóa dòng, âm/vượt tồn, CSRF và đối soát tồn; cần race/browser-negative.
3. **KHO-01 (MUST-13)**: positive và negative assertions đều HTML-decode sau correction RV304-01; named HTTP test PASS trong CI 46174016725 tại 9460e39. Vẫn cần role/criteria coverage và reviewer từng UC; test xanh không thay toàn bộ nghiệm thu.
4. **NH-04 (MUST-16)**: đã thêm test HTTP tạo nháp/đối soát dòng/tổng/tồn; vẫn thiếu WR-06 terminal/race exact-role.

### Regression thủ công tối thiểu cho 4 nhóm đang thiếu (CHƯA CHẠY)

Thực hiện trên ứng dụng gắn PG17 cô lập và account AD/TN/NK tổng hợp; ghi URL, username giả, screenshot/redacted response, source SHA, dữ liệu trước/sau. Không chạy trên Supabase dùng chung. Các tên route thực tế phải được kiểm tra từ source ở SHA chạy, không tự giả định.

| Case | Steps tối thiểu | Expected và chứng cứ bắt buộc |
|---|---|---|
| MUST-15 / NH-02-01 | AD mở tạo NCC → nhập NCC synthetic với mã/SĐT hợp lệ → lưu → sửa tên/SĐT → đọc lại; thử trùng mã và thiếu trường | Một NCC đúng phiên bản; duplicate trả validation, không tạo bản ghi phụ; TN bị từ chối/không mutation; query theo `smartmart_backend` |
| MUST-20 / POS-02-01 | TN login → tạo giỏ → thêm SP còn tồn → sửa từ 1 lên 2 → xóa dòng → thêm lại → thử 0, âm, vượt tồn và hai yêu cầu song song | Số lượng/giá/tổng hiển thị và DB nhất quán; invalid không làm đổi tồn hay tạo hóa đơn; không xóa giỏ cashier khác |
| MUST-13 / KHO-01-01 | NK/AD xem trang/API tồn kho, lọc SP/cảnh báo dưới ngưỡng/phân trang; TN thử API kho không được phép | Số tồn bằng sổ/bảng tồn tại snapshot, không thêm thẻ kho, không DML; actor/endpoint phải khớp SRS |
| MUST-16 / NH-04-01 | NK tạo phiếu NHAP có NCC, 2 dòng nhập synthetic → lưu nháp, tải lại, xem tổng `so_luong * gia_nhap`; tạo phiếu với input sai và sửa dòng nháp theo WR-06 khi code sẵn sàng | Header/detail trạng thái NHAP, tồn/thẻ kho chưa đổi; invalid rollback; chưa xác nhận NH-06; WR-06 bổ sung test terminal/RLS/concurrency riêng |

**Không đánh dấu PASS** cho các ca này nếu thiếu log, ảnh/HTTP, đối soát DB và reviewer. Điều chỉnh bước theo giao diện/các endpoint thực có, tuyệt đối không tự cho chức năng là đã chạy.

### Các scenario khác ngoài 27 Must
WR-06…10, SP/KH/DT/POS âm quyền, NFR, đổi trả và LF-01…08 vẫn phải test theo scope (#257/#264/#293), nhưng **không ép thành 27 Must**. POS-08 tạm giữ/gọi lại và NH-03 ngừng NCC là use case khác; theo dõi ở security test plan #300. Nếu chưa có dữ liệu source cho một ngoại lệ SRS thì BLOCKED, không suy diễn theo tài liệu SIMULATED.

## Additional loyalty freeze scenarios (outside the 27 official Must rows)
Scope source: [#257 decision](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241048563), [lead agreement](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7241091898). Scope agreed; implementation and acceptance pending.
All below NOT RUN on the final integrated scope; use isolated PG17 real runtime login, no shared Supabase writes. KH-08 has server/service locking code at Draft/unmerged [PR #305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305), source `62624297503554bb6e0b8247bccb6d9d8b8a5e41`, [CI 46160292820 PASS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160292820). That independent PR does not implement KH-06 or establish LF-01…08 acceptance on #304.
| ID | Scenario | Expected |
|---|---|---|
| LF-01 | New checkout, customer attached, disabled effective rule | Zero points, NULL conversion snapshot, no TICH_DIEM or balance increase |
| LF-02 | Missing effective rule or future active rule | Fail closed against accrual; rollout preflight detects future reactivation; no fallback award |
| LF-03 | KH-08 direct endpoint and UI | Server denies manual adjustment, no ledger/balance mutation; UI hidden |
| LF-04 | KH-07 configuration access | No active configuration feature in final scope; no unauthorized writer |
| LF-05 | Cancel/return new zero-point invoice in retained scope | No loyalty movement; cash/stock/refund correct and atomic |
| LF-06 | Cancel/return historical awarded invoice, including retry and insufficient balance | Valid reversal only, no duplicate or negative balance; historical invoice snapshot preserved |
| LF-07 | KH-05 and BC-10 historical/customer reports, KM discounts | Historical balances and reporting preserved; promotions unchanged |
| LF-08 | Backup/restore and disable-rule rollout rehearsal | All 31 tables/history retained; rule ordering and future rules verified; no reset/drop; owner approval before live |

## Merge/release gate và lịch sử

- **Merge QA:** RV304-01…06, gồm sửa assertion KHO, comment CSRF, workflow trigger, đồng bộ evidence, fixture isolation/fault proof, tích hợp develop và CI/review revision cuối. Corrections đã được kiểm thử tại 9460e39, suite thực tế 904 PASS và dedicated isolation A2/B5/order-fault15 PASS; latest-head checks/reviewer decision theo PR table. Xem [QA status](../qa-acceptance-status-20261128.md).
- **Release HOLD:** per-UC criteria/evidence và SRS được duyệt, WR-06–10/TO-BE, freeze LF-01…08, browser negative/đổi trả, NFR/UAT, demo recovery, schema adoption/HTTPS và sign-off. PR QA không tự giải quyết mọi dependency hoặc cho phép release/migration/issue closure.
- **Lịch sử:** crosswalk PR #301 ghi 25/27 associated classes tại baseline 877; source `baa30035` có 885/885; initial four-HTTP run `5325248` có 888 PASS/1 FAIL (positive HTML assertion KHO), được sửa và xác minh ở `9433da3a`/`dd7d6214`. Không dùng các mốc này thay final-head run.
