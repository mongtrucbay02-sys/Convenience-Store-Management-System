# Tài liệu dự án SmartMart

Tài liệu đánh số theo **vòng đời sản phẩm**: đầu ra của giai đoạn trước là đầu vào của giai đoạn sau. `00` và `09` xuyên suốt; `10` tổng hợp để nộp.

```mermaid
flowchart LR
    S01["01 Khảo sát"] --> S02["02 Định nghĩa SP"] --> S03["03 Yêu cầu"] --> S04["04 Thiết kế"] --> S05["05 Hiện thực"] --> S06["06 Kiểm thử"] --> S07["07 Triển khai"] --> S08["08 Nghiệm thu"]
    PM["00 Quản lý dự án"] -.-> S01
    AI["09 Sử dụng AI"] -.-> S05
    S08 ==> FR["10 Báo cáo cuối kỳ"]
```

| # | Thư mục | Trả lời câu hỏi | Tài liệu chính |
|---|---|---|---|
| 00 | [00-project-management](00-project-management/README.md) | Ai làm gì, khi nào, theo quy trình nào? | Phân công, sprint/milestone, quy trình GitHub, quyết định & duyệt CSDL, ma trận truy vết |
| 01 | [01-survey](01-survey/README.md) | Cửa hàng đang vận hành thế nào, vấn đề ở đâu? | Kế hoạch khảo sát, phỏng vấn, quan sát, phát biểu bài toán |
| 02 | [02-product-definition](02-product-definition/README.md) | Xây sản phẩm gì, cho ai? | [Product vision](02-product-definition/product-vision.md), [persona](02-product-definition/personas-and-roles.md), [scenario](02-product-definition/scenarios.md), phạm vi MVP |
| 03 | [03-requirements](03-requirements/README.md) | Hệ thống phải làm được gì? | [SRS](03-requirements/srs.md), [user story](03-requirements/user-stories.md), [tiêu chí chấp nhận](03-requirements/acceptance-criteria.md), use case, MoSCoW, NFR, [SRS bản cuối](03-requirements/srs-final/) |
| 04 | [04-system-design](04-system-design/README.md) | Thiết kế ra sao? | [Kiến trúc](04-system-design/architecture.md), [ADR](04-system-design/adr/), [CSDL](04-system-design/database/), [API](04-system-design/api/), [sequence](04-system-design/sequences/), [giao diện](04-system-design/ui/) |
| 05 | [05-implementation](05-implementation/README.md) | Code viết và cấu hình thế nào? | Quy ước code, cài đặt môi trường, ghi chú hiện thực từng module |
| 06 | [06-testing](06-testing/README.md) | Làm sao biết hệ thống đúng? | [Test plan](06-testing/test-plan.md), [test case](06-testing/test-cases/), [test report](06-testing/test-reports/), [kiểm tra bảo mật](06-testing/security-audit-20261129.md), [NFR](06-testing/nfr-verification.md) |
| 07 | [07-deployment](07-deployment/README.md) | Đưa lên môi trường chạy thế nào? | Hướng dẫn triển khai, publish, sao lưu/khôi phục |
| 08 | [08-validation](08-validation/README.md) | Người dùng có chấp nhận không? | UAT, biên bản nghiệm thu |
| 09 | [09-ai-usage](09-ai-usage/README.md) | AI được dùng ở đâu, kiểm chứng ra sao? | [Nhật ký sử dụng AI](09-ai-usage/ai-usage-log.md) |
| 10 | [10-final-report](10-final-report/README.md) | Dự án đạt được gì? | [Báo cáo cuối kỳ](10-final-report/bao-cao-cuoi-ky.md), slide, câu hỏi vấn đáp |

Script CSDL nằm ở [`/database`](../database/README.md); mã nguồn ở [`/src`](../src/ConvenienceStore.Web/).

## Đối chiếu với tiêu chí chấm INFO2005

| Tiêu chí rubric | Trọng số | Minh chứng trong repo |
|---|---|---|
| Hình thức báo cáo | 10% | [Báo cáo cuối kỳ](10-final-report/bao-cao-cuoi-ky.md) theo đúng 5 mục gợi ý của giảng viên + tài liệu tham khảo |
| Sử dụng GitHub (Issues, Commits, Milestones, Releases, README) | 20% | Issue theo task có nhãn module + người phụ trách; milestone theo sprint; PR có review và CI; Release gắn tag; [README](../README.md); [quy trình GitHub](00-project-management/README.md#3-quy-trình-trên-github) |
| Phân tích, thiết kế, kiến trúc, kiểm thử, QA | 20% | 02 (vision, persona, scenario) · 03 (user story, acceptance criteria) · 04 ([kiến trúc](04-system-design/architecture.md), ADR, REST API, ERD) · 06 (test plan, test report, CI) |
| Nội dung báo cáo / chất lượng sản phẩm (MVP chạy được, liên hệ lý thuyết, AI có trách nhiệm) | 30% | MVP 9 module chạy trên Supabase; [bảng liên hệ lý thuyết Sommerville](10-final-report/bao-cao-cuoi-ky.md#4-liên-hệ-lý-thuyết); [nhật ký AI](09-ai-usage/ai-usage-log.md) |
| Vấn đáp | 20% | [Câu hỏi dự kiến](10-final-report/cau-hoi-du-kien.md); đóng góp cá nhân xem theo issue/PR của từng thành viên |

| Phần (ma trận nội dung) | CLO | Thể hiện ở |
|---|---|---|
| P.1 Kỹ nghệ phần mềm hiện đại, vòng đời, agile, DevOps (Ch.1, 3, 9, 10) | CLO1 | 00 (sprint = milestone, issue/PR), `.github/workflows` |
| P.2 Vision, persona, scenario, user story, backlog, acceptance criteria (Ch.2, 3) | CLO2 | 02, 03 |
| P.3 Kiến trúc: cloud, microservices, REST, ràng buộc công nghệ (Ch.4, 5, 6) | CLO3 | 04 (architecture, ADR, api) |
| P.4 Bảo mật, lập trình tin cậy, kiểm thử, code review, quản lý mã nguồn, DevOps (Ch.7–10) | CLO4 | 04 §5, 06, CONTRIBUTING, CI |
| P.5 Làm việc nhóm, kế hoạch, MVP, báo cáo kỹ thuật, bảo vệ, AI có trách nhiệm | CLO5 | 00, 09, 10 |
