# Ma trận truy vết 27 use case Must và ngưỡng NFR – theo SRS chính thức

Soạn 28/11/2026 · #1 Phạm Gia Thăng (phụ trách SRS, use case). Trả lời QA-02 và QA-04 trong review PR #304.

**Nguồn:**
- **SRS chính thức** v1.0.3, mục 3.2 (bảng MoSCoW) và mục 5 (NFR). Bản Word ở PR #301: `docs/03-requirements/srs-final/SRS_ban-cuoi_du-thao_02-12-2026.docx`.
- Test lấy từ lượt CI tại `develop` `b3159dd` ngày 29/11: **904/904** (run 46219441132) và E2E Chromium 1/1 (run 46219441163). Lượt cũ: 877/877 tại `cc20336` (27/11).

> Các tệp `requirements-traceability.md`, `acceptance-criteria.md`, `non-functional-requirements.md`, `moscow-priority.md`, `srs.md` trong thư mục này mang nhãn **SIMULATED**. Đó là bản giả lập giai đoạn 1–3, **không phải SRS chính thức**: mã NFR-02, NFR-03… và nhãn POS-08, NH-03 ở đó khác nghĩa với SRS. Kiểm thử và báo cáo cuối dùng mã ở tệp này.

## 1. 27 use case Must (SRS mục 3.2)

Cách đọc (sửa 28/11 theo SRS-R04):
- **Tiêu chí chấp nhận** của mỗi dòng là luồng chính và các ngoại lệ (E…) của use case trong SRS chính thức mục 3.4 → 3.12.
- **Test tự động**: bảng 1 là chỉ mục lớp test lịch sử; mục 1a bổ sung phương thức cụ thể và tiêu chí trọng yếu đã đối chiếu source.
- **Loại test**: Unit; HTTP (gọi qua ứng dụng thật); tích hợp PG (PostgreSQL 17 cô lập); render (giao diện).
- **Kết quả chạy**: bảng 1 ghi nhận CI tổng thể PASS tại `b3159dd` (904/904, log đã đối chiếu); không xác nhận riêng từng phương thức nếu chưa đối chiếu TRX. Lượt trước: 877/877 tại `cc20336`.
- "Chưa có test riêng": chưa tìm thấy test tự động gắn trực tiếp với use case, không có nghĩa là chức năng lỗi.

