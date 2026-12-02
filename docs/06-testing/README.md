# 06 — Kiểm thử

Làm sao biết hệ thống đúng: kế hoạch, ca kiểm thử, kết quả và cách chạy tự động.

## Chiến lược

| Mức | Công cụ | Ở đâu | Chạy khi |
|---|---|---|---|
| Unit | xUnit | `tests/.../<Module>/*UnitTests.cs`, `*RulesTests.cs` | Mỗi PR (`ci.yml`) |
| Integration (CSDL thật) | xUnit + PostgreSQL 17 tạm, fixture tự tạo/xóa DB | `tests/.../PostgreSql/`, `*PostgreSqlTests.cs` | Mỗi PR (`ci.yml`) |
| HTTP (controller + phân quyền) | Host ASP.NET Core trong test | `*HttpTests.cs` | Mỗi PR (`ci.yml`) |
| End-to-end | Playwright (Chromium) | `PostgreSqlRuntimeTests.Playwright.cs` – thu ngân đăng nhập → thêm hàng → thanh toán → hóa đơn | PR vào `develop`/`main` (`e2e.yml`) |
| Hiệu năng, giao diện đa trình duyệt | Test gắn `Category=NFRBench`, `FrontendE2E` | `tests/.../PostgreSql/` | Chạy tay khi cần |
| Thủ công / UAT | Ca kiểm thử Markdown | [test-cases/](test-cases/) | Trước demo |

Nguyên tắc: test **không bao giờ** ghi vào Supabase dùng chung – fixture từ chối mọi host không phải `localhost`.

## Tài liệu

| Tài liệu | Nội dung |
|---|---|
| [test-plan.md](test-plan.md) | Kế hoạch kiểm thử tổng thể |
| [test-cases/](test-cases/) | Ca kiểm thử theo use case (SP-01 → 09, POS-04, POS-08, DT-01…) |
| [test-reports/](test-reports/) | Báo cáo kết quả theo đợt; [final-acceptance-matrix.md](test-reports/final-acceptance-matrix.md) là bảng tổng hợp trạng thái use case |
| [ci-github-actions.md](ci-github-actions.md) | Cách đọc kết quả CI trên PR |
| [e2e-pos-protocol.md](e2e-pos-protocol.md) | Kịch bản E2E bán hàng |
| [nfr-verification.md](nfr-verification.md) | Kiểm chứng yêu cầu phi chức năng |
| [security-audit-20261129.md](security-audit-20261129.md) | Rà soát bảo mật |

## Chạy test trên máy

```bash
# Cần PostgreSQL 17 cục bộ; chuỗi kết nối tới DB "postgres" có quyền tạo database
export ConnectionStrings__CuaHangPostgreSqlTest="Host=127.0.0.1;Port=5432;Database=postgres;Username=postgres;Password=..."
dotnet test --filter "Category!=BrowserE2E&Category!=NFRBench&Category!=FrontendE2E"
```
