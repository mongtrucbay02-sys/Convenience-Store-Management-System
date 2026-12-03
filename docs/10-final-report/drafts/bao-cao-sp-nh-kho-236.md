# Phần báo cáo module Sản phẩm, Nhập hàng, Kho (SP, NH, KHO) – issue #236

Người phụ trách: #2 Phan Hải Yến · Người dự phòng: #5 Nguyễn Tiến Trung, #3 Nguyễn Thị Thu Hoài.
Phần này ghép vào mục 2.4 (thiết kế chức năng) và 2.5 (chất lượng) của [báo cáo cuối kỳ](../bao-cao-cuoi-ky.md).

## 1. Phạm vi và người dùng

| Nhóm | Use case | Vai trò dùng |
|---|---|---|
| Sản phẩm | SP-01 xem/tìm/lọc · SP-02 chi tiết · SP-03 thêm · SP-04 sửa · SP-05 đổi giá · SP-06 ngừng/mở bán/xóa · SP-07 xem danh mục · SP-08 thêm/sửa danh mục · SP-09 xóa/ẩn danh mục | AD, NK (xem: cả TN) |
| Nhập hàng | NH-01 → 03 nhà cung cấp · NH-04 tạo phiếu nhập nháp · NH-05 sửa/hủy nháp · NH-06 xác nhận nhập kho · NH-07 tra cứu · NH-08 xem/in phiếu · NH-09 lịch sử nhập theo nhà cung cấp | AD, NK |
| Kho | KHO-01 tồn hiện tại · KHO-02 thẻ kho · KHO-03 tạo phiếu kiểm kê · KHO-04 duyệt kiểm kê · KHO-05 lập phiếu xuất hủy · KHO-06 ngưỡng tồn · KHO-07 cảnh báo sắp hết · KHO-08 duyệt xuất hủy | AD, NK |

Ba module này là "nguồn dữ liệu gốc" cho bán hàng: POS đọc sản phẩm và giá hiện hành, trừ tồn qua dịch vụ kho; báo cáo đọc thẻ kho và giá vốn.

## 2. Thiết kế

### 2.1. Cấu trúc mã nguồn

```text
Modules/Products/     ProductsController (trang) · ProductsApiController (/api/v1/products)
                      CategoriesController (trang) · CategoriesApiController (/api/v1/categories)
                      Services/: một service cho mỗi nhóm use case (Read, Detail, Creation, Edit,
                      Pricing, Lifecycle, Image; Category, CategoryMutation, CategoryRemoval)
                      + repository EF Core tương ứng
Modules/Purchasing/   SuppliersController (/NhaCungCap) · PurchaseReceiptsController (/NhapHang)
                      SupplierPurchaseHistoryController (/NhapHang/LichSuNcc)
Modules/Inventory/    StockOverviewController (/Kho) · StockDocumentsController (kiểm kê, xuất hủy)
                      IDichVuKho / DichVuKho – dịch vụ ghi biến động kho dùng chung toàn hệ thống
```

Trang Razor và REST API dùng chung một tầng Service, nên quy tắc nghiệp vụ chỉ viết một lần (Sommerville Ch.4 – tách tầng trình bày và nghiệp vụ).

### 2.2. Dữ liệu

| Bảng | Vai trò |
|---|---|
| `danh_muc`, `san_pham` | Danh mục, sản phẩm; `phien_ban` để khóa lạc quan |
| `lich_su_gia` | Mọi lần đổi giá là **một dòng mới** (có hiệu lực từ, người tạo, người hủy); view `v_gia_ban_hien_hanh` trả giá đang áp dụng |
| `nha_cung_cap`, `phieu_nhap`, `ct_phieu_nhap` | Phiếu nhập trạng thái `NHAP` → `DA_NHAP_KHO` hoặc `DA_HUY` |
| `ton_kho` | Tồn hiện tại, giá vốn bình quân, ngưỡng tối thiểu |
| `the_kho` | Sổ biến động: mỗi lần nhập/bán/trả/hủy hóa đơn/kiểm kê/xuất hủy là một dòng, có tồn sau và giá vốn áp dụng; không sửa, không xóa |
| `phieu_kiem_ke`, `ct_kiem_ke`, `phieu_xuat_huy`, `ct_xuat_huy` | Chứng từ kiểm kê và xuất hủy, cần duyệt trước khi chỉnh tồn |

ERD và từ điển dữ liệu: [product-purchase](../../04-system-design/database/product-purchase/).

### 2.3. Dịch vụ ghi biến động kho (`IDichVuKho`)

Mọi thay đổi tồn kho trong hệ thống đi qua **một** hàm `GhiNhanBienDongAsync` với 6 loại biến động:

| Loại | Số lượng thay đổi | Ảnh hưởng giá vốn |
|---|---|---|
| `NHAP_HANG`, `TRA_HANG`, `HUY_HOA_DON` | + số lượng | Tính lại giá vốn bình quân gia quyền |
| `BAN_HANG`, `XUAT_HUY` | − số lượng | Giữ nguyên |
| `KIEM_KE` | số thực tế − tồn hiện tại | Giữ nguyên |