| # | Use case | Issue | Test tự động (lớp, số ca) | Loại test | Kết quả chạy | Ghi chú |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | AUTH-01 Đăng nhập | #23 | `Auth.DichVuXacThucTests` (26); `PostgreSqlRuntimeTests.Auth_CreateLoginChangePasswordLogout_AndLockAfterFiveFailures` | Tích hợp PG, HTTP | CI tổng PASS; test riêng chưa đối chiếu TRX | Khóa tạm kiểm trước mật khẩu (chốt 23/11) |
| 2 | AUTH-02 Đăng xuất | #24 | `Auth.DichVuXacThucTests`; `PostgreSqlRuntimeTests.Auth_…Logout…` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Đăng xuất hủy giỏ đang bán (POS-09) |
| 3 | AUTH-03 Đổi mật khẩu | #25 | `Auth.DichVuTaiKhoanTests` (18); `PostgreSqlRuntimeTests.SM01_ForcedPassword_…` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 4 | AUTH-05 Xem danh sách tài khoản | #26 | `Auth.DichVuTaiKhoanTests` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 5 | AUTH-06 Tạo tài khoản | #27 | `Auth.DichVuTaiKhoanTests` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | SĐT không bắt buộc (chốt 23/11) |
| 6 | AUTH-10 Gán vai trò và phân quyền | #28 | `Auth.QuyenVaTokenTests` (20); `Auth.DichVuTaiKhoanTests.GanVaiTro_…` | Unit, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | 27 mã quyền |
| 7 | SP-01 Xem, tìm, lọc sản phẩm | #56 | `Sp01ProductHttpTests` (22), `Sp01ProductUnitTests` (16), `Sp01ProductPostgreSqlTests` (1) | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 8 | SP-03 Thêm sản phẩm | #58 | `Sp03ProductHttpTests` (16), `Sp03ProductUnitTests` (6), `Sp03Image*` (9), `Sp03ProductPostgreSqlTests` (2) | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 9 | SP-04 Sửa thông tin sản phẩm | #59 | `Sp04ProductHttpTests` (12), `Sp04ProductUnitTests` (5), `Sp04ProductPostgreSqlTests` (3) | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 10 | SP-05 Cập nhật giá bán | #60 | `Sp05PricingHttpTests` (16), `Sp05PricingUnitTests` (10), `Sp05PricingPostgreSqlTests` (5); `PostgreSqlRuntimeTests.SM02_…` | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 11 | SP-07 Xem danh sách danh mục | #62 | `CategoryHttpFeatureTests` (28), `CategoryServiceTests` (9), `CategoriesControllerTests` (7), `CategoryPostgreSqlTests` (1) | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 12 | SP-08 Thêm/sửa danh mục | #63 | `Sp08CategoryHttpTests` (13), `Sp08CategoryUnitTests` (5), `Sp08CategoryPostgreSqlTests` (1); `HaTang.DanhMucConcurrencyTests` (15) | Unit, HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 13 | KHO-01 Xem tồn kho hiện tại | #89 | `Inventory.DichVuKhoTests.LayTonKho_…`; **`PostgreSqlRuntimeTests.Kho01_HttpStockListFiltersAndNoMutation`** (#4, PR #304) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Có test HTTP trang tồn kho từ 28/11 |
| 14 | NH-01 Xem danh sách NCC | #65 | `PostgreSql.PurchasingParityTests` (SM08/SM13, 14 ca) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 15 | NH-02 Thêm/sửa NCC | #66 | **`PostgreSqlRuntimeTests.Nh02_HttpCreateEditDuplicatePhoneStaleVersionAndCsrf`** (#4, PR #304) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Tạo, sửa, trùng SĐT, phiên bản cũ, CSRF |
| 16 | NH-04 Tạo phiếu nhập (nháp) | #92 | `Inventory.PurchaseReceiptFlowTests` (2); **`PostgreSqlRuntimeTests.Nh04_HttpCreateDraftPersistsLinesAndDoesNotMoveStock`** (#4) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Lưu nháp không đổi tồn |
| 17 | NH-06 Xác nhận nhập kho | #94 | `TichHopDichVuKhoTests.Nh06_…`; `PurchaseReceiptFlowTests.ConfirmingDraft…`; `PostgreSqlRuntimeTests.Purchasing_ConfirmTwice…` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 18 | NH-07 Tra cứu phiếu nhập | #95 | `PostgreSql.PurchasingParityTests` (lọc NCC, ngày, trạng thái) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 19 | POS-01 Tạo đơn, tìm, thêm vào giỏ | #33 | `PostgreSqlRuntimeTests.Cart_ConcurrentFirstRequests…`, `…Search_PreservesVietnameseAccent…`; `PosPromotionDatabaseTests` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 20 | POS-02 Chỉnh sửa giỏ hàng | #34 | **`PostgreSqlRuntimeTests.Pos02_HttpEditRemoveAndInvalidQuantity_DoNotChangeStockOrCreateInvoice`** (#4, PR #304) | HTTP, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Sửa số lượng, xóa dòng, số lượng sai; không đổi tồn, không tạo hóa đơn |
| 21 | POS-05 Thanh toán tiền mặt, tiền thừa | #35 | `PostgreSqlRuntimeTests.Checkout_CommitsInvoiceStockPointsAndCash…` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | Nên thêm ca biên: tiền khách đưa < tổng |
| 22 | POS-07 Hoàn tất đơn, in hóa đơn | #97 | `TichHopDichVuKhoTests.Pos07_*` (3); `…Checkout_…PreventsDuplicateSale`; `…ConcurrentCheckout_LastItemSoldOnce…`; `PosInvoiceReceiptRenderTests` (3) | Tích hợp PG, render | CI tổng PASS; test riêng chưa đối chiếu TRX | Bán đồng thời món cuối |
| 23 | POS-09 Hủy đơn đang bán | #36 | `Auth.DichVuXacThucTests.Pos09_Logout_CancelsOnlyNonemptyCart…`; `…HeldOrder_HoldRecallAndCancel…` | Tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 24 | POS-10 Tra cứu hóa đơn | #98 | `PosInvoiceDetailsTests` (21), `PosInvoiceStoreTests` (2) | Unit, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 25 | BC-01 Dashboard tổng quan | #45 | `DashboardServiceTests` (8) | Unit | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 26 | BC-02 Doanh thu theo thời gian | #105 | `OperationalReportsServiceTests` (18); `…Reports_UseVietnamMidnightForUtcPaidAt` | Unit, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |
| 27 | BC-03 Doanh thu theo sản phẩm, bán chạy | #106 | `OperationalReportsServiceTests`; `ReportSnapshotPostgreSqlTests` (6) | Unit, tích hợp PG | CI tổng PASS; test riêng chưa đối chiếu TRX | |

