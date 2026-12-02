# Bổ sung xử lý review PR #309

**Ngày:** 29/11/2026. Phạm vi là các việc có thể triển khai ngay cho #114, #254 và chuẩn bị tích hợp #69/#112/#193 sau [review 6103016719](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309#pullrequestreview-6103016719). Đây là phản hồi kỹ thuật để reviewer kiểm tra lại; trạng thái **REQUEST CHANGES** chỉ thay đổi khi reviewer quyết định trên HEAD cuối.

## 1. Những thay đổi đã thực hiện

### Kiểm tra mẫu in — #114, F309-R03

[Verifier PDF](../../../scripts/ci/verify-ui-print.py) kiểm chiều rộng **và chiều cao** của từng trang: K80 80 × 200 mm, A4 210 × 297 mm, dung sai 0,8 mm. Ba mẫu POS/in lại/phiếu trả của fixture đều phải vừa đúng một trang K80. Phiếu nhập dài phải phân trang và chứa đủ 35 dòng phân biệt, mỗi dòng 2 × 5.000 = 10.000 đồng, tổng 70 đơn vị / 350.000 đồng. Header phải lặp trên trang có dòng hàng; tổng và hai ô ký tên phải đầy đủ cùng trang cuối.

[15 regression tests](../../../scripts/ci/tests/test_verify_ui_print.py) dùng dữ liệu đọc từ PDF Chrome/Edge đã lưu. Các ca âm thay đổi chiều cao, thêm trang thừa, bỏ/nhân đôi dòng, sai giá/số lượng/tổng, bỏ header/chữ ký và đưa chữ ký sang trang riêng. Một ca sửa bản sao PDF thật, gọi CLI và kiểm báo cáo PASS cũ bị thay bằng FAIL. Test không ghi lại PDF lịch sử.

[Workflow frontend](../../../.github/workflows/qa-trang-frontend.yml) chạy các ca này và verifier với PDF mới do Chrome/Edge xuất ở mỗi HEAD. Firefox vẫn kiểm print media theo phạm vi hiện tại. Các kiểm tra này không thay native print dialog hoặc thử máy in thật.

### Truy vết và kiểm chứng bàn giao — #254, F309-R07/R09/R10/R11

- [Chỉ mục bất biến](../../10-final-report/trang-254-immutable-sources.json) giữ đủ 47 lần sử dụng / 42 đích liên kết của báo cáo; đổi 12 đích theo nhánh sang commit dca85e7, giữ đúng mốc của 15 đích Git đã pin và phân loại 15 nguồn thảo luận/workflow. Đã kiểm 27 Git objects theo byte/hash/loại.
- [Snapshot CI tại dca85e7](../../06-testing/test-reports/2026-11-29-trang-pr309-ci-snapshot.md) xác minh trực tiếp bảy workflow thành công và metadata/digest của năm artifacts. Kết quả nội dung ZIP, TRX và visual trong RV02 được ghi rõ là của reviewer; không nhận là đã tải lại toàn bộ artifact trong lượt lập snapshot.
- [Helper kiểm bàn giao](../../../scripts/ci/verify-trang-handoff.py) đọc đúng Git object theo SHA, kiểm bốn file báo cáo, tám ảnh nhúng, 42 đích ngoài, 24 member của ZIP và 80 source tham chiếu. [Hướng dẫn lấy file](trang-binary-verification.md) cung cấp link tải đúng Word/ZIP và lệnh kiểm bằng Python chuẩn. CI chạy helper trên SHA checkout thực tế, lưu kết quả trong artifact Chrome.

Word, Markdown, manifest/QA, ảnh và PDF lịch sử giữ nguyên. Nguồn ứng dụng f6fa3c5, commit xuất bản dca85e7 và commit xử lý review có vai trò riêng; không đổi provenance cũ thành một lần chạy mới.

### Chuẩn bị tích hợp — F309-R01/R02/R06

[Kế hoạch tích hợp](trang-ui-integration-plan.md) đối chiếu chính xác bốn view với head #305/#307, đưa ra quyết định từng file và thứ tự đề xuất. Hai view Index/New của Returns đã giống byte; History khác wrapper/header responsive, Preview khác câu thông báo ngoại lệ. Hợp đồng #307 hiện được ghi đúng là Preview ngoại lệ 200, Create bị chặn 422; Exchange 404. Kế hoạch có chín nhóm ca tích hợp và năm nhóm ca in thủ công. Chưa có SHA tích hợp, chưa chạy các ca bàn giao và chưa xác nhận nghiệm thu thay owner.

## 2. Kết quả kiểm tra của lượt bổ sung

