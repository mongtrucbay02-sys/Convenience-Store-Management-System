# BÁO CÁO CUỐI KỲ – HỆ THỐNG QUẢN LÝ CỬA HÀNG TIỆN LỢI SMARTMART

Học phần INFO2005 – Công nghệ phần mềm · Nhóm 7 · Kho mã nguồn: <https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System>

> Bản Markdown này là nội dung báo cáo dạng văn bản, bám đúng 5 mục gợi ý của giảng viên. Mỗi mục trỏ tới tài liệu gốc trong `docs/00`–`09` và minh chứng trên GitHub (issue, PR, release). Bản này dùng để **lưu và truy vết nội dung** trong repo. **Bản nộp** là Google Docs của nhóm do #1 tổng hợp theo phân công ([#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257)), cập nhật đến 02/12/2026 và xuất Word/PDF: [Bao-cao-cuoi-ky_Nhom7_ban-tong-hop_PhamGiaThang_02-12-2026.docx](Bao-cao-cuoi-ky_Nhom7_ban-tong-hop_PhamGiaThang_02-12-2026.docx) và tệp `.pdf` cùng tên (quyết định của #5 ngày 02/12). Markdown không thay thế bản nộp khi chưa có quyết định chung. Số liệu chốt theo tag `v1.0.0` (`main` `d2b02a7`); thay đổi sau tag ghi riêng ở cuối tệp. Ảnh nằm trong `assets/github` (repo) và `assets/ui` (giao diện).

---

## 1. Giới thiệu chung

### 1.1. Lý do chọn đề tài

Cửa hàng tiện lợi độc lập thường quản lý bằng sổ tay, bảng tính và phần mềm bán hàng rời rạc. Khảo sát (mô phỏng có kiểm soát, [01-survey](../01-survey/README.md)) chỉ ra bốn vấn đề chính: tồn kho không khớp sau nhập/bán, khó tra lại hóa đơn, kiểm kê lệch không có quy trình duyệt và đối soát cuối ngày tốn thời gian ([problem-statement](../01-survey/analysis/problem-statement.md)).

### 1.2. Mục tiêu và phạm vi (tầm nhìn sản phẩm)

> SmartMart là hệ thống quản lý nghiệp vụ trên nền web, gọn và phù hợp với một cửa hàng tiện lợi độc lập, giúp thu ngân, nhân viên kho và chủ cửa hàng phối hợp tra cứu sản phẩm, ghi nhận giao dịch, nhận hàng, kiểm kê và đối soát trên dữ liệu có trạng thái và trách nhiệm rõ ràng. ([product-vision](../02-product-definition/product-vision.md))

- **Trong phạm vi:** 9 module – Xác thực, Sản phẩm, Nhập hàng, Kho, Bán hàng (POS), Đổi trả, Khách hàng, Khuyến mãi, Báo cáo; 3 vai trò AD (quản lý), TN (thu ngân), NK (nhân viên kho).
- **Ngoài phạm vi:** chuỗi nhiều chi nhánh, thương mại điện tử, thanh toán qua ngân hàng, ứng dụng di động riêng.
- **MVP:** 27 use case Must + các use case Should; đã cắt AUTH-04 và tính năng AI-01 (gợi ý số lượng nhập) theo quyết định ở issue #257 ([SRS bản cuối](../03-requirements/srs-final/SRS_ban-cuoi_tong-hop-thay-doi.md)).

### 1.3. Ý nghĩa thực tế

Giữ tồn kho đúng theo từng giao dịch (thẻ kho), hóa đơn tra lại và in lại được, giá bán và điểm thưởng có lịch sử, phân quyền thao tác nhạy cảm (đổi giá, hủy hóa đơn, duyệt kiểm kê) – đủ để một cửa hàng nhỏ vận hành và đối soát hằng ngày.

---

## 2. Phân tích và thiết kế sản phẩm

### 2.1. Phân tích nhu cầu người dùng

