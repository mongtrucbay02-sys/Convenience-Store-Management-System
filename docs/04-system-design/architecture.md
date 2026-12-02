# Kiến trúc hệ thống SmartMart

> Tài liệu chính về kiến trúc. Lịch sử quyết định nằm ở [ADR-001](adr/ADR-001-tech-stack.md) (tech stack), [ADR-002](adr/ADR-002-giao-dien-razor-mvc.md) (giao diện Razor MVC) và [ADR-003](adr/ADR-003-chuyen-csdl-postgresql-supabase.md) (PostgreSQL/Supabase).

## 1. Tổng quan

| Thành phần | Lựa chọn | Lý do chính |
|---|---|---|
| Kiểu kiến trúc | **Modular monolith**: một ứng dụng, chia module theo nghiệp vụ | Nhóm 6 người, 6 tuần lập trình, một cửa hàng; không cần triển khai/scale độc lập từng phần |
| Web | ASP.NET Core 10 **MVC (Razor)** + **REST API** `/api/v1` | Một codebase C# cho cả giao diện và API; server render nên ít JavaScript |
| Truy cập dữ liệu | Entity Framework Core 10 + Npgsql | Ánh xạ bảng → entity, migration có kiểm soát, LINQ an toàn trước SQL injection |
| CSDL | PostgreSQL 17 trên **Supabase** (cloud, DBaaS), schema `smartmart`, RLS bật cho mọi bảng | Không tự vận hành máy chủ CSDL; có sao lưu, SSL, phân quyền role |
| Xác thực | Cookie phiên HttpOnly + bảng `phien_dang_nhap` | Thu hồi phiên được (đăng xuất, khóa tài khoản), chống XSS đọc token |
| Phân quyền | Policy theo mã quyền (`MaQuyen`) gắn với 3 vai trò AD / TN / NK | Kiểm tra ở server cho mọi trang và API |
| Kiểm thử | xUnit (unit, integration, HTTP) + Playwright (E2E) trên PostgreSQL 17 tạm | Không bao giờ chạy test vào CSDL dùng chung |
| CI/CD | GitHub Actions: `ci.yml`, `e2e.yml`, `release.yml` | Build + test mỗi PR; tag `v*.*.*` tạo Release |

```mermaid
flowchart LR
    subgraph Client["Trình duyệt (máy quầy / điện thoại)"]
        UI["Trang Razor + JS nhỏ"]
    end
    subgraph App["ASP.NET Core – SmartMart (1 process)"]
        direction TB
        MW["Middleware: xử lý lỗi API · xác thực phiên · kiểm tra XSRF · bắt đổi mật khẩu"]
        subgraph Modules
            AUTH[Auth] --- SP[Products] --- NH[Purchasing] --- KHO[Inventory]
            POS[Pos] --- DT[Returns] --- KH[Customers] --- KM[Promotions] --- BC[Reports]
        end
        SH["Shared: Errors · Data · UI · Security"]
        DATA["Data: CuaHangDbContext · Entities · Migrations"]
        MW --> Modules --> DATA
        Modules --> SH
    end
    subgraph Cloud["Supabase (PostgreSQL 17)"]
        DB[("schema smartmart<br/>31 bảng · 3 view · RLS")]
    end
    UI -- "HTML form / fetch JSON (HTTPS)" --> MW
    DATA -- "Npgsql, SSL VerifyFull<br/>role smartmart_backend" --> DB
```

## 2. Cấu trúc mã nguồn