Công thức giá vốn bình quân: `(tồn trước × giá vốn trước + số nhập × giá nhập) / (tồn trước + số nhập)`, làm tròn 2 chữ số. Dịch vụ khóa dòng `ton_kho` trong giao dịch và từ chối khi tồn sau âm, nên hai thu ngân bán cùng lúc không thể làm tồn âm.

### 2.4. Luồng chính

- **Nhập hàng (NH-04 → 06):** lập phiếu nháp (có thể thêm nhanh sản phẩm mới) → sửa/hủy khi còn nháp → *Xác nhận nhập kho*: trong một giao dịch, đổi trạng thái phiếu và ghi `NHAP_HANG` cho từng dòng → tồn và giá vốn cập nhật. Sơ đồ: [sequence NH-06](../../04-system-design/sequences/nh-06/).
- **Kiểm kê (KHO-03, 04):** tạo phiếu chụp tồn hệ thống → nhập số đếm thực tế → AD duyệt → ghi `KIEM_KE` cho chênh lệch. Nếu tồn đã thay đổi kể từ lúc lập phiếu, hệ thống cảnh báo trước khi duyệt. Sơ đồ: [sequence KHO-04](../../04-system-design/sequences/kho-04/).
- **Đổi giá (SP-05):** giá mới là bội số 100 đồng, có thể hẹn giờ hiệu lực trong tương lai; nếu thấp hơn giá vốn phải xác nhận thêm; giá đã lên lịch có thể hủy, lịch sử giữ nguyên.
- **Ngừng kinh doanh / xóa (SP-06):** chỉ xóa hẳn khi chưa có giao dịch và tồn bằng 0; ngược lại chỉ cho ngừng kinh doanh để giữ lịch sử.

## 3. Chất lượng

| Khía cạnh | Cách làm |
|---|---|
| Phân quyền | Lớp controller yêu cầu quyền xem `SAN_PHAM_XEM`; sửa cần `SAN_PHAM_SUA`; đổi giá, ngừng bán, danh mục cần `SAN_PHAM_GIA_DANH_MUC` (chỉ AD). Giá vốn chỉ hiển thị cho AD |
| Ghi đè đồng thời | Khóa lạc quan `phien_ban` cho sản phẩm, danh mục, nhà cung cấp, phiếu nhập; trả 409 kèm thông báo "Dữ liệu đã thay đổi" |
| Kiểm tra đầu vào | Mỗi service có hàm `Normalize/Validate` trả lỗi theo từng trường (`LoiNghiepVu` + `LoiTruong`); ảnh chỉ nhận JPG/PNG ≤ 3 MB |
| Kiểm thử | Khoảng 160 test riêng cho SP và KHO trong `tests/.../Modules/Products` và `tests/.../Inventory`: unit (quy tắc giá, vòng đời), PostgreSQL (repository, giá vốn, đồng thời), HTTP (route, phân quyền theo vai trò). Ca kiểm thử thủ công: [test-cases/products](../../06-testing/test-cases/products/) |

## 4. Liên hệ lý thuyết và phản biện

| Khái niệm | Áp dụng | Phản biện |
|---|---|---|
| Lập trình tin cậy (Ch.8) | Một điểm duy nhất ghi biến động kho; sổ `the_kho` chỉ thêm, không sửa | Phù hợp: dễ truy vết và đối soát. Đổi lại mọi module phải gọi đúng dịch vụ, không được ghi thẳng `ton_kho` |
| Kiến trúc phân tầng (Ch.4) | Controller mỏng, Service chứa quy tắc, Repository truy cập dữ liệu | Ban đầu module SP có 21 controller nhỏ, khó đọc; đã gộp còn 4 ở PR #312 mà vẫn giữ service theo use case |
| Bảo mật (Ch.7) | Phân quyền ở server theo mã quyền; ẩn giá vốn với TN/NK | Chưa có nhật ký kiểm toán riêng cho thao tác đổi giá ngoài cột người tạo/người hủy |

## 5. Hạn chế và hướng phát triển

- Chưa hỗ trợ nhiều đơn vị tính (thùng/chai) và quy đổi khi nhập.
- Chưa có hạn sử dụng theo lô; cảnh báo chỉ dựa trên ngưỡng tồn.
- Tối ưu truy vấn báo cáo tồn khi dữ liệu lớn để sau (issue #176).

## 6. Minh chứng trên GitHub

Issue: #49, #50 (ERD, OpenAPI), #56 → #67 (SP-01 → 09, NH-01 → 03), #89 → #96 (KHO-01, 06, 07; NH-04 → 08), #143 → #147 (KHO-02 → 04, NH-09, sequence), #173, #174 (KHO-05, 08).
PR: #204, #207 (khóa lạc quan danh mục), #221 (SP-01 → 09 kèm test), #294 (NH-09), #286 (PostgreSQL), #310 (ràng buộc CHECK), #312 (tái cấu trúc module).