| Sản phẩm phân tích | Nội dung | Tài liệu |
|---|---|---|
| Persona | PP-01 Chủ cửa hàng kiêm quản lý, PP-02 Thu ngân, PP-03 Người phụ trách hàng và kiểm kê | [personas-and-roles](../02-product-definition/personas-and-roles.md) |
| Scenario | 5 kịch bản: tìm hàng khi không quét được mã; nhập hàng có chênh lệch; kiểm kê lệch; đối soát cuối ngày; in lại hóa đơn | [scenarios](../02-product-definition/scenarios.md) |
| User story | US-01 → US-12 dạng *As a / I want / So that*, liên kết FR và scenario | [user-stories](../03-requirements/user-stories.md) |
| Backlog | Use case theo module (AUTH, SP, NH, KHO, POS, DT, KH, KM, BC) xếp MoSCoW; mỗi use case là một issue GitHub có milestone | [moscow-priority](../03-requirements/moscow-priority.md), issue #23 → #67, #83 → #110 |
| Tiêu chí chấp nhận | Given/When/Then cho từng story, ma trận truy vết 27 Must | [acceptance-criteria](../03-requirements/acceptance-criteria.md), [ma trận 27 Must](../03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md) |

### 2.2. Yêu cầu chức năng và phi chức năng

- Chức năng: [functional-requirements](../03-requirements/functional-requirements.md), [use case](../03-requirements/use-cases/README.md), [quy tắc nghiệp vụ](../03-requirements/business-rules.md).
- Phi chức năng (NFR-01 → 10): khả dụng, hiệu năng, bảo mật, toàn vẹn, truy vết, tương thích, bảo trì, bản địa hóa – [non-functional-requirements](../03-requirements/non-functional-requirements.md); kết quả kiểm chứng: [nfr-verification](../06-testing/nfr-verification.md).

### 2.3. Kiến trúc, CSDL và lựa chọn công nghệ

Chi tiết: [architecture.md](../04-system-design/architecture.md).

- **Kiến trúc:** modular monolith ASP.NET Core 10 – mỗi nghiệp vụ một module `Modules/<Tên>/{Controllers, Services, Models, Views}`, tự đăng ký dịch vụ qua `<Tên>Module.cs`. Mỗi module có trang Razor và REST API `/api/v1/...` dùng chung tầng Service.
- **Cloud:** CSDL PostgreSQL 17 trên Supabase (DBaaS), kết nối SSL VerifyFull bằng role chỉ đọc/ghi dữ liệu ([ADR-003](../04-system-design/adr/ADR-003-chuyen-csdl-postgresql-supabase.md)).
- **CSDL:** 31 bảng, 3 view; giá, tồn, điểm có bảng lịch sử; khóa lạc quan `phien_ban`; RLS bật mọi bảng ([database](../04-system-design/database/), [`/database`](../../database/README.md)).

