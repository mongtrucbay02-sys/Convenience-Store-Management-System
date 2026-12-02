# Đối chiếu và bổ sung công việc từng tuần của Huy — 29/11/2026

**Mốc review bổ sung:** [c4efad30 evidence index](test-reports/evidence/README.md) ghi 915/915 regression, 4/4 browser và benchmark schema v2 ở đúng source; các bảng 139b bên dưới là lịch sử. Review RV308 yêu cầu sửa policy/safety/documentation; source remediation chưa được nhận PASS từ c4. [Owner, kế hoạch và retest](pr308-remediation-handoff-20261129.md) phân biệt phần Huy thực hiện với các release/human-review gates còn mở. Giữ Release HOLD.

## 1. Phạm vi và trạng thái

Đối chiếu toàn bộ **28 issue có assignee `tahuy280726-blip`**, gồm cả issue đã đóng, với kế hoạch tuần ghi ngay trong body và quyết định hợp nhất BL-R08 tại [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264). Tại thời điểm kiểm tra: **7 issue OPEN, 21 CLOSED `not_planned`**. Đóng để hợp nhất không có nghĩa công việc kỹ thuật đã PASS. Không tìm thấy issue tuần 1–2 trong tập phân công này; không suy ra hai tuần đó đã hoàn thành.

Nhánh bổ sung bắt đầu từ develop `b3159dd817cd17b0a67c9f93a713def62429344a`. [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) đã được Yến review độc lập và Trung merge lúc **10:14:23 ngày 29/11/2026 (UTC+7)**. CI sau merge đã được tải và kiểm chứng; trạng thái Draft/chờ nghiệm thu của các snapshot trước đã hết hiệu lực đối với riêng PR này. **Release Gate của hệ thống vẫn HOLD.**

Tài liệu này ghi công việc bổ sung hiện tại và giới hạn bằng chứng. Nó không xác nhận ngược rằng demo, backup staging hoặc báo cáo đã diễn ra đúng hạn của sprint lịch sử. Không mở lại các issue nguồn đã hợp nhất, không thay owner/điểm công/hạn, không tự đóng issue cuối kỳ.

## 2. Đối chiếu đủ 28 issue