**Tổng hợp:**
- **27/27** use case Must có test tự động liên quan (#4 bổ sung NH-02, POS-02, KHO-01, NH-04 ngày 28/11), **CI tổng thể đạt 904/904** tại `b3159dd` và **979/979** tại `94e59cf` (02/12); chưa kiểm từng test result theo ma trận; POS-07 có thêm E2E Chromium 1/1. Đây là kết quả test tự động: **27/27 SOURCE-MAPPED, không đồng nghĩa ACCEPTED** – chưa xác minh từng TRX, actor và tiêu chí; CI tổng không suy ra từng use case đạt.
- Cả 27 issue đều đã đóng.

## 1a. Truy vết tiêu chí trọng yếu đến phương thức test (SRS-R12)

Baseline source: `b3159dd817cd17b0a67c9f93a713def62429344a`; kiểm lại ngày 02/12 tại `94e59cf`: cả 61 phương thức trong bảng vẫn tồn tại (SRS-R22). Các phương thức dưới đây được đối chiếu tên khai báo test trong source; mô tả tiêu chí là tóm tắt hành vi cần kiểm tra, **không phải trích nguyên văn hoặc thay thế các bước/E… trong Word SRS**. Cột vai trò là actor nghiệp vụ dự kiến theo phạm vi, không mặc nhiên chứng minh test đã kiểm đủ mọi role. SOURCE-MAPPED = tìm thấy phương thức liên quan trong source; chưa kiểm từng kết quả TRX hoặc đầy đủ assertion/tiêu chí SRS. Loại test là nhóm tham khảo theo lớp/fixture; không suy ra effective ACL Supabase.

| Use case | Issue | Actor nghiệp vụ | Tiêu chí trọng yếu/ngoại lệ liên quan | Phương thức test đầy đủ (lớp.method) | Nhóm test | Trạng thái |
| --- | --- | --- | --- | --- | --- | --- |
| AUTH-01 | #23 | Người dùng có tài khoản | Đúng mật khẩu → phiên/quyền; sai 5 lần → khóa tạm; đang khóa không tăng bộ đếm | `DichVuXacThucTests.DangNhap_DungMatKhau_TaoPhien_TraQuyenVaManHinh`; `DichVuXacThucTests.DangNhap_Sai4Lan_401_Lan5_KhoaTam15Phut`; `DichVuXacThucTests.DangNhap_DangKhoaTam_DungMatKhauVan423_KhongDoiBoDem` | PG/service | SOURCE-MAPPED |
| AUTH-02 | #24 | Người dùng đã đăng nhập | Hủy phiên, token cũ không dùng lại; giỏ đang bán xử lý khi logout | `DichVuXacThucTests.DangXuat_HuyPhien_KhongDungLaiDuoc`; `DichVuXacThucTests.Pos09_Logout_CancelsOnlyNonemptyCart_AndReplayPreservesNewCart` | PG/service | SOURCE-MAPPED |
| AUTH-03 | #25 | Người dùng đã đăng nhập | Đổi mật khẩu thành công; sai mật khẩu hiện tại hoặc không đạt chính sách bị từ chối | `DichVuXacThucTests.DoiMatKhau_ThanhCong_MatKhauCuHetDung_TatCoBatBuoc`; `DichVuXacThucTests.DoiMatKhau_SaiMatKhauHienTai_422SaiMatKhauHienTai`; `DichVuXacThucTests.DoiMatKhau_KhongDatChinhSach_VaKhongKhop_BaoTungTruong` | PG/service | SOURCE-MAPPED |
| AUTH-05 | #26 | Admin | Tìm, lọc, phân trang, sắp xếp; tham số sai bị từ chối | `DichVuTaiKhoanTests.XemDanhSach_TimKiemLocPhanTrangSapXep`; `DichVuTaiKhoanTests.XemDanhSach_ThamSoSai_422` | PG/service | SOURCE-MAPPED |
| AUTH-06 | #27 | Admin | Tạo tài khoản hoạt động, mật khẩu băm, buộc đổi; trùng tên bị từ chối | `DichVuTaiKhoanTests.Tao_ThanhCong_HoatDong_BatBuocDoiMatKhau_MatKhauDaBam`; `DichVuTaiKhoanTests.Tao_TrungTenDangNhap_KhongPhanBietHoaThuong_409` | PG/service | SOURCE-MAPPED |
| AUTH-10 | #28 | Admin | Đổi vai trò tăng phiên bản; không hạ Admin cuối; ma trận quyền đúng | `DichVuTaiKhoanTests.GanVaiTro_DoiVaiTro_TangPhienBan`; `DichVuTaiKhoanTests.GanVaiTro_HaAdminCuoiCung_409`; `QuyenVaTokenTests.BangQuyen_DungMaTranDacTa` | PG/service + unit | SOURCE-MAPPED |
| SP-01 | #56 | Người có quyền xem sản phẩm | Tìm/lọc tồn và projection theo quyền; chặn session không hợp lệ | `Sp01ProductHttpTests.SearchFiltersStockAndRoleProjectionUsePostgreSql`; `Sp01ProductHttpTests.RealSessionEnforcesListAccess` | HTTP/PG | SOURCE-MAPPED |
| SP-03 | #58 | Admin | Tạo và đọc lại; mã trùng, danh mục ẩn, CSRF hoặc thiếu quyền không tạo dữ liệu | `Sp03ProductHttpTests.CreateReadBackAndDuplicateCodeRespectInitialPriceOnly`; `Sp03ProductHttpTests.ValidationHiddenCategoryCsrfAndDuplicateRaceAreAtomic`; `Sp03ProductHttpTests.RealSessionBlocksUnauthorizedCreation` | HTTP | SOURCE-MAPPED |
| SP-04 | #59 | Admin | Sửa metadata không ghi đè giá/tồn/mã; cập nhật đồng thời chỉ một thành công | `Sp04ProductHttpTests.MetadataUpdatePersistsButCannotOverpostPriceStockOrCode`; `Sp04ProductHttpTests.ConcurrentHttpUpdatesReturnOneSuccessAndOneConflict`; `Sp04ProductHttpTests.SessionAndPermissionGuardMetadataWrites` | HTTP | SOURCE-MAPPED |
| SP-05 | #60 | Admin | Đổi giá ngay/lên lịch/hủy; giữ audit; dưới giá vốn cần xác nhận; chặn người không có quyền | `Sp05PricingHttpTests.ScheduleCancelAndImmediatePriceKeepAuditAndCurrentContract`; `Sp05PricingHttpTests.BelowCostRequiresExplicitConfirmationAndStaleRetryCannotAppend`; `Sp05PricingHttpTests.OnlyRealAdminSessionCanChangeOrCancelPrice` | HTTP | SOURCE-MAPPED |
| SP-07 | #62 | Người có quyền xem danh mục | Trang và API nhất quán; session, tham số sai và lỗi đọc | `CategoryHttpFeatureTests.PopulatedPageAndApiAgreeAndEncodeUntrustedCategoryNames`; `CategoryHttpFeatureTests.BothSurfacesUseRealSessions`; `CategoryHttpFeatureTests.InvalidQueryHasCommonErrorContract` | HTTP | SOURCE-MAPPED |
| SP-08 | #63 | Admin | Tạo/sửa, trùng tên, phiên bản cũ; chặn thiếu CSRF hoặc quyền | `Sp08CategoryHttpTests.CreateUpdateDuplicateAndStaleVersionUseRealDatabase`; `Sp08CategoryHttpTests.CreateEnforcesSessionAndAdmin`; `Sp08CategoryHttpTests.MissingXsrfAndInvalidInputAreRejected` | HTTP/PG | SOURCE-MAPPED |
| KHO-01 | #89 | Admin/Nhân viên kho theo quyền | Xem/lọc tồn kho không thay đổi dữ liệu | `PostgreSqlRuntimeTests.Kho01_HttpStockListFiltersAndNoMutation` | HTTP/PG | SOURCE-MAPPED |
| NH-01 | #65 | Admin/Nhân viên kho theo quyền | Tìm NCC không phân biệt dấu/hoa thường; kiểm soát session và quyền | `PurchasingParityTests.SM13_SupplierSearchPreservesVietnameseCaseAndAccentInsensitiveBehavior`; `PurchasingParityTests.SM08_SM13_RealSessionAndRoleGuardBothLists` | HTTP/PG | SOURCE-MAPPED |
| NH-02 | #66 | Người có quyền quản lý NCC | Tạo/sửa; trùng SĐT, phiên bản cũ, CSRF bị từ chối | `PostgreSqlRuntimeTests.Nh02_HttpCreateEditDuplicatePhoneStaleVersionAndCsrf` | HTTP/PG | SOURCE-MAPPED |
| NH-04 | #92 | Người có quyền lập phiếu nhập | Lưu nháp và dòng chi tiết, không thay đổi tồn | `PostgreSqlRuntimeTests.Nh04_HttpCreateDraftPersistsLinesAndDoesNotMoveStock` | HTTP/PG | SOURCE-MAPPED |
| NH-06 | #94 | Người có quyền xác nhận nhập | Xác nhận cập nhật thẻ kho, trạng thái, giá vốn; xác nhận lần hai không tăng tồn lần nữa | `TichHopDichVuKhoTests.Nh06_XacNhanNhapKho_GhiTheKhoTheoMaPhieu_ChuyenDaNhapKho`; `PostgreSqlRuntimeTests.Purchasing_ConfirmTwiceCannotDoubleStockAndUpdatesAverageCost` | PG | SOURCE-MAPPED |
| NH-07 | #95 | Admin/Nhân viên kho theo quyền | Lọc NCC/ngày/trạng thái, thứ tự ổn định; giữ bộ lọc khi phân trang; từ chối tham số sai | `PurchasingParityTests.SM08_SupplierAndInclusiveDateFilters_CombineWithStatusAndStableOrder`; `PurchasingParityTests.SM08_NextPagePreservesSupplierDateStatusAndSearchFilters`; `PurchasingParityTests.SM08_SM13_InvalidFiltersAreRejected` | HTTP/PG | SOURCE-MAPPED |
| POS-01 | #33 | Thu ngân | Tìm sản phẩm không phân biệt dấu; đồng thời chỉ một giỏ hoạt động; luồng bán qua HTTP | `PostgreSqlRuntimeTests.Search_PreservesVietnameseAccentAndCaseInsensitiveContract`; `PostgreSqlRuntimeTests.Cart_ConcurrentFirstRequestsCreateOneActiveCart`; `PostgreSqlRuntimeTests.PosHttp_CashierCheckoutToReceipt` | PG + HTTP | SOURCE-MAPPED |
| POS-02 | #34 | Thu ngân | Sửa/xóa dòng, số lượng sai; không đổi tồn hoặc tạo hóa đơn | `PostgreSqlRuntimeTests.Pos02_HttpEditRemoveAndInvalidQuantity_DoNotChangeStockOrCreateInvoice` | HTTP/PG | SOURCE-MAPPED |
| POS-05 | #35 | Thu ngân | Thanh toán tiền mặt thành công qua HTTP; ghi hóa đơn, tồn, quỹ nhất quán | `PostgreSqlRuntimeTests.PosHttp_CashierCheckoutToReceipt`; `PostgreSqlRuntimeTests.Checkout_CommitsInvoiceStockPointsAndCash_AndPreventsDuplicateSale` | HTTP/PG | SOURCE-MAPPED |
| POS-07 | #97 | Thu ngân | Hoàn tất và hiển thị hóa đơn; chống bán trùng/vượt tồn; rollback khi lỗi; render K80 | `PostgreSqlRuntimeTests.ConcurrentCheckout_LastItemSoldOnceAndCashLedgerRemainsConsistent`; `TichHopDichVuKhoTests.Pos07_LoiSauKhiTruTon_Rollback_KhongCoHoaDon_TonKhongDoi_NfrTv02`; `PosInvoiceReceiptRenderTests.SharedK80RendersOriginalReprintAndCancelledMarkers` | PG + render | SOURCE-MAPPED |
| POS-09 | #36 | Thu ngân | Hủy giỏ khi logout; replay không hủy giỏ mới; giữ tồn khi giữ/khôi phục/hủy đơn | `DichVuXacThucTests.Pos09_Logout_CancelsOnlyNonemptyCart_AndReplayPreservesNewCart`; `PostgreSqlRuntimeTests.HeldOrder_HoldRecallAndCancelKeepStockUnchanged` | PG/service | SOURCE-MAPPED |
| POS-10 | #98 | Admin/Thu ngân theo quyền hóa đơn | Chủ hóa đơn xem/in lại; Admin xem hóa đơn người khác; thu ngân khác bị từ chối | `PosInvoiceDetailsTests.OwnerCanViewBothStatusesAndReprint`; `PosInvoiceDetailsTests.AdminCanViewOtherCashierWithoutSalesPermission`; `PosInvoiceDetailsTests.OtherCashierDenied` | Unit/service | SOURCE-MAPPED |
| BC-01 | #45 | Admin | Không giao dịch trả số 0; doanh thu ròng; kiểm tra policy Admin | `DashboardServiceTests.NoTransactions_ReturnsZerosAndEmptyLists_E1`; `DashboardServiceTests.NetRevenue_IsGrossMinusPromotionAndRefund_BR_BC_02`; `DashboardServiceTests.AdminOnlyAttribute_IsAppliedToBothControllers` | Unit | SOURCE-MAPPED |
| BC-02 | #105 | Admin | Doanh thu theo thời điểm thanh toán giờ Việt Nam, đối soát tổng/giảm/ròng | `OperationalReportsServiceTests.Revenue_UsesPaidAtInVietnamAndReconcilesGrossDeductionsNet`; `PostgreSqlRuntimeTests.Reports_UseVietnamMidnightForUtcPaidAt` | Unit + PG | SOURCE-MAPPED |
| BC-03 | #106 | Admin | Báo cáo sản phẩm/danh mục dùng giảm giá dòng đã lưu, tách trả hàng; đối soát snapshot | `OperationalReportsServiceTests.ProductAndCategoryReports_UseStoredLineDiscountsAndSeparateReturns`; `ReportSnapshotPostgreSqlTests.UnequalLineDiscountsMatchGeneratedInvoiceTotalsAcrossReportsAndDetails` | Unit + PG | SOURCE-MAPPED |

### Khoảng trống và nghiệm thu

- 27/27 dòng có phương thức test cụ thể trong source. Không tính đây là 27/27 use case đã nghiệm thu, hoặc 100% coverage tiêu chí. Run [46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132) có log xác nhận 904/904, 0 failed/skipped, source/checkout đúng baseline. Chưa đối chiếu từng UnitTestResult trong TRX với bảng này; trạng thái từng tiêu chí vẫn NOT VERIFIED.
- POS-05: đã tìm thấy luồng tiền mặt thành công; chưa xác minh được ca tiền khách đưa nhỏ hơn tổng và assertion tiền thừa chính xác trong lượt audit này. Huy đối chiếu toàn bộ test/ TRX, bổ sung ca nếu thực sự thiếu.
- AUTH-05/06/10, NH-02/04/06, BC-02/03: cần đối chiếu quyền actor và trường hợp sai quyền tại endpoint; các test service/DB không thay thế kiểm thử HTTP authorization.
- POS-10: test chi tiết/in lại không tự chứng minh đủ tìm kiếm/lọc/phân trang danh sách hóa đơn. BC-03: đối chiếu thêm thứ tự bán chạy và khoảng thời gian; SP-03/04: đối chiếu ảnh và các ràng buộc trường theo Word.
- POS-07: E2E Chromium được dẫn ở mục nguồn; render K80 không chứng minh máy in thật. Sau khi tích hợp #305/#307/#309 và DB remediation, chạy lại scope cuối gồm freeze loyalty, rollback, chống bán vượt tồn.
- Thăng đối chiếu Word chính thức và đánh số tiêu chí/ngoại lệ nếu có; Huy gắn TRX theo SHA cuối và xác nhận test role; reviewer duyệt ma trận. UAT, exact runtime role, quyền ghi Supabase và release vẫn NOT VERIFIED/HOLD. Không sửa yêu cầu nghiệp vụ để khớp test.

## 2. Ngưỡng hiệu năng chính thức (SRS mục 5, "Đã chốt")

Đo trên bản chạy thử với dữ liệu mẫu **1.000 sản phẩm, 10.000 hóa đơn trong 6 tháng**. Đã có phép đo HTTP proxy trên PostgreSQL 17 cô lập (#304, #308); **chưa nghiệm thu đầy đủ NFR theo SRS**. Không nạp dữ liệu hiệu năng vào Supabase dùng chung.

| Mã | Nội dung | Ngưỡng | Use case | Trạng thái |
| --- | --- | --- | --- | --- |
| NFR-HN-01 | Gợi ý sản phẩm khi thu ngân gõ tìm | ≤ 1 giây | POS-01 | **ĐÃ ĐO PROXY / CHƯA NGHIỆM THU SRS** |
| NFR-HN-02 | Hoàn tất đơn (lưu hóa đơn, trừ tồn, tích điểm) | ≤ 2 giây | POS-07 | **ĐÃ ĐO PROXY / CHƯA NGHIỆM THU SRS** |
| NFR-HN-03 | Dashboard và báo cáo trong 1 tháng | ≤ 3 giây | BC-01 → BC-03 | **ĐÃ ĐO PROXY / CHƯA NGHIỆM THU SRS** |
| NFR-HN-04 | Trang danh sách có phân trang | ≤ 2 giây mỗi trang | AUTH-05, SP-01, NH-07, POS-10 | **ĐÃ ĐO PROXY / CHƯA NGHIỆM THU SRS** |
| NFR-HN-05 | Người dùng đồng thời | ≥ 5 (3 thu ngân, 1 kho, 1 Admin) vẫn đạt HN-01 → HN-04 | – | **ĐÃ ĐO PROXY / CHƯA NGHIỆM THU SRS** |

### Bằng chứng hiệu năng và giới hạn nghiệm thu (SRS-R14, 29/11/2026)

**Trạng thái chung HN-01–05: MEASURED_HTTP_PROXIES / NOT FINAL SRS ACCEPTANCE.** Giữ nguyên ngưỡng SRS; không thay đổi yêu cầu nghiệp vụ. Dataset synthetic 1.000 sản phẩm, 10.000 hóa đơn trong 180 ngày (xấp xỉ 6 tháng), PG17 cô lập, 3 phiên thu ngân + 1 kho + 1 Admin. Fixture dùng login DB postgres, không phải effective grants của smartmart_backend; loopback/runner không đại diện staging, thiết bị hay mạng thật. Không nạp workload lên Supabase chung.

| Mã | Ngưỡng SRS | Phép đo hiện có (#308 mở rộng) | Còn thiếu để nghiệm thu |
| --- | --- | --- | --- |
| HN-01 | ≤ 1 giây | GET /Pos?search=… khi submit, kiểm nội dung | Keypress → gợi ý render; QA308-F01 cần xác minh/chốt UI typeahead |
| HN-02 | ≤ 2 giây | POST checkout đến response redirect; browser có một mẫu receipt visible/target trên fixture nhỏ | Toàn bộ luồng hiển thị receipt trên dataset/mạng được duyệt, scope freeze loyalty cuối (#257), runtime role |
| HN-03 | ≤ 3 giây | Dashboard hiện tại; BC-02/03 API và HTML theo tháng 01–31/10/2026 UTC+7 | QA308-F03: BC-01 không nhận filter tháng theo audit QA; cần chốt contract, browser render và staging |
| HN-04 | ≤ 2 giây/trang | AUTH-05 API, SP-01/NH-07/POS-10 HTML trang 1/2, kiểm ID/thứ tự/page size | QA308-F02: AUTH-05 UI chưa xác minh; render trên browser và staging |
| HN-05 | ≥ 5 người đồng thời, vẫn đạt HN-01–04 | 30 vòng × 5 GET lịch sử; thêm 10 vòng mixed (3 TN tìm/checkout/receipt, 1 NK nhập hàng, 1 AD báo cáo) | Không khẳng định mọi request con chồng nhau; cần workload/môi trường và tiêu chí thống kê được duyệt, đầy đủ HN-01–04 |

**Số đo lịch sử tại source `5325248f028af730008db64c2600cd0fd0c2cc62`**, [run 46165517092](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092), [artifact 15271712153](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517092/artifacts/15271712153), theo nfr-verification.md (ms; p50/p95/max):

| Proxy | Mẫu | p50 | p95 | Max |
| --- | ---: | ---: | ---: | ---: |
| HN-01 search HTTP | 30 | 105,4 | 131,3 | 140,7 |
| HN-02 checkout POST | 30 | 62,9 | 78,2 | 109,3 |
| HN-03 dashboard HTTP | 30 | 33,5 | 48,1 | 48,6 |
| HN-04 inventory HTTP (proxy lịch sử, không thay 4 danh sách SRS) | 30 | 24,3 | 33,2 | 34,7 |
| HN-05 5 phiên GET | 150 | 171,4 | 217,0 | 233,0 |

**Snapshot mở rộng c4efad30** — source `c4efad3047cd1a1d8d0133a6def2a3be6bc41e19`, [run 46232366522 / artifact 15298463078](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366522/artifacts/15298463078). Theo tài liệu QA tại #308: 740 mẫu + 75 warm-up / 33 nhóm; 5 warm-up + 30 mẫu mỗi endpoint tuần tự; p95/max (ms):

| Phép đo | p95 | Max |
| --- | ---: | ---: |
| Search submit | 163,20 | 187,14 |
| Checkout khách lẻ | 70,74 | 117,77 |
| BC-02 API / HTML | 71,89 / 67,24 | 76,68 / 84,73 |
| BC-03 API / HTML | 80,77 / 74,91 | 90,57 / 83,65 |
| AUTH-05 API trang 1 / 2 | 28,78 / 22,35 | 28,84 / 23,34 |
| SP-01 HTML trang 1 / 2 | 33,59 / 33,99 | 35,44 / 40,47 |
| NH-07 HTML trang 1 / 2 | 32,62 / 24,14 | 43,47 / 24,21 |
| POS-10 HTML trang 1 / 2 | 27,31 / 26,90 | 29,26 / 29,14 |

Mixed: 10 vòng, 110 mẫu; 30 checkout mixed + 30 receipt; checkout p95/max từng TN 175,63 / 160,57 / 133,07 ms (mỗi actor 10 mẫu, nearest-rank p95 = max). Cả workload có 60 checkout, QA báo assertion 10.060 hóa đơn, tồn 960/990/990, 60 cash entries, quỹ 2.200.000 đồng. Không suy ra đây là dữ liệu Supabase.

| Mốc evidence | Source SHA | Run / artifact | Kết quả và phạm vi |
| --- | --- | --- | --- |
| RV304 implementation | `9460e39fc46033167e9f3d76d4da0ed0a42c3065` | [46174016720 / 15274599301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720/artifacts/15274599301) | 1/1 benchmark thực thi |
| #304 final HEAD | `045d9f7c8966684fd494c16de856d664d95ec266` | [46174763297 / 15275311365](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174763297/artifacts/15275311365) | 1/1 benchmark thực thi; #304 đã merge vào b3159dd |
| #308 final HEAD tại thời điểm đối chiếu | `cb1ed502f48042aacb64915bfeb08c283b21532f` | [46257583423 / 15308472712](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46257583423/artifacts/15308472712) | Workflow SUCCESS đã kiểm trực tiếp; QA báo 1/1, 740 mẫu + 75 warm-up / 33 nhóm, ZIP SHA256 20e21dc0f53cad2b6620069d84fb03bdc33f92f7bb972b8da2b589a466783492; #308 OPEN/unmerged |

Không gán số đo 5325248f hoặc c4efad30 cho cb1ed502 hay develop b3159dd. 904/904 tại develop và 915/915 tại nhánh #308 là regression riêng, không phải số đo NFR. Số liệu raw/checksum ở đây được dẫn từ báo cáo QA, chưa tải/re-hash ZIP hoặc tính lại percentile độc lập trong lượt SRS-R14.

Nguồn: [nfr-verification.md tại develop b3159dd](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/b3159dd817cd17b0a67c9f93a713def62429344a/docs/06-testing/nfr-verification.md), [bản mở rộng tại #308 cb1ed502](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/cb1ed502f48042aacb64915bfeb08c283b21532f/docs/06-testing/nfr-verification.md), [#304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304), [#308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308), [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264). #264 ghi nhận hoàn thành báo cáo/điều phối evidence, chưa nghiệm thu NFR. Cần Huy phối hợp owner retest đúng metric, ghi source/checkout, dataset, role, browser/OS/mạng, sample, p50/p95/max, lỗi và quy tắc thống kê được reviewer duyệt trên SHA tích hợp cuối. Không thay ngưỡng mọi request bằng p95 nếu chưa có quyết định. Release Gate HOLD.

Các nhóm NFR khác trong SRS mục 5: bảo mật NFR-BM-01 → 09, toàn vẹn NFR-TV-01 → 08, tính toán NFR-TT-01 → 04, dễ dùng NFR-SD, tương thích NFR-TC, bảo trì NFR-BT, giới hạn NFR-GH, pháp lý NFR-PL. #4 lấy đúng các mã này thay cho NFR-02 → NFR-07 trong `docs/06-testing/nfr-verification.md` (PR #304).

**Lưu ý NFR-BM-09 (HTTPS trực tuyến):** chưa có bản triển khai web trực tuyến HTTPS. Issue #242 đang mở (reopened); #5 quyết định chính thức ngày 30/11 tại [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257#issuecomment-7284174177): hoãn sang sau buổi bảo vệ 04/12; NFR-BM-09 chưa được kiểm chứng hoặc nghiệm thu. HTTPS giữa trình duyệt và ứng dụng web khác với TLS `VerifyFull` giữa backend và Supabase. Đối chiếu mục C2 và NFR-BM-09 trong SRS bản cuối.
