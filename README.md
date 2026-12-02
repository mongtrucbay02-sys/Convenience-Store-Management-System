# SmartMart – Hệ thống quản lý cửa hàng tiện lợi

[![CI](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/workflows/ci.yml)
[![E2E POS](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/workflows/e2e.yml/badge.svg)](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/workflows/e2e.yml)

Đồ án học phần **INFO2005 – Công nghệ phần mềm**, Nhóm 7. Ứng dụng web giúp một cửa hàng tiện lợi độc lập quản lý **sản phẩm, nhập hàng, tồn kho, bán hàng tại quầy, đổi trả, khách hàng thành viên, khuyến mãi và báo cáo**.

> **Tầm nhìn sản phẩm:** một hệ thống web gọn, dành cho một cửa hàng tiện lợi độc lập, giúp thu ngân, nhân viên kho và chủ cửa hàng cùng làm việc trên một nguồn dữ liệu có trạng thái và trách nhiệm rõ ràng – ưu tiên tính nhất quán và dễ dùng hơn độ phức tạp của hệ thống chuỗi. ([Product vision](docs/02-product-definition/product-vision.md))

## Tính năng (MVP)

| Module | Người dùng | Chức năng chính |
|---|---|---|
| Xác thực & phân quyền | Tất cả | Đăng nhập theo phiên, đổi mật khẩu, quản lý tài khoản, 3 vai trò AD / TN / NK |
| Sản phẩm | AD, NK | Danh mục, sản phẩm, ảnh, giá bán có lịch sử và hẹn giờ, ngừng kinh doanh |
| Nhập hàng | AD, NK | Nhà cung cấp, phiếu nhập nháp → xác nhận nhập kho, lịch sử nhập |
| Kho | AD, NK | Tồn kho, thẻ kho, cảnh báo sắp hết, kiểm kê, xuất hủy |
| Bán hàng (POS) | TN | Giỏ hàng, đơn tạm, khuyến mãi tự động, thanh toán tiền mặt, in hóa đơn K80, hủy hóa đơn (AD) |
| Đổi trả | TN, AD | Tra hóa đơn gốc, trả/đổi hàng, hoàn tiền, chính sách đổi trả |
| Khách hàng | TN, AD | Khách thành viên, tích điểm tự động, lịch sử mua |
| Khuyến mãi | AD | Chương trình giảm giá theo sản phẩm/thời gian, lịch sử sử dụng |
| Báo cáo | AD | Tổng quan, doanh thu, sản phẩm bán chạy, tồn kho, nhập hàng, lợi nhuận gộp, đổi trả, khuyến mãi; xuất Excel |

## Công nghệ và kiến trúc

**ASP.NET Core 10 MVC + REST API · Entity Framework Core 10 · PostgreSQL 17 (Supabase) · xUnit + Playwright · GitHub Actions**

Kiến trúc **modular monolith**: một ứng dụng, mỗi nghiệp vụ là một module độc lập trong `src/ConvenienceStore.Web/Modules/`, có Controllers → Services → Data rõ ràng. Chi tiết và lý do lựa chọn: [docs/04-system-design/architecture.md](docs/04-system-design/architecture.md).

```text
.
├── src/ConvenienceStore.Web/      Ứng dụng web (Program.cs, Data/, Modules/, Shared/, Views/Shared, wwwroot/)
├── tests/ConvenienceStore.Web.Tests/   Unit, integration, HTTP, E2E – sắp theo module
├── database/                      Script CSDL: schema, seed, kiểm tra ràng buộc
├── tools/                         DemoData (nạp dữ liệu demo), SupabaseSmoke (kiểm tra kết nối)
├── docs/                          Tài liệu theo vòng đời 00 → 10
└── .github/                       CI/CD, mẫu issue/PR, CODEOWNERS
```

## Chạy thử trên máy

Yêu cầu: [.NET SDK 10](https://dotnet.microsoft.com/download).

```bash
# 1. Cấu hình kết nối CSDL (thông tin do người phụ trách CSDL gửi riêng)
cp src/ConvenienceStore.Web/.env.example src/ConvenienceStore.Web/.env

# 2. Chạy
dotnet run --project src/ConvenienceStore.Web
```

Mở địa chỉ in ra trên terminal (mặc định `https://localhost:7xxx`). Tài khoản Admin đầu tiên được tạo từ `AdminDauTien__TenDangNhap` / `AdminDauTien__MatKhauTam` trong `.env` nếu CSDL chưa có Admin. Không bao giờ commit `.env`.

## Kiểm thử

Toàn bộ test chạy tự động trên GitHub Actions cho mỗi PR, với PostgreSQL 17 tạm (không chạm vào Supabase dùng chung):

| Workflow | Nội dung |
|---|---|
| [`ci.yml`](.github/workflows/ci.yml) | Chặn commit `.env`, kiểm tra quyền sửa cấu trúc CSDL; build; chạy unit + integration + HTTP test |
| [`e2e.yml`](.github/workflows/e2e.yml) | Trình duyệt thật (Playwright/Chromium): thu ngân đăng nhập → thêm hàng → thanh toán → hóa đơn |
| [`release.yml`](.github/workflows/release.yml) | Đẩy tag `vX.Y.Z` → đóng gói bản phát hành và tạo GitHub Release |

Chạy trên máy (cần PostgreSQL 17 cục bộ): đặt `ConnectionStrings__CuaHangPostgreSqlTest` rồi `dotnet test --filter "Category!=BrowserE2E&Category!=NFRBench&Category!=FrontendE2E"`. Kế hoạch và báo cáo kiểm thử: [docs/06-testing](docs/06-testing/README.md).

## Quy trình làm việc trên GitHub

- **Nhánh**: `main` (bản phát hành) ← `develop` (tích hợp) ← `feature/*`, `fix/*`, `docs/*`, `refactor/*`.
- **Issue → PR → review → merge**: mỗi task là một issue có nhãn module/loại, người phụ trách và milestone (= sprint). PR ghi `Closes #<issue>`, cần ≥1 review và CI xanh.
- **Milestone** = sprint theo tuần; **Release** = tag `vX.Y.Z` trên `main`.
- Chi tiết: [docs/00-project-management](docs/00-project-management/README.md) · Quy tắc đóng góp, CSDL, bí mật: [CONTRIBUTING.md](CONTRIBUTING.md).

## Nhóm 7

| # | Thành viên | GitHub | Phụ trách |
|---|---|---|---|
| 1 | Phạm Gia Thăng | `zlatanofficial111-netizen` | SRS, Auth, dịch vụ kho, tổng hợp báo cáo |
| 2 | Phan Hải Yến | `phanyen06ym-ien` | Sản phẩm, Nhập hàng, Kho; người phụ trách CSDL |
| 3 | Nguyễn Thị Thu Hoài | `thuhoai08041986-creator` | Bán hàng (POS), Đổi trả |
| 4 | Tạ Quang Huy | `tahuy280726-blip` | Kiểm thử, CI/CD |
| 5 | Nguyễn Tiến Trung (trưởng nhóm) | `mongtrucbay02-sys` | Báo cáo, Khách hàng, Khuyến mãi |
| 6 | Cao Huyền Trang | `caotrang250226-png` | Khảo sát, thiết kế giao diện, mẫu in |

## Tài liệu

Toàn bộ tài liệu nằm trong [`docs/`](docs/README.md), đánh số theo vòng đời sản phẩm: `00` quản lý dự án · `01` khảo sát · `02` định nghĩa sản phẩm · `03` yêu cầu · `04` thiết kế · `05` hiện thực · `06` kiểm thử · `07` triển khai · `08` nghiệm thu · `09` sử dụng AI · `10` báo cáo cuối kỳ.