| Công nghệ | Ưu điểm | Nhược điểm / chấp nhận |
|---|---|---|
| ASP.NET Core MVC (Razor) | Một ngôn ngữ C# cho giao diện và API; render phía server, ít JS | Giao diện kém “động” hơn SPA; đổi từ React theo [ADR-002](../04-system-design/adr/ADR-002-giao-dien-razor-mvc.md) để kịp tiến độ |
| EF Core + PostgreSQL | Migration có kiểm soát, LINQ an toàn, PostgreSQL có CHECK/trigger/RLS mạnh | Phải chuyển từ MySQL giữa dự án (PR #286) |
| Supabase | Không tự vận hành máy chủ CSDL, có sao lưu, quản lý role | Phụ thuộc dịch vụ ngoài; cần quy tắc chặt cho CSDL dùng chung |
| Modular monolith | Đơn giản triển khai, giao dịch ACID nhiều bảng | Không scale độc lập từng module (không cần ở quy mô 1 cửa hàng) |

### 2.4. Thiết kế chức năng và lập trình theo thiết kế

| Module | Use case | Thiết kế | Mã nguồn |
|---|---|---|---|
| Sản phẩm | SP-01 → 09 | [API products](../04-system-design/api/products.md), [ERD sản phẩm – nhập hàng](../04-system-design/database/product-purchase/); chi tiết: [phần SP/NH/KHO](drafts/bao-cao-sp-nh-kho-236.md) | `Modules/Products` |
| Nhập hàng, Kho | NH-01 → 09, KHO-01 → 08 | [sequence NH-06](../04-system-design/sequences/nh-06/), [sequence KHO-04](../04-system-design/sequences/kho-04/) | `Modules/Purchasing`, `Modules/Inventory` |
| Bán hàng, Đổi trả | POS-01 → 12, DT-01 → 08 | [API sales](../04-system-design/api/sales.md), [API returns](../04-system-design/api/returns.md), [sequence POS-07](../04-system-design/sequences/pos/POS-07-sequence.md) | `Modules/Pos`, `Modules/Returns` |
| Khách hàng, Khuyến mãi, Báo cáo | KH-01 → 08, KM-01 → 06, BC-01 → 12 | [OpenAPI báo cáo – KH – KM](../04-system-design/api/openapi-report-customer-promotion.yaml), [sequence KH-06/BC-08](../04-system-design/sequences/kh06-bc08.md) | `Modules/Customers`, `Modules/Promotions`, `Modules/Reports` |
| Xác thực | AUTH-01 → 10 | [openapi-auth](../04-system-design/api/openapi-auth.yaml), [giải thích AUTH](../04-system-design/api/auth-giai-thich.md) | `Modules/Auth` |

Giao diện: mockup và hướng dẫn trong [04-system-design/ui](../04-system-design/ui/README.md); ảnh màn hình thật trong [assets/ui](assets/ui/).

### 2.5. Chất lượng và vận hành

| Khía cạnh | Cách làm |
|---|---|
| Bảo mật | Cookie phiên HttpOnly + SameSite=Strict, chống CSRF, mật khẩu băm (ASP.NET Identity PasswordHasher), phân quyền theo mã quyền ở server, RLS ở CSDL, `.env` không commit ([security-audit](../06-testing/security-audit-20261129.md)) |
| Lập trình tin cậy | Lỗi nghiệp vụ thống nhất `LoiNghiepVu`; khóa lạc quan; `SELECT … FOR UPDATE` khi trừ tồn; ràng buộc CHECK ở CSDL (PR #310) |
| Kiểm thử | 1014 test tự động tại tag `v1.0.0` (unit, integration trên PostgreSQL 17 tạm, HTTP) và E2E Playwright cho POS; test plan và báo cáo ở [06-testing](../06-testing/README.md) |
| Code review | Mọi thay đổi qua PR vào `develop`, CODEOWNERS theo module, CSDL chỉ #2 duyệt |
| Quản lý mã nguồn | Git flow rút gọn `main ← develop ← feature/*`; commit theo quy ước `feat/fix/docs/test/ci/refactor` |
| DevOps | GitHub Actions: `ci.yml` (guard + build + test), `e2e.yml` (POS trên trình duyệt thật), `release.yml` (tag → Release) |

---

## 3. Quy trình cộng tác trên GitHub và sử dụng công cụ AI

### 3.1. Cách nhóm dùng Issues, Commits, Milestones, Releases, README

- **Issues:** mỗi use case/task là một issue, có người được gán, milestone, nhãn module (`SP`, `POS`, …) và loại việc (`code`, `tài liệu`, `kiểm thử`…). Lỗi dùng mẫu Bug report.

  ![Danh sách issue của milestone Tuần 8, có nhãn loại việc và module](assets/github/01-issues-milestone-tuan8.png)

- **Milestones:** mỗi tuần một sprint (Tuần 3 → Tuần 10), cuối sprint có issue biên bản demo (#32, #68, #100, #192, #241).

  ![Các milestone sprint đã hoàn thành 100%](assets/github/02-milestones.png)

- **Pull Request & review:** nhánh `feature/*`, `fix/*` → PR vào `develop` → review + CI xanh → merge (ví dụ #207, #286, #294, #305, #310, #312). PR #312 (tái cấu trúc) được trưởng nhóm approve; commit sửa lỗi phát hiện khi chạy thử được thêm vào cùng PR trước khi merge:

  ![PR #312: review approve và các commit](assets/github/03-pr312-review.png)

  CI chạy tự động trên PR: `Guard`, `Build & test (PostgreSQL 17)` và `E2E POS` đều đạt:

  ![PR #312: 3 job CI/E2E đều đạt](assets/github/04-pr312-checks.png)

- **Releases:** đẩy tag `v1.0.0` trên `main` → workflow `release.yml` build, đóng gói và tạo Release kèm `smartmart-v1.0.0.zip`.

  ![Release SmartMart v1.0.0](assets/github/05-release-v1.0.0.png)

  ![Gói phát hành và người đóng góp](assets/github/06-release-assets.png)

- **README:** giới thiệu, kiến trúc, cách chạy, kiểm thử, quy trình và thành viên ([README](../../README.md)).

Chi tiết quy trình: [00-project-management](../00-project-management/README.md#3-quy-trình-trên-github).

### 3.2. Nhật ký sử dụng công cụ AI

Nhóm ghi mỗi lần dùng AI theo cấu trúc **AI gợi ý → thành viên kiểm chứng/sửa/loại bỏ → thành viên quyết định**: [ai-usage-log.md](../09-ai-usage/ai-usage-log.md). Nguyên tắc: không đưa mật khẩu, chuỗi kết nối, dữ liệu khách hàng thật vào AI; mọi code do AI gợi ý phải đọc diff, có test và qua review như code thường.

### 3.3. Phân công và đóng góp đối chiếu trên GitHub

| Thành viên | Module / vai trò | Issue tiêu biểu | PR tiêu biểu |
|---|---|---|---|
| #1 Phạm Gia Thăng | **Chủ trì:** tổng hợp và viết báo cáo cuối kỳ cho cả nhóm theo phân công, slide tổng quan; [SRS bản cuối](../03-requirements/srs-final/SRS_ban-cuoi_tong-hop-thay-doi.md) và [ma trận 27 Must](../03-requirements/ma-tran-truy-vet-27-must_SRS-chinh-thuc.md); Auth (AUTH-01 → 03, 05 → 10); dịch vụ ghi nhận biến động kho; [ADR-001/002/003](../04-system-design/adr/), quy ước API; nhật ký duyệt CSDL, [biên bản duyệt cấu trúc `PostgreSqlBaseline`](../00-project-management/decisions/T9-duyet-csdl-PostgreSqlBaseline_28-11-2026.md), [đối chiếu API với code](../04-system-design/api/DOI-CHIEU-API-CODE_30-11-2026.md). **Phối hợp:** review PR của Yến (security contract) và Huy (kiểm thử, hồ sơ QA); duyệt code KM-01 → 04 của Trung | [#7](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/7), #23 → #29, #83 → #85, [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257) | **Chủ trì:** báo cáo, slide [#303](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/303), [#317](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/317); SRS [#231](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/231), [#301](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/301); Auth [#135](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/135), [#137](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/137), [#271](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/271); kho [#136](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/136), [#198](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/198); ADR, API [#133](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/133), [#281](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/281); duyệt CSDL, đối chiếu API [#302](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/302); thay đổi yêu cầu [#230](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/230). **Phối hợp (review):** [#300](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/300), [#304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304), [#308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308); [#123](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/123) → [#126](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/126) |
| #2 Phan Hải Yến | SP, NH, KHO; CSDL | #56 → #67, #89 → #96, #143 → #147, #173, #174, #293 | #204, #207, #221, #227 → #229, #286, #294, #306, #310 |
| #3 Nguyễn Thị Thu Hoài | POS, DT | #33 → #38, #97 → #99, #148 → #150, #177 → #180, #237 → #239 | #206, #209 → #217, #284, #285, #287, #307 |
| #4 Tạ Quang Huy | Kiểm thử, CI/CD | #14 → #17, #40 → #43, #102, #104, #183, #243, #244, #264 | #304, #308 |
| #5 Nguyễn Tiến Trung | BC, KH, KM; trưởng nhóm | #45 → #48, #105 → #109, #152 → #159, #184 → #188, #246 → #252 | #205, #212, #232, #275, #289, #305 |
| #6 Cao Huyền Trang | Khảo sát, giao diện, mẫu in | #54, #55, #70 → #72, #111, #113, #161 → #163, #189 → #193 | #309 (UI chung, POS, mẫu in, responsive) |

---

## 4. Liên hệ lý thuyết

Đối chiếu với Sommerville, *Engineering Software Products* (2020): khái niệm → quyết định của nhóm → minh chứng trên GitHub → phản biện.

| # | Khái niệm (chương) | Quyết định của nhóm | Minh chứng trên GitHub | Phản biện (phù hợp / không áp dụng & vì sao) |
|---|---|---|---|---|
| 1 | Product vision, MVP (Ch.1) | Vision 1 đoạn cho 1 cửa hàng độc lập; MVP = 27 Must, cắt AUTH-04, AI-01 | `docs/02-product-definition`, milestone Tuần 5, issue #257 | Phù hợp: nhóm 6 người, 6 tuần lập trình buộc phải giới hạn phạm vi. Hạn chế: khảo sát là mô phỏng, vision chưa được chủ cửa hàng thật xác nhận |
| 2 | Agile, Scrum (Ch.2) | Sprint 1 tuần = milestone; demo và rút kinh nghiệm cuối sprint | Milestone 1–7, issue #32, #68, #100, #192, #241 | Phù hợp một phần: có sprint và demo, nhưng không có daily scrum hay product owner bên ngoài; lịch tuần 8–9 bị dồn |
| 3 | Persona, scenario, user story (Ch.3) | 3 persona, 5 scenario, 12 user story, use case thành issue | `docs/02`, `docs/03`, issue #23 → #67 | Phù hợp: giúp chia việc theo use case. Phản biện: persona là proto-persona chưa phỏng vấn người thật |
| 4 | Kiến trúc phân tầng, modular (Ch.4) | Modular monolith: `Modules/<Tên>/{Controllers,Services,Models,Views}`, phụ thuộc một chiều | `docs/04-system-design/architecture.md`, PR tái cấu trúc mã nguồn (Tuần 10), #280 | Phù hợp: ranh giới module rõ, làm song song theo người. Ban đầu code POS nằm ngoài `Modules/` và SP có 21 controller nhỏ – đã gộp lại cho dễ hiểu |
| 5 | Cloud-based software (Ch.5) | CSDL trên Supabase (DBaaS), ứng dụng chạy độc lập | ADR-003, PR #281, #286, issue #283, #293 | Phù hợp: không tự vận hành DB. Chưa triển khai ứng dụng lên cloud HTTPS (#242 đóng “not planned”) |
| 6 | Microservices (Ch.6) | **Không dùng** microservices | ADR-001, architecture §6 | Không phù hợp: 1 cửa hàng, giao dịch bán cần ACID trên nhiều bảng; chi phí vận hành và nhất quán phân tán lớn hơn lợi ích |
| 7 | RESTful service (Ch.6) | API `/api/v1/<tài-nguyên>`, JSON, mã lỗi HTTP chuẩn, OpenAPI | Issue #4, #5, #10, #21, #50; `docs/04-system-design/api` | Phù hợp: trang Razor và API dùng chung service; API sẵn cho client khác (mobile) sau này |
| 8 | Security & privacy (Ch.7) | Phiên cookie, phân quyền server, RLS, không commit bí mật, role DB tối thiểu | Issue #44, #183, #293; PR #298 → #300, #306; `ci.yml` guard | Phù hợp. Hạn chế: chưa có HTTPS công khai, chưa kiểm thử xâm nhập |
| 9 | Reliable programming (Ch.8) | Khóa lạc quan, khóa dòng khi trừ tồn, ràng buộc CHECK, lỗi nghiệp vụ thống nhất | PR #204, #207, #310; dịch vụ kho #29 | Phù hợp: bán đồng thời không làm tồn âm. Một số service còn dài (POS > 500 dòng) – nợ kỹ thuật |
| 10 | Testing (Ch.9) | Unit + integration trên PostgreSQL tạm + HTTP + E2E Playwright; test plan, test report | Issue #15, #16, #42, #43, #104, #243, #244, #264; PR #304, #308 | Phù hợp: 1014 test chạy mỗi PR (tại tag `v1.0.0`). Chưa có UAT với người dùng thật đủ lớn |
| 11 | DevOps & code management (Ch.10) | Git flow rút gọn, PR + review, CODEOWNERS, CI/CD 3 workflow, Release theo tag | Issue #14, #18, #40; `.github/workflows`; Release `v1.0.0` | Phù hợp ở mức CI và Release. Không có continuous deployment vì chưa có môi trường production |

---

## 5. Kết quả thực hiện

### 5.1. Sản phẩm / MVP

![Màn hình thanh toán POS](assets/ui/pos-cash-1366-viewport.png)

![In lại hóa đơn K80](assets/ui/invoice-reprint-1366-viewport.png)

![Báo cáo tồn kho](assets/ui/report-inventory-1366-viewport.png)

Kịch bản demo: đăng nhập NK → nhập hàng (NH-04 → 06) → xem tồn và thẻ kho → đăng nhập TN → bán hàng có khuyến mãi, gắn khách tích điểm (POS-01 → 07) → in hóa đơn → trả hàng (DT-02) → đăng nhập AD → xem báo cáo doanh thu, lợi nhuận, tồn kho.

### 5.2. Đánh giá kết quả

| Hạng mục | Kết quả |
|---|---|
| Chức năng | 9 module chạy trên Supabase; trạng thái từng use case: [final-acceptance-matrix](../06-testing/test-reports/final-acceptance-matrix.md) |
| CSDL | 31 bảng, 3 view, RLS, ràng buộc CHECK; dữ liệu demo bằng `tools/DemoData` |
| Kiến trúc | Modular monolith, 9 module + Shared, API REST song song trang Razor |
| Kiểm thử | CI xanh tại tag `v1.0.0` (`main` `d2b02a7`): 1014/1014 test; E2E POS đạt trên `6c6bd1c` (cùng tree với tag). Mốc trước: 979/979 tại `94e59cf`, 904/904 tại `b3159dd` |

### 5.3. Hạn chế

- Khảo sát và persona là mô phỏng, chưa có người dùng thật xác nhận; UAT quy mô nhỏ.
- Chưa triển khai bản web công khai HTTPS (chạy bằng `dotnet run`), chưa có continuous deployment.
- Tính năng AI-01 (gợi ý số lượng nhập) đã cắt khỏi phạm vi; chỉ có thiết kế.
- Một số service lớn (POS, đổi trả, báo cáo) cần tách nhỏ tiếp; tên lớp còn trộn Việt/Anh.

### 5.4. Hướng phát triển

Triển khai lên cloud có HTTPS và CD; thanh toán chuyển khoản/QR; ứng dụng di động cho kiểm kê dùng chính API hiện có; hiện thực AI-01 dựa trên lịch sử bán; mở rộng nhiều chi nhánh khi có nhu cầu (khi đó mới cân nhắc tách service).

---

## Tài liệu tham khảo

1. I. Sommerville, *Engineering Software Products: An Introduction to Modern Software Engineering*, Pearson Education, 2020.
2. I. Sommerville, *Software Engineering*, 10th Edition, Pearson, 2016.
3. R. S. Pressman, B. R. Maxim, *Software Engineering: A Practitioner's Approach*, 9th Edition, McGraw-Hill, 2020.
4. Microsoft, *ASP.NET Core documentation*, <https://learn.microsoft.com/aspnet/core>.
5. Supabase, *Documentation*, <https://supabase.com/docs>.

---

## Thay đổi sau tag `v1.0.0`

Số liệu trong báo cáo chốt tại tag `v1.0.0` (`main` `d2b02a7`, 02/12/2026). Các thay đổi dưới đây vào sau tag, ghi riêng và không tính vào số liệu:

| PR | Nội dung | Trạng thái (02/12) |
|---|---|---|
| [#314](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/314) | Phần báo cáo SP/NH/KHO (#2) | Đã gộp vào `main` |
| [#315](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/315) | Sửa khởi tạo Admin đầu tiên (advisory lock), vào `develop` | Mở |
| [#316](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/316) | #2 ghi nhận DB-05 và `__EFMigrationsHistory` trên Supabase; chưa kiểm chứng độc lập | Mở |
| [#317](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/317) | Báo cáo cuối kỳ bản tổng hợp (Word/PDF) của #1 | Mở |
