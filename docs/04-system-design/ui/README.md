# Thiết kế giao diện Smart Mart

Thư mục giữ bộ mockup lịch sử và tài liệu đối chiếu với MVC/Razor, phục vụ #69, #112, #114, #193 và chương khảo sát/giao diện #254. Hồ sơ được biên soạn lại ngày 29/11/2026 từ source và các issue được dẫn; đây là tài liệu để review, không phải biên bản nghiệm thu của thành viên.

| Tài liệu | Công dụng |
| --- | --- |
| [QuickMart_UI.zip](QuickMart_UI.zip) | Bản lưu SVG, hướng dẫn và bảng tính lịch sử; giữ nguyên byte, không coi là ứng dụng đã chạy hoặc thiết kế đã được phê duyệt |
| [Đối chiếu thiết kế và source](trang-ui-design-and-source-map.md) | Màu/chữ, component, luồng màn hình, bản in, responsive và giới hạn CUT |
| [Sổ bàn giao thiết kế](trang-design-handoff-ledger.md) | Nguồn #13/#55, trách nhiệm gốc, bộ tài liệu có thể review và phần còn cần xác nhận |
| [Manifest nguồn thiết kế](trang-ui-source-manifest.json) | Hash ZIP/từng thành viên; hash và permalink của những source được dùng để đối chiếu |
| [Phụ thuộc cảnh báo hết hạn](trang-expiry-alert-dependency.md) | Khoảng thiếu dữ liệu #193, quyết định cần duyệt và ca nghiệm thu đề xuất; PROPOSED / NOT IMPLEMENTED / NOT APPROVED, EXP NOT RUN |
| [Chương khảo sát và giao diện](../../10-final-report/trang-khao-sat-giao-dien-254.md) | Nội dung đóng góp #254 để ghép vào báo cáo tổng hợp #257 |
| [Bản Word](../../10-final-report/trang-khao-sat-giao-dien-254.docx) | Bản trình bày của chương đóng góp; kết quả render/QA áp dụng cho đúng hash ghi trong hồ sơ riêng |
| [Báo cáo kiểm thử](../../06-testing/test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129) | Kết quả browser/PDF và giới hạn; phần lịch sử ngày 22/11 tách khỏi đợt UI ngày 29/11 |
| [Bổ sung sau review PR #309](trang-pr309-review-followup.md) | Đối chiếu R01–R13, thay đổi đã làm, kiểm tra và điều kiện còn chờ |
| [Kế hoạch tích hợp UI với #305/#307](trang-ui-integration-plan.md) | Quyết định cho bốn view, ca DT-02 và kế hoạch thử in; NOT INTEGRATED / NOT RUN |
| [Kiểm chứng Word và ZIP](trang-binary-verification.md) | Tải đúng byte theo commit, kiểm hash/cấu trúc và giới hạn của kiểm tra tự động |
| [Chỉ mục nguồn bất biến #254](../../10-final-report/trang-254-immutable-sources.json) | Đối chiếu 47 lần dùng liên kết tới 42 đích; pin 12 link nhánh và giữ nguồn lịch sử |
| [Snapshot CI của bản báo cáo](../../06-testing/test-reports/2026-11-29-trang-pr309-ci-snapshot.md) | Bảy workflow và năm artifact tại dca85e7; tách metadata đọc trực tiếp khỏi kết quả reviewer ghi nhận |

**Hai mốc source:** baseline `b3159dd817cd17b0a67c9f93a713def62429344a`; bản triển khai được kiểm thử của [PR #309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309) là `f6fa3c524677673c6f40ab07519a7d0066032b83`. Đề xuất expiry đã được ghi thành tài liệu trong commit `c511b491b50ed7f80b4dc391aa58f7697bf94915`; commit tài liệu không biến đề xuất đó thành chức năng đã triển khai.

Khảo sát luôn giữ nhãn **SIMULATED / NOT FIELD VALIDATED**. Mockup, code, ảnh và CI là các loại bằng chứng khác nhau; không tự thay thế xác nhận bàn giao #13, hai review theo từng issue, thử máy in thật hoặc nghiệm thu bản tích hợp. Các khóa phía server/direct route qua #305/#307 còn chờ tích hợp. Không đưa slides #162/#268 hoặc màn hình KH-07/DT-08 đã CUT trở lại phạm vi phát triển.