| Tuần | Issue nguồn | Đầu mối hiện hành | Phần đã có hoặc được bổ sung | Phần còn cần hoàn tất/xác nhận |
|---|---|---|---|---|
| 3 | #13 bàn giao UI | #254 | Truy vết trách nhiệm bàn giao được giữ | Trang xác nhận hồ sơ UI; không tạo chứng nhận bàn giao cũ |
| 3 | #14 CI build | #242 / #264 | CI build/test, TRX, provenance; thêm cổng tạo gói ứng viên | Trung xác nhận required checks trên main; có workflow không đồng nghĩa đã bắt buộc merge |
| 3 | #15 test plan | #264 | Test plan đã tích hợp qua #304 | Review/phê duyệt ứng viên phát hành cuối |
| 3 | #16 27 Must | #264 | Ma trận chính thức 27 ID, test method, actor, tiêu chí và evidence theo nguồn SRS #301 | SRS cuối và nghiệm thu từng UC; chức năng CUT không ghi PASS |
| 3 | #17 CSDL/migration | #293 / #242 | Hướng dẫn kết nối, DB TLS; quy trình deployment/migration có kiểm soát | Yến/Trung duyệt adoption/migration/rollback/role; không tự chạy shared Supabase |
| 4 | #39 Projects/MoSCoW | #257 / #264 | Truy vết issue, tuần, MoSCoW qua ma trận | Quyết định quản trị scope; không dựng Projects trùng sau hợp nhất |
| 4 | #40 test CI/môi trường/seed | #103 / #264 | PG17 cô lập; bổ sung seed 100 sản phẩm, 60 ngày và rehearsal tự động | CI đúng HEAD mới và Trung đối soát dữ liệu |
| 4 | #41 quy trình defect | #264 | Template, mục tiêu sửa lỗi cao 2 ngày đã có | Nhãn cao/trung bình/thấp chưa quan sát được trong danh sách nhãn repo; cần người quản lý cấu hình |
| 4 | #42 AUTH/SP/NH/POS | #264 | Bổ sung 11 case HTTP NH-02/03, ngừng/xóa NCC, quyền và CSRF; local 11/11 | CI mới, review acceptance; defect thực tế ghi theo mẫu, không tạo defect giả |
| 4 | #43 API AUTH/SP | #264 | Suite hiện hữu có kết quả riêng trong post-merge 904/904 | Nghiệm thu toàn bộ scope cuối |
| 4 | #44 cấu hình bảo mật | #44 OPEN | Env/.gitignore; thêm Gitleaks current tree + fetched history, redaction và guard CI | Đổi mật khẩu Admin thực tế phải do người có quyền môi trường xác nhận; không thay bằng test đổi mật khẩu giả lập |
| 5 | #101 backup trước demo | #264 | Bổ sung dump dữ liệu demo thật sự được tạo và restore PG17 cô lập | Backup staging sprint 2 lịch sử chưa xác minh; backup môi trường bảo vệ cần đúng dữ liệu/ngày được duyệt |
| 5 | #102 luồng lõi/tranh tồn | #264 | Regression nhập/tồn/bán/hóa đơn/concurrency đã có; mapping rõ method | Acceptance scope cuối và defect còn mở |
| 5 | #103 dữ liệu demo | #103 OPEN | Tool, runner, CI, đối soát BC-02/03/06, seed lặp từ trống, dump/restore 31 bảng | Trung review độc lập số liệu; không tự đánh dấu phần review của Trung |
| 5 | #104 API nhập/bán | #264 | Test HTTP/PostgreSQL và tồn sau giao dịch đã có | Review từng tiêu chí cuối |
| 5 | #115 demo sprint 2 | #257 / #103 / #264 | Bộ seed/traceability hiện tại hỗ trợ rehearsal mới | Không có bằng chứng buổi demo lịch sử hoặc đủ 27 Must từng được nghiệm thu |
| 6 | #151 regression/staging/backup | #264 / #242 | Regression, test cases bổ sung và rehearsal backup | Staging/HTTPS thực tế, backup staging cũ và scope phát hành |
| 6 | #164 báo cáo giữa kỳ | #257 | Bổ sung hồ sơ QA cuối kỳ để tích hợp | Không xác nhận thay báo cáo giữa kỳ lịch sử; Thăng điều phối báo cáo chung |
| 7 | #181 backup trước demo | #264 | Cùng rehearsal dữ liệu demo + restore có thể tái lập | Bằng chứng backup sprint 3 đúng ngày/môi trường chưa xác minh |
| 7 | #182 KH/KM/POS/DT | #264 | Giữ coverage đang có và ghi rõ BL-R03.1/CUT/LOCKED trong ma trận | Backend #305/#307 và rollout freeze được duyệt; cần regression tại SHA tích hợp |
| 7 | #183 NFR | #264 | NFR-HN/BM/TC có tiêu chí, phương pháp, evidence và phần NOT VERIFIED; mở rộng 4 browser | HN theo thời gian người dùng thực, TC trên máy trạm/máy in, runtime ACL/TO-BE và review toàn nhóm |
| 8 | #242 deploy/README | #242 OPEN | Runbook sạch, demo rehearsal, CI và gói ứng viên có cổng QA | Quyết định online/HTTPS, môi trường/quyền triển khai, migration/rollback, main required checks |
| 8 | #243 DT/E2E/report | #264 | Test report, mapping và phạm vi DT được giữ | Backend CUT mới, loyalty freeze, acceptance tại SHA tích hợp |
| 8 | #244 browser trước deploy | #244 OPEN | Test POS có Chrome/Edge/Firefox/Chromium, viewport 360/1366/1920; cổng package cần browser PASS | CI browser mới; CD thực tế phải nối cổng này và chứng minh lỗi chặn deploy sau khi #242 được duyệt |
| 8 | #245 chương báo cáo | #245 OPEN | DOCX 8 trang, phương pháp chức năng + đủ NFR-HN/BM/TC, CI/deploy/backup và nguồn | Yến/Thăng review; tích hợp vào DOCX chung, không tự phê duyệt nội dung |
| 9 | #264 hồi quy/report cuối | #264 OPEN | Post-merge 904/904 + Chromium 1/1 đã xác minh; bổ sung traceability, NH-03, seed, secrets, gate | Chạy CI cho revision mới; freeze SHA, exact role/ACL, full NFR và các owner gate |
| 9 | #265 slide | #265 OPEN | PPTX 10 slide theo template nhóm tại #303; có speaker notes/Q&A và evidence | Trang xác nhận template đúng yêu cầu; review và ghép deck chung |
| Liên tuần | #76 tech stack | #257 | Tài liệu thống nhất .NET 10/PostgreSQL 17 theo source thực | Phê duyệt hồ sơ chung theo owner, không tự xác nhận thay cả nhóm |