```text
src/ConvenienceStore.Web/
├── Program.cs                 # Điểm khởi động: hạ tầng chung + gọi AddModuleXxx() cho từng module
├── Data/                      # Tầng dữ liệu dùng chung
│   ├── CuaHangDbContext*.cs   #   DbContext + cấu hình PostgreSQL (ràng buộc, mặc định)
│   ├── Entities/              #   Entity ánh xạ 31 bảng + 3 view schema smartmart
│   ├── Migrations/            #   Migration EF Core (chỉ người phụ trách CSDL được thêm)
│   └── KetNoiCsdl.cs          #   Đọc .env/biến môi trường, chuẩn hóa chuỗi kết nối
├── Modules/                   # Mỗi thư mục = một module nghiệp vụ
│   └── <Module>/
│       ├── <Module>Module.cs  #   Đăng ký DI + chính sách phân quyền của module
│       ├── Controllers/       #   Trang MVC (<Tên>Controller) và REST API (<Tên>ApiController)
│       ├── Services/          #   Quy tắc nghiệp vụ + truy cập dữ liệu (repository/store)
│       ├── Models/ hoặc DTOs/ #   ViewModel, DTO, input form
│       └── Views/             #   Razor view của module
├── Shared/                    # Hạ tầng dùng chung, không chứa nghiệp vụ
│   ├── Errors/                #   LoiNghiepVu, mã lỗi chung, middleware trả lỗi API thống nhất
│   ├── Data/                  #   Tiện ích truy vấn, tìm kiếm tiếng Việt không dấu
│   ├── Security/              #   Attribute khóa tính năng, bắt đổi mật khẩu
│   └── UI/                    #   Tag helper <sm-field>, <sm-table>, thông báo, ErrorViewModel
├── Views/Shared/              # Layout chung (_Layout, _AdminLayout), mẫu in hóa đơn, trang lỗi
└── wwwroot/                   # CSS, JS, ảnh
```

### 2.1. Danh sách module

| Module | Mã use case | Nội dung | Người phụ trách |
|---|---|---|---|
| `Auth` | AUTH-01 → 10 | Đăng nhập/xuất, đổi mật khẩu, tài khoản, vai trò, phiên | #1 Thăng |
| `Products` | SP-01 → 09 | Sản phẩm, danh mục, giá bán có lịch sử, ảnh, vòng đời | #2 Yến |
| `Purchasing` | NH-01 → 09 | Nhà cung cấp, phiếu nhập, lịch sử nhập | #2 Yến |
| `Inventory` | KHO-01 → 08 | Tồn kho, thẻ kho, ngưỡng & cảnh báo, kiểm kê, xuất hủy; dịch vụ ghi biến động kho dùng chung | #2 Yến, #1 Thăng |
| `Pos` | POS-01 → 12 | Giỏ hàng, đơn tạm, thanh toán, hóa đơn, hủy hóa đơn, quỹ tiền mặt | #3 Hoài |
| `Returns` | DT-01 → 08 | Tra hóa đơn gốc, trả/đổi hàng, hoàn tiền, chính sách đổi trả | #3 Hoài |
| `Customers` | KH-01 → 08 | Khách hàng thành viên, tích điểm | #5 Trung |
| `Promotions` | KM-01 → 06 | Chương trình khuyến mãi, lịch sử sử dụng | #5 Trung |
| `Reports` | BC-01 → 12 | Tổng quan, báo cáo doanh thu/tồn/nhập/lợi nhuận/đổi trả/khách hàng/khuyến mãi, xuất Excel | #5 Trung |
| `Home` | — | Trang chủ, không gian làm việc | #6 Trang (giao diện chung) |

### 2.2. Quy ước

- **Một chiều phụ thuộc**: `Controllers → Services → Data`. Controller không chứa quy tắc nghiệp vụ; Service không biết HTTP.
- **Trang và API dùng chung Service**. Ví dụ `ProductsController` (Razor) và `ProductsApiController` (`/api/v1/products`) cùng gọi `ProductReadService`, `ProductPricingService`…
- **Module gọi nhau qua interface/Service công khai**, ví dụ `Pos` gọi `IDichVuKho` của `Inventory` để trừ tồn khi thanh toán, `Returns` gọi lại để cộng tồn khi trả hàng.
- **Phân quyền ở server**: lớp controller khai báo quyền tối thiểu, action ghi/đổi giá khai báo thêm quyền riêng. Không dựa vào ẩn nút trên giao diện.
- **Lỗi thống nhất**: service ném `LoiNghiepVu` (mã, HTTP status, chi tiết từng trường); API trả JSON `{ code, message, details, traceId }`, trang MVC đưa lỗi vào `ModelState`.
- **Đặt tên**: tên miền nghiệp vụ và entity giữ tiếng Việt để khớp CSDL (`HoaDon`, `PhieuNhap`, `DichVuKho`); thành phần kỹ thuật mới dùng tiếng Anh (`ProductsController`, `PosModule`).
- **View**: controller trả view bằng đường dẫn đầy đủ `~/Modules/<Module>/Views/...` để không phụ thuộc quy ước tìm view mặc định.

