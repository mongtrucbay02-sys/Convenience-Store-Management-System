# Kiểm tra kỹ thuật bổ sung cho review PR #309

Đây là kết quả chạy các helper mới trên đầu vào đã xuất bản, **không phải một lượt browser/runtime mới** và không ghi đè evidence `trang-ui`. Source ứng dụng của PDF lịch sử là `f6fa3c524677673c6f40ab07519a7d0066032b83`; bộ Word/ZIP được kiểm từ Git object `dca85e758cedca05aae59f55b89c6b2ea268c2c0`.

| File | Phạm vi |
| --- | --- |
| [local-verification.json](local-verification.json) | Hash script/đầu vào và kết quả 15 regression tests của verifier PDF; ba phép thử sửa byte cho helper bàn giao |
| [print-chrome.json](print-chrome.json) | Kiểm lại bốn PDF Chrome lịch sử bằng verifier mới, chỉ thao tác trên bản sao |
| [print-msedge.json](print-msedge.json) | Kiểm lại bốn PDF Edge lịch sử bằng verifier mới, chỉ thao tác trên bản sao |
| [handoff-verification.json](handoff-verification.json) | Kiểm đúng byte/cấu trúc Word, ảnh, ZIP và 80 source theo manifest tại dca85e7 |

Chạy `python3 -m unittest discover -s scripts/ci/tests -p 'test_verify_ui_print.py' -v` với **pypdf 6.21.4** để lặp lại regression của verifier. Để chạy verifier trực tiếp, sao chép bốn PDF của từng browser sang thư mục tạm rồi truyền thư mục đó vào `scripts/ci/verify-ui-print.py`; script ghi `print-verification.json`, nên không truyền thư mục evidence lịch sử làm output.

[Hướng dẫn Word/ZIP](../../../../04-system-design/ui/trang-binary-verification.md) cung cấp cách fetch các commit và chạy helper bàn giao. Helper không render Word, không đánh giá học thuật/nội dung workbook và không xác nhận nhận bàn giao. Các phép thử sửa byte chỉ diễn ra trong bộ nhớ/bản sao; nguồn đã xuất bản giữ nguyên.

CI của commit xử lý review được xem riêng tại [PR #309 Checks](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309/checks). Artifact mỗi lần chạy có source/provenance của chính lần đó. Native print dialog, máy in vật lý và SHA tích hợp #305/#307 đều chưa được kiểm trong bằng chứng này.