## 3. Kết quả đã kiểm chứng trên develop sau merge #304

| Loại | Run / artifact | Kết quả đọc từ TRX |
|---|---|---|
| Regression/API/PG17 | [46219441132](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132), [ZIP 15292424460](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441132/artifacts/15292424460) | 904/904 PASS; 0 FAIL, 0 SKIP; 904 tên kết quả duy nhất |
| Chromium POS | [46219441163](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163), [ZIP 15293625219](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46219441163/artifacts/15293625219) | 1/1 PASS; 0 FAIL, 0 SKIP |

Cả hai là `push` trên `develop`, run attempt 1, source và checkout đều bằng `b3159dd817cd17b0a67c9f93a713def62429344a`. Đã kiểm cả 6 payload trong manifest. SHA-256 ZIP regression: `9cd1d0c707c9eefed4a8d5f4295ab9e1e4fdf424009cc1b0ecd3c2992bee38ca`; browser: `61287fd76c08a20879e2cbbccf7dd0fae3de79ab94c477a4b537f5b7e503c4b1`. Artifact này không chứa 11 test NH-03 mới hoặc 4 browser mới. Các workflow khác chỉ chạy theo PR không được tính là đã chạy post-merge.

## 4. Phần triển khai mới và kiểm tra trước CI — lịch sử preflight

- **NH-03/NH-02:** 11/11 HTTP test PASS trên PG17.12 loopback riêng, .NET 10.0.404. Test source SHA-256 `eb68ad0dbe4c994c400e3b7066390739737070efcfb2ffadfbdb9e66f0f8a61f`; TRX SHA-256 `40493aa5ecd8961f6c82aa336473b2a13230e1ab2899ee10c00905a1b60a4077`. Đây là preflight working tree, chưa thay evidence CI đúng commit.
- **Demo:** 5 danh mục, 5 NCC, 100 sản phẩm, 20 phiếu nhập, 120 hóa đơn trong 60 ngày. Đối soát 40.000 nhập / 480 bán / 39.520 tồn, doanh thu BC-02/03 6.960.000 đồng, quỹ cuối 7.960.000 đồng, giá trị tồn BC-06 326.040.000 đồng. Restore khớp fingerprint của 31 bảng và schema; 17 trigger còn bật. Seed lần hai bị từ chối mà không đổi dữ liệu; seed vào CSDL trống khác cho cùng số liệu nghiệp vụ. Đây là dữ liệu giả lập và snapshot hóa đơn có chủ đích, không phải kiểm thử POS checkout.
- **Cleanup:** 8/8 tình huống kiểm tra ownership, name collision, start failure và Docker removal failure PASS. Chỉ xóa container ID đã tạo; lỗi daemon không bị diễn giải thành đã xóa thành công.
- **Cổng package:** 266/266 tình huống kết quả job/SHA/malformed verdict PASS. Chỉ publish khi regression, browser, demo và policy đều success, source SHA khớp checkout. Artifact vẫn ghi `deployed: false`, `release_gate: HOLD`.
- **Secrets:** kiểm lịch sử đã fetch và cây source commit bằng Gitleaks 8.30.1, 0 finding sau hai ngoại lệ hẹp đã giải thích; 3/3 control checks PASS. Chi tiết và giới hạn trong [báo cáo audit](security-audit-20261129.md).
- **Tài liệu:** [DOCX 8 trang](../10-final-report/qa-deployment-huy-2026-11-29.docx), [PPTX 10 slide](../10-final-report/slides/qa-deployment-huy-2026-11-29.pptx), [manifest SHA-256/visual QA](../10-final-report/qa-deliverables-2026-11-29.json). Cả hai dùng mốc post-merge `b3159dd8`, không gán kết quả cũ cho revision mới.

