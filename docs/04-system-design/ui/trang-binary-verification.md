# Kiểm tra đúng phiên bản Word và gói thiết kế của Trang

Hướng dẫn xử lý phần kỹ thuật của **F309-R08/R11**, trong [review PR #309](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309#pullrequestreview-6103016719). Reviewer có thể lấy nguyên byte của hai file qua Git hoặc tải trực tiếp, kiểm hash và tự mở tài liệu. Việc connector đọc file nhị phân như UTF-8 bị lỗi không chứng minh tài liệu hỏng.

## 1. Hai file đã xuất bản

Mốc bộ báo cáo được review: **`dca85e758cedca05aae59f55b89c6b2ea268c2c0`**. Các thay đổi xử lý review không ghi đè bộ Word/Markdown, manifest, QA hoặc ảnh lịch sử tại mốc này.

| File và đường tải | Byte | SHA-256 |
| --- | ---: | --- |
| [Word tại commit dca85e7](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.docx?raw=true) | 670887 | `df3fe51926fbe1e5b19b101aad25c5ceffc9b3ffbe605ee53cd5753910c39150` |
| [QuickMart_UI.zip tại cùng commit](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/04-system-design/ui/QuickMart_UI.zip?raw=true) | 49040 | `98a67635e3b0117adf4b6ceaa16694805b1362062517148e809920d0034df1f0` |

Word có Git blob `dffbc7aa5e2ce983cbf3fefb01fbfd1c16fa84a3`; ZIP có blob `467d9fe752cf0d4c91e89ccbfb35d2bf109bfadc`. Các số byte và hash trên được kiểm lại từ Git object; không suy từ tên file hoặc thông tin metadata của connector.

## 2. Kiểm tra bằng Python và Git

Chạy trong checkout chứa script bổ sung của PR #309. Script chỉ dùng thư viện chuẩn Python và Git, không cần cấu hình database, tài khoản ứng dụng hoặc thông tin kết nối. Fetch chỉ lấy bốn commit công khai đã được dẫn trong hồ sơ:

```bash
git fetch --no-tags --depth=1 origin \
  dca85e758cedca05aae59f55b89c6b2ea268c2c0 \
  b3159dd817cd17b0a67c9f93a713def62429344a \
  f6fa3c524677673c6f40ab07519a7d0066032b83 \
  c511b491b50ed7f80b4dc391aa58f7697bf94915

python3 scripts/ci/verify-trang-handoff.py \
  --repository . \
  --commit dca85e758cedca05aae59f55b89c6b2ea268c2c0 \
  --output /tmp/trang-review/verification.json \
  --materialize-to /tmp/trang-review/files
```

Trên Windows có thể dùng `python` thay `python3` và chọn thư mục tạm phù hợp. Nếu chỉ muốn kiểm tra, bỏ `--materialize-to`. Tham số này sao chép nguyên byte của Word và ZIP sang thư mục đã chọn; script từ chối ghi đè một file khác nội dung. Script không tự fetch, giải nén xuống hệ thống hoặc chạy nội dung trong tài liệu.

Để kiểm phiên bản checkout hiện hành trên CI, truyền SHA đầy đủ từ `git rev-parse HEAD`; script không nhận tên nhánh có thể dịch chuyển. Nếu thiếu Git object, nó trả lỗi chỉ rõ commit/path cần fetch và kết thúc với mã khác 0.

## 3. Phạm vi đã được tự động kiểm tra

| Kiểm tra | Căn cứ và kết quả của lượt bổ sung |
| --- | --- |
| Word, Markdown, generator và chỉ mục ảnh | SHA-256 khớp manifest của bộ báo cáo dca85e7 |
| Word và QA | Hash Word/Markdown, source ứng dụng của QA khớp đúng tài liệu |
| 8 ảnh nhúng | Byte ảnh trong DOCX khớp ảnh nguồn và cả hai manifest; có mô tả ảnh |
| 42 đích liên kết ngoài duy nhất | Quan hệ hyperlink trong DOCX khớp manifest; vị trí dùng lặp được giữ trong chỉ mục nguồn |
| Gói thiết kế | ZIP CRC hợp lệ; 24 member đúng tên, byte, SHA-256; không có member trùng tên |
| 80 source | Mỗi cặp commit/path có byte count, SHA-256 và Git blob SHA khớp manifest |
| Nội dung nhị phân ngoài dự kiến | DOCX không có macro hoặc đối tượng nhúng đính kèm |

Kết quả máy đọc được nằm ở [hồ sơ kiểm byte và cấu trúc](../../06-testing/evidence/2026-11-29/trang-review-followup/handoff-verification.json). Trạng thái **PASS_BYTES_AND_STRUCTURE** chỉ áp dụng các kiểm tra trong bảng. Script hiện hành được nhận diện bằng SHA-256 trong kết quả.

## 4. Kiểm tra trình bày và xác nhận của reviewer

Mở đúng Word vừa lấy bằng Microsoft Word hoặc LibreOffice, kiểm tra bố cục, tiếng Việt, bảng, chú thích, liên kết và các giới hạn trong nội dung. [Hồ sơ QA đã xuất bản](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.qa.json) ghi lần render kỹ thuật **16 trang, 8 hình** của đúng hash trên. Lượt chạy helper không render lại tài liệu và không thay một lượt xem độc lập; số trang có thể cần đối chiếu khi đổi bộ font/phần mềm.

ZIP gồm 21 SVG, hai TXT và một XLSX. Hash từng member chứng minh tính toàn vẹn, chưa đánh giá chất lượng thiết kế hoặc nội dung từng ô của workbook. Nguồn lịch sử vẫn phân biệt mockup với giao diện đã lập trình. [Bảng nguồn bất biến](../../10-final-report/trang-254-immutable-sources.json) cung cấp đường dẫn theo commit thay cho các link theo nhánh trong Word lịch sử.

R08/R11 đã có đường lấy byte và công cụ kiểm chứng để reviewer sử dụng. **Xác nhận nhận bàn giao của Huy/Trang, review học thuật của Thăng và quyết định nghiệm thu vẫn PENDING.** Không đổi trạng thái này chỉ vì helper chạy đạt hoặc vì đã có ảnh/render từ trợ lý. Kiểm tra Word cũng không phải kiểm tra hộp thoại in chứng từ K80/A4 hay máy in vật lý của ứng dụng.
