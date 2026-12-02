# Snapshot CI của PR 309 tại commit dca85e7

**Phạm vi:** bổ sung truy vết F309-R07/R09/R10 theo [review 6103016719](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309#pullrequestreview-6103016719). Đây là snapshot của commit **`dca85e758cedca05aae59f55b89c6b2ea268c2c0`**, được đọc lại từ GitHub Actions ngày 29/11/2026; không phải kết quả chạy mới do việc viết tài liệu. Trạng thái review vẫn **REQUEST CHANGES**; CI thành công không thay thế nghiệm thu.

## 1. Ba mốc nguồn và phần được giữ nguyên

| Mốc | Vai trò |
| --- | --- |
| [`b3159dd817cd17b0a67c9f93a713def62429344a`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/b3159dd817cd17b0a67c9f93a713def62429344a) | Baseline tài liệu và base của PR tại lúc kiểm thử |
| [`f6fa3c524677673c6f40ab07519a7d0066032b83`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/f6fa3c524677673c6f40ab07519a7d0066032b83) | Snapshot ứng dụng và bằng chứng lịch sử đã công bố trong báo cáo #254 |
| [`dca85e758cedca05aae59f55b89c6b2ea268c2c0`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/tree/dca85e758cedca05aae59f55b89c6b2ea268c2c0) | Commit xuất bản bộ báo cáo; nguồn của các workflow và artifact được liệt kê ở đây |

Đối chiếu Git giữa f6fa3c5 và dca85e7 không có thay đổi trong `src/`, `tests/`, `scripts/` hoặc `.github/`. Dù cùng nội dung mã ứng dụng, mỗi bộ artifact vẫn giữ đúng source/checkout/run của nó. Không đổi provenance, ảnh, PDF, checksum hoặc kết quả f6fa3c5 thành dca85e7. [Bộ bằng chứng f6fa3c5](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/06-testing/evidence/2026-11-29/trang-ui/README.md) và [báo cáo §8](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/06-testing/test-reports/2026-11-22-integration-ui-e2e.md#trang-ui-20261129) vẫn là hồ sơ lịch sử riêng.

## 2. Trạng thái workflow đã xác minh trực tiếp

GitHub API truy vấn theo SHA dca85e7 trả bảy workflow dưới đây; cả bảy đã hoàn tất thành công. Đây là xác minh metadata của lần chạy, không tự suy ra nội dung từng assertion hoặc tất cả test đã thực thi.

| Workflow | Run | Trạng thái từ GitHub API |
| --- | --- | --- |
| QA Trang frontend | [46263718487](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718487) | completed / **success** |
| QA POS browser E2E | [46263718503](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718503) | completed / **success** |
| QA NFR isolated benchmark | [46263718505](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718505) | completed / **success** |
| DB schema and secret guard | [46263718518](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718518) | completed / **success** |
| QA ACL RLS fixture isolation | [46263718528](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718528) | completed / **success** |
| QA isolated backup rehearsal | [46263718552](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718552) | completed / **success** |
| SmartMart CI | [46263718578](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718578) | completed / **success** |

Nếu PR có commit mới, xem [Checks của PR](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309/checks) cho HEAD đó; bảng này luôn chỉ nói về dca85e7.

## 3. Artifact được đối chiếu với GitHub API

Đã đọc metadata artifact của ba run regression, frontend và POS. Năm artifact đều ghi `workflow_run.head_sha = dca85e758cedca05aae59f55b89c6b2ea268c2c0`, chưa hết hạn tại lúc truy vấn, và trường `digest` của GitHub API khớp SHA-256 ZIP được ghi trong RV02. Các ZIP không được tải lại hoặc giải nén trong lượt lập snapshot này; đối chiếu metadata digest không được gọi là tự tính lại hash raw bytes.

| Artifact | ID và đường tải trong run | Run | ZIP SHA-256 từ API và RV02 |
| --- | --- | --- | --- |
| Firefox | [`15310289662`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718487/artifacts/15310289662) | 46263718487 | `f9e8cb3815ffda646ec07bc5488a8b086d5c06a2bae88f54e435865637009bee` |
| Regression | [`15310589107`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718578/artifacts/15310589107) | 46263718578 | `8391afc7d945bdd6acb8b3c27a55e56c6aa97306079064ac4fdda1e5a2eac8de` |
| POS browser | [`15310818158`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718503/artifacts/15310818158) | 46263718503 | `e794736f033fa1dd1df5ddfcebf8c9527e5f08d07d24b89ecf0c3dbb419e2b8e` |
| Chrome | [`15311187896`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718487/artifacts/15311187896) | 46263718487 | `9b1c6b093b812f81dd141f5cefa4a7d70b3a15a0cadfb90b2fea976cbeb8c7cb` |
| Edge | [`15311297445`](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46263718487/artifacts/15311297445) | 46263718487 | `da760ea579da1bac03d4395e34972730a1bcc057f082f5499c8ea896c991c116` |

Metadata GitHub ghi hạn lưu regression/POS là 06/12/2026 UTC, frontend là 13/12/2026 UTC. Artifact có thể hết hạn hoặc bị xóa; các link run vẫn giúp truy vết danh tính lần chạy. Không dùng ngày hết hạn để khẳng định artifact sẽ luôn tải được.

## 4. Kết quả nội dung được dẫn từ RV02

Các kết quả dưới đây là **ghi nhận của reviewer trong F309-RV02**, không phải kết luận do tác giả snapshot chạy lại test hoặc mở lại toàn bộ ZIP:

- Reviewer ghi nhận năm ZIP khớp digest, 532 payload khớp manifest, provenance phù hợp; regression 904/904 Passed, không failed/skipped. Ba browser và POS mỗi bộ 1/1 Passed; 908 là số lượt thực thi, không phải số phương thức khác nhau.
- Reviewer ghi 324 quan sát bố cục qua ba browser, cùng 14 kiểm tra bổ sung mỗi browser; đã xem 18 ảnh trọng yếu và 14 trang từ tám PDF Chrome/Edge. K80 mỗi mẫu một trang, phiếu nhập A4 bốn trang với 35 dòng, 70 đơn vị, 350.000 đồng. Firefox chỉ có print media.
- Reviewer không kết luận native print dialog, máy in thật, khảo sát thực địa hoặc toàn bộ trace/ảnh đã được nghiệm thu. Các giới hạn đó được giữ nguyên. Nguồn: [F309-RV02 trong review](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/309#pullrequestreview-6103016719).

Hash TRX dưới đây cũng **chép theo RV02**, chưa được tính lại trong lượt viết snapshot:

| Artifact | TRX SHA-256 do RV02 ghi nhận |
| --- | --- |
| Regression | `8b0613bc138b78c2b5cec4709d5b8165403f4d28569da5c111968b78465464a9` |
| Chrome | `fa1e425e55db3e90c3eb7962ddf1784494f40cb10c87e2b0562c5ee07713c571` |
| Edge | `851b9b486b50e82e74408ee1c3d13fd865048b3e3768f646bd8485a5e693e0cc` |
| Firefox | `6eff14c84bbb969fb8775f381667154e98d50a830b5fbf77de6c4cceb9e0832b` |
| POS browser | `9ed1c6dbc774a9f995614c184ff7b1f82f72018931f7c7d76e8ea81a6c6e874a` |

## 5. Bảng permalink cho báo cáo đã xuất bản

[Chỉ mục nguồn bất biến](../../10-final-report/trang-254-immutable-sources.json) xử lý R09 theo phương án bổ sung bảng đối chiếu được reviewer cho phép. Đã đối chiếu các relationships trong đúng DOCX đã xuất bản với manifest: **47 lần sử dụng link, 42 đích duy nhất, 42 external relationships**. Chỉ mục giữ thứ tự lần sử dụng, nhãn và link gốc để tra lại được từng mục.

- 12 đích dùng branch được chuyển thành permalink tại dca85e7, giữ đường dẫn và fragment; anchor `trang-ui-20261129` đã kiểm tra tồn tại.
- 13 đích blob và hai đích tree vốn đã gắn full SHA được giữ nguyên mốc b3159dd hoặc f6fa3c5. Từng Git object đã được xác minh loại, kích thước, SHA Git và SHA-256 payload.
- 15 đích issue/PR/comment/workflow được giữ làm nguồn ngữ cảnh. Chỉ mục ghi rõ chúng không phải nội dung file bất biến; trạng thái, bình luận, lượt rerun hoặc khả năng tải artifact có thể thay đổi.

Word, Markdown, manifest và QA của bản đã xuất bản vẫn giữ nguyên bytes. SHA-256 được tính lại từ Git object dca85e7 và đối chiếu bản đang có:

| Tài liệu | SHA-256 |
| --- | --- |
| [Word](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.docx) | `df3fe51926fbe1e5b19b101aad25c5ceffc9b3ffbe605ee53cd5753910c39150` |
| [Markdown](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.md) | `6f71090f181eb30ae324a9403da92f46ebfa34128fd034c80c3e776e3ddd8493` |
| [Manifest gốc](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.manifest.json) | `2d5fbdfcfc21dfcb49563f0573146f1ad2304b9936cfc23687abf775a81d7738` |
| [QA gốc](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/blob/dca85e758cedca05aae59f55b89c6b2ea268c2c0/docs/10-final-report/trang-khao-sat-giao-dien-254.qa.json) | `cdc337be15b7389f4f33465395a999119170dbc36e116c7f86775ac65d81ba6b` |

Chỉ mục không sửa hyperlink bên trong DOCX và không nhận là một bản render mới. Reviewer mở chỉ mục để đi từ link nhánh trong tài liệu sang phiên bản đã công bố. Hồ sơ QA 16 trang/8 hình vẫn chỉ áp dụng cho đúng hash Word ghi ở trên; việc giữ nguyên hoặc tính hash không thay review học thuật của Thăng, xác nhận bàn giao của Huy/Trang hoặc hai review theo phân công.

## 6. Điều kiện còn chờ

R07/R10 đã có snapshot nguồn mới; R09 có chỉ mục permalink để review. Việc đóng finding do reviewer quyết định trên HEAD cuối. Kế hoạch hợp nhất UI với #305/#307, kiểm thử form DT-02 sau tích hợp, quyết định expiry và thử thiết bị in vẫn theo phạm vi riêng. Không đổi review thành APPROVED, không đóng issue và không ghi nhận nghiệm thu thay thành viên chỉ từ tài liệu này.