[Bằng chứng kiểm tra bổ sung](../../06-testing/evidence/2026-11-29/trang-review-followup/README.md) ghi rõ đầu vào lịch sử, hash script và phạm vi:

| Kiểm tra | Kết quả |
| --- | --- |
| Regression của verifier PDF | 15/15 PASS với pypdf 6.21.4 |
| Chạy verifier mới trên bản sao PDF Chrome/Edge lịch sử | 8/8 tài liệu PASS; K80 một trang, phiếu nhập bốn trang A4 đủ 35 dòng/tổng/chữ ký |
| Kiểm byte/cấu trúc bộ bàn giao tại dca85e7 | PASS_BYTES_AND_STRUCTURE; 24 member ZIP và 80 source khớp |
| Ba phép thử sửa byte Word/source/member ZIP | Cả ba bị từ chối đúng; thay hash ZIP ngoài cũng không che được member bị sửa |
| Chỉ mục permalink và link nguồn kế hoạch | Các đích Git và đường dẫn tương đối tồn tại tại mốc đã dẫn |
| Mã ứng dụng và bằng chứng cũ | Không thay đổi trong lượt xử lý review này |

Kiểm PDF lịch sử là kiểm khả năng phát hiện lỗi của verifier, không phải một lượt chạy browser mới. Sau khi đẩy commit, xem [Checks của PR](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309/checks) và artifact gắn đúng HEAD cho kết quả CI mới. Bảng snapshot dca85e7 vẫn chỉ mô tả commit đó.

## 3. Đối chiếu finding và việc còn chờ

| Finding | Phần đã làm trong lượt này | Trạng thái còn chờ |
| --- | --- | --- |
| R01 | Kế hoạch giải quyết bốn view, thứ tự và ma trận retest | Huy/Trang/owner review phương án; tích hợp và retest trên SHA cuối **NOT RUN** |
| R02 | Kế hoạch hoàn chỉnh DT-02 qua browser, assertion nghiệp vụ và snapshot | **NOT RUN**; giao Huy/Hoài xác nhận khi thực hiện tích hợp |
| R03 | Verifier hai chiều, mọi dòng/tổng/chữ ký; 15 regression tests; workflow | Reviewer đánh giá code và kết quả CI ở HEAD mới |
| R04 | Giữ [đề xuất expiry](trang-expiry-alert-dependency.md) và trạng thái chưa triển khai | Owner quyết định CUT/DEFER/KEEP và dữ liệu #193/#257; không tự sửa schema |
| R05 | Cung cấp tài liệu kỹ thuật và đường kiểm phiên bản | Trang xác nhận đóng góp/source/design — **PENDING** |
| R06 | Kế hoạch NP-01…05, người phụ trách đề xuất và evidence cần lưu | Native dialog/máy in **NOT RUN / NOT VERIFIED** |
| R07 | Giữ mốc evidence, bổ sung snapshot dca85e7 và CI cho thay đổi mới | Reviewer đọc evidence đúng HEAD; không đổi source f6 thành dca |
| R08 | Link lấy đúng Word và công cụ kiểm byte/cấu trúc | Reviewer mở độc lập Word; review nội dung vẫn **PENDING** |
| R09 | Companion index với 12 link nhánh đã pin; Word gốc giữ nguyên | Reviewer xác nhận phương án index đáp ứng finding |
| R10 | Snapshot bảy workflow, năm artifact cùng RV02 và attribution rõ | Reviewer đánh giá snapshot và kết quả HEAD mới |
| R11 | Đường tải Word/ZIP, helper, hash/member/source checks | Phần xác minh kỹ thuật đã có; không thay review trình bày hoặc xác nhận nhận file |
| R12 | Sổ bàn giao và hướng dẫn đối chiếu version/scope | Xác nhận thực tế của Huy/Trang — **PENDING** |
| R13 | Giữ đúng Word/Markdown đã xuất bản và nguồn kiểm | Thăng review học thuật theo #303/#254; cặp review phân công — **PENDING** |

**Phân biệt gate:** các điểm reviewer yêu cầu trước merge vẫn chờ reviewer/owner chấp nhận phần bổ sung hoặc ghi ngoại lệ rõ ràng. DT-02 trên bản tích hợp, expiry và thiết bị in thuộc các khoảng thiếu tích hợp/release; review không yêu cầu tự coi tất cả là blocker cho merge riêng UI. PR #305/#307, B02/D5 và #264 có đầu mối, quy trình riêng. Tài liệu này không merge PR, đóng issue, gửi xác nhận thay người hay khôi phục KH-07/DT-08 đã CUT.