### 4.1 Bàn giao đã chạy CI tại PR #308, source 139b28dd

Tại source `139b28dde140bff92114b30fa78ebb8d667357cb`, **7/7 workflow SUCCESS**. Đã tải/kiểm **11 ZIP và 348 payload**, provenance và manifest; [ledger đầy đủ](test-reports/evidence/pr308-139b28dd.json) lưu run/artifact/hash và giới hạn. Không cộng lại các case chạy riêng/reusable thành số test duy nhất.

| Kết quả | Bằng chứng |
|---|---|
| **915/915 regression**, 0 FAIL/SKIP; đủ 10 biến thể NH-03 và 1 biến thể NH-02 mới | [Run 46231442100](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442100), artifact 15297933194 |
| **4/4 browser**, 0 FAIL/SKIP; 12 quan sát viewport đạt | [Run 46231442102](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442102), artifact 15297748936 |
| Demo/restore: 100 sản phẩm, 120 hóa đơn/60 ngày, 31 bảng khớp, cleanup sạch | [Run 46231442189](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442189), artifact 15297449547 |
| Candidate package được tạo sau bốn gate success; `HOLD`, `deployed:false` | Cùng run 46231442189, artifact 15297714620 |
| Gitleaks current/history 0 finding, 480 reachable commits trong CI merge checkout | [Run 46231442107](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442107), artifact 15298645103 |
| Isolation A2/2, B5/5, order/fault15/15; NFR proxy 1/1; hai baseline backup thành công | Ledger và [rolling report](test-reports/2026-11-27-qa-regression.md) |

Chrome/Edge dùng đúng channel; không dùng local Chromium override. Kết quả thuộc `139b28dd`, không gán cho commit bổ sung số đo được tạo sau đó. Phần đo mở rộng đúng báo cáo tháng, bốn danh sách phân trang, workload năm actor và thời gian checkout→receipt trên browser có evidence riêng tại c4efad30 trong chỉ mục; không được gán cho 139b hoặc HEAD remediation sau c4. Bảng final-head trong [PR #308](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308) và #264 là đầu mối bàn giao cuối. Dữ liệu ghi/restore luôn trên PG17 cô lập; không tác động shared Supabase.

## 5. Điều kiện cần người phụ trách chốt

| Điều kiện | Người/đầu mối | Tác động |
|---|---|---|
| Mật khẩu Admin thật đã đổi; giữ credential ngoài Git | Huy + người có quyền môi trường, #44 | Không tự tích bằng test giả lập |
| Đối soát dữ liệu BC-02/03/06 | Trung, #103 | Review độc lập dữ liệu demo |
| HTTPS/hosting, required checks, migration/deploy role/rollback | Trung/Yến, #242/#293/#257 | Chưa có quyền/phê duyệt để triển khai thực tế |
| Browser gate nối vào CD thực | Huy sau quyết định #242; Hoài review #244 | Gói ứng viên có gate chưa chứng minh deployment đã bị chặn |
| Loyalty Freeze, CUT/LOCKED backend, exact role/ACL | #305/#307/#306/#293/#262/#266 | Cần source và quyết định tích hợp rồi chạy lại regression |
| NFR đầy đủ và thiết bị thật | Huy cùng các owner #176/#260/#264 | Proxy/runner Linux không thay nghiệm thu mọi NFR |
| Báo cáo, slide, nhật ký AI cá nhân | Yến/Thăng/Trang; Huy tự xác nhận nhật ký | File được tạo không thay human review hoặc tự khai nhận đóng góp |
| Merge PR và release | Trung theo quy trình nhóm | Không merge/approve tự động, không đóng issue sau merge |

Nguồn triển khai: [test plan](test-plan.md), [ma trận Must](test-cases/official-must-method-evidence.json), [NFR](nfr-verification.md), [demo/gate runbook](../07-deployment/demo-data-and-candidate-gate.md), [rolling test report](test-reports/2026-11-27-qa-regression.md). Giữ một rolling report theo #264; tài liệu này chỉ đối chiếu công việc tuần.