## 3. Luồng xử lý tiêu biểu – thanh toán POS (POS-07)

```mermaid
sequenceDiagram
    actor TN as Thu ngân
    participant C as PosController
    participant S as PosCheckoutService
    participant K as IDichVuKho (Inventory)
    participant P as CustomerPoints (Customers)
    participant DB as PostgreSQL
    TN->>C: POST /Pos/CompleteOrder
    C->>S: Hoàn tất đơn (giỏ hàng, tiền khách đưa)
    S->>DB: BEGIN + SELECT … FOR UPDATE (khóa dòng tồn kho)
    S->>DB: Tạo hoa_don + ct_hoa_don (giá chốt tại thời điểm bán)
    S->>K: Ghi biến động BAN_HANG (trừ tồn, ghi thẻ kho)
    K-->>S: Lỗi nếu không đủ tồn → rollback
    S->>P: Tích điểm nếu có khách hàng
    S->>DB: Ghi giao dịch quỹ tiền mặt (CashLedgerService)
    S->>DB: COMMIT
    C-->>TN: Chuyển tới /Pos/Receipt/{id} (in K80)
```

Sơ đồ chi tiết khác: [sequences/](sequences/) (POS-07, NH-06, KHO-04, KH-06/BC-08).

## 4. Dữ liệu

- Thiết kế CSDL: [database/](database/) (ERD theo nhóm bảng, từ điển dữ liệu, ràng buộc nghiệp vụ, hợp đồng bảo mật RLS/ACL).
- Script: [`/database`](../../database/README.md) ở gốc repo (schema, seed, script kiểm tra ràng buộc).
- Nguyên tắc: giá bán, tồn kho, điểm đều **có lịch sử** (`lich_su_gia`, `the_kho`, `lich_su_diem`) – không sửa đè; mọi bảng có khóa lạc quan `phien_ban` để chống ghi đè đồng thời.

## 5. Bảo mật và độ tin cậy

| Rủi ro | Biện pháp trong code |
|---|---|
| Lộ mật khẩu CSDL | `.env` không commit (CI chặn), role `smartmart_backend` không có quyền DDL, SSL VerifyFull |
| Mật khẩu người dùng | Băm bằng `PasswordHasher` của ASP.NET Identity (PBKDF2) trong `BamMatKhau`; mật khẩu tạm bắt đổi ở lần đăng nhập đầu |
| CSRF / XSS | Cookie HttpOnly + SameSite=Strict, `ValidateAntiForgeryToken`, `KiemTraXsrfFilter` cho API, Razor tự encode |
| SQL injection | EF Core/LINQ, câu SQL thô dùng tham số |
| Ghi đè / bán vượt tồn đồng thời | Khóa lạc quan `phien_ban`; giao dịch + `SELECT … FOR UPDATE` khi bán, nhập, kiểm kê |
| Sai quyền | Policy theo mã quyền ở server, RLS ở CSDL làm lớp phòng thủ thứ hai |

## 6. Vì sao không dùng microservices

Sommerville (Ch.4–6) nêu microservices phù hợp khi cần scale và triển khai độc lập từng dịch vụ, đổi lại chi phí vận hành, giao tiếp mạng và nhất quán dữ liệu phân tán. Với một cửa hàng, vài người dùng đồng thời và thao tác bán hàng cần **giao dịch ACID trải qua nhiều bảng** (hóa đơn + tồn kho + điểm + quỹ), một monolith chia module rõ ranh giới cho lợi ích chính (tách trách nhiệm, làm song song theo module) mà không phải trả chi phí đó. Ranh giới module (interface `IDichVuKho`, `IPromotionService`…) là điểm có thể tách thành service sau này nếu cần.
