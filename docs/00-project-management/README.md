# 00 — Quản lý dự án

Khu vực xuyên suốt: ai làm gì, khi nào, theo quy trình nào. Quy tắc đóng góp chi tiết (thay đổi yêu cầu, người dự phòng, CSDL, bí mật) ở [CONTRIBUTING.md](../../CONTRIBUTING.md).

## 1. Nhóm và phân công

| # | Thành viên | GitHub | Module / vai trò | Người dự phòng |
|---|---|---|---|---|
| 1 | Phạm Gia Thăng | `zlatanofficial111-netizen` | SRS, Auth, dịch vụ ghi biến động kho; tổng hợp báo cáo | #2 (dịch vụ kho) |
| 2 | Phan Hải Yến | `phanyen06ym-ien` | Sản phẩm (SP), Nhập hàng (NH), Kho (KHO); **người phụ trách CSDL** | #5, #3 |
| 3 | Nguyễn Thị Thu Hoài | `thuhoai08041986-creator` | Bán hàng (POS), Đổi trả (DT) | #2, #5 |
| 4 | Tạ Quang Huy | `tahuy280726-blip` | Kiểm thử, CI/CD, dữ liệu demo | — |
| 5 | Nguyễn Tiến Trung | `mongtrucbay02-sys` | **Trưởng nhóm** (từ 22/11); Báo cáo (BC), Khách hàng (KH), Khuyến mãi (KM) | #2, #3 |
| 6 | Cao Huyền Trang | `caotrang250226-png` | Khảo sát, thiết kế giao diện, thành phần UI dùng chung, mẫu in | — |

Đóng góp cá nhân kiểm chứng được trên GitHub: lọc issue theo người được gán (`assignee:<login>`), PR theo tác giả, commit theo `git shortlog -sn`.

## 2. Quy trình phát triển: Scrum rút gọn theo tuần

Nhóm làm **lặp ngắn 1 tuần** (Sommerville Ch.3 – agile): mỗi tuần là một **sprint = một milestone** trên GitHub, cuối sprint demo và rút kinh nghiệm (issue "Ghi biên bản demo sprint N").

| Milestone | Hạn | Mục tiêu sprint |
|---|---|---|
| Tuần 3 – Thiết kế & BTQT #1 | 18/10 | SRS v1.0, ERD, OpenAPI, khung dự án, quy ước; nộp bài tập quá trình #1 |
| Tuần 4 – Sprint 1 | 25/10 | Auth, SP-01→09, NH-01→03, giỏ hàng POS, BC-01, KM-01/02, CI build |
| Tuần 5 – Sprint 2: Luồng lõi nhập – tồn – bán | 30/10 | Demo luồng nhập → tồn → bán → hóa đơn; 27 Must; kết quả khảo sát |
| Tuần 6 – Sprint 3 | 06/11 | 6 module chủ chốt (Must + Should) cho báo cáo giữa kỳ |
| Tuần 7 – Sprint 4 | 13/11 | Khách hàng, Khuyến mãi, Đổi trả; kiểm thử phi chức năng; bài tập quá trình #2 |
| Tuần 8 – Sprint 5 | 26/11 | Hoàn thiện, chuyển CSDL sang PostgreSQL/Supabase, viết báo cáo |
| Tuần 9 – Kiểm thử hồi quy, slide, bảo vệ | 29/11 | Đóng băng tính năng, hồi quy, slide |
| Tuần 10 – Hoàn thiện & phát hành | 04/12 | Tái cấu trúc mã nguồn, Release `v1.0.0`, báo cáo cuối kỳ, bảo vệ |

Backlog: SRS liệt kê use case theo mức **MoSCoW** ([moscow-priority.md](../03-requirements/moscow-priority.md)); mỗi use case Must/Should thành một issue `[MÃ-UC] Tên` gán người và milestone.

## 3. Quy trình trên GitHub

### 3.1. Issue

- Mỗi task = 1 issue, tiêu đề `[MÃ] Mô tả` (ví dụ `[SP-05] Cập nhật giá bán`, `[T7-08] Kiểm thử hiệu năng`).
- Bắt buộc: **người được gán**, **milestone**, nhãn **module** và nhãn **loại**.
- Lỗi dùng mẫu [Bug report](../../.github/ISSUE_TEMPLATE/bug_report.md); task dùng mẫu [Task](../../.github/ISSUE_TEMPLATE/task.md).

| Nhóm nhãn | Nhãn |
|---|---|
| Module | `AUTH` `SP` `NH` `KHO` `POS` `DT` `KH` `KM` `BC` |
| Loại việc | `code` `thiết kế` `tài liệu` `kiểm thử` `devops` `quản lý` `bug` `enhancement` |
| Ưu tiên MoSCoW | `Must` `Should` `Could` |
| Quy trình | `thay đổi yêu cầu` (đổi đặc tả, xem CONTRIBUTING mục 1) |

### 3.2. Nhánh và Pull Request

```text
main      ── bản phát hành, chỉ nhận PR từ develop, gắn tag vX.Y.Z
develop   ── nhánh tích hợp, mọi PR tính năng vào đây
feature/<mã>-<mô-tả>   fix/<mã>-<mô-tả>   docs/<mô-tả>   refactor/<mô-tả>
```

1. Tạo nhánh từ `develop`, commit nhỏ, thông điệp dạng `feat(pos): ...`, `fix(sp): ...`, `docs: ...`, `test: ...`, `ci: ...`, `refactor: ...`.
2. Mở PR vào `develop`, điền mẫu PR, ghi `Closes #<issue>`.
3. **Code review**: tối thiểu 1 người duyệt – người dự phòng của module hoặc người được CODEOWNERS chỉ định. Thay đổi CSDL bắt buộc #2 duyệt.
4. **CI xanh** (`ci.yml`: guard + build & test) mới được merge. PR có thay đổi POS chạy thêm `e2e.yml`.
5. Merge → issue tự đóng → xóa nhánh.

### 3.3. Release

Khi `develop` ổn định cuối đợt: PR `develop → main`, merge, rồi gắn tag:

```bash
git switch main && git pull
git tag -a v1.0.0 -m "SmartMart v1.0.0 – MVP cuối kỳ"
git push origin v1.0.0     # release.yml tự build, đóng gói và tạo GitHub Release
```

Phiên bản theo **SemVer**: `MAJOR.MINOR.PATCH` (sửa lỗi tăng PATCH, thêm tính năng tăng MINOR).

### 3.4. Definition of Done

Một issue chỉ đóng khi: code đã merge vào `develop` qua PR có review; CI xanh; có test cho logic mới; tài liệu liên quan (SRS, API, thiết kế) đã cập nhật; dùng AI thì đã ghi nhật ký.

## 4. Tài liệu trong thư mục này

| Tài liệu | Nội dung |
|---|---|
| [traceability-matrix.md](traceability-matrix.md) | Ma trận truy vết yêu cầu → thiết kế → code → test |
| [decisions/](decisions/) | Quyết định của nhóm, biên bản duyệt thay đổi CSDL theo tuần, kịch bản giữa kỳ |
| [tien-do-tuan-8-9.md](tien-do-tuan-8-9.md) | Tiến độ tuần 8–9 |
| [templates/](templates/) | Mẫu tài liệu, mẫu biên bản họp |
