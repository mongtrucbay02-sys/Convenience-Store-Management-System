# PR308 — owner, kế hoạch và tiêu chí retest sau review RV308

Nguồn yêu cầu: [Yến, review 6101995553](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#pullrequestreview-6101995553) và [Thăng, R1/R2/N1/N2](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/308#issuecomment-7251856556), review source `c4efad3047cd1a1d8d0133a6def2a3be6bc41e19`, base `b3159dd817cd17b0a67c9f93a713def62429344a`. [Chỉ mục c4efad30](test-reports/evidence/README.md) giữ evidence trước remediation. **Merge Gate: REQUEST CHANGES/HOLD; Release Gate: HOLD.** Kế hoạch này không phải owner đã xác nhận thực hiện, reviewer approval, CI cho HEAD mới hoặc chấp thuận chạy trên Live.

## 1. Phân biệt việc sửa PR và điều kiện release

RV308-01/02/03/07 cùng R1/R2/N1/N2 được xử lý trong contribution QA: ràng buộc provenance artifact từng job; secret audit fail closed; ownership proof cho demo runner; chỉ mục evidence và nguồn SRS đúng revision. Khi các thay đổi được commit phải chạy CI ở HEAD mới, đối chiếu base và cập nhật bảng bàn giao PR308/#264. Candidate mới là `workflow_dispatch` riêng; không có run tại HEAD mới thì ghi **NOT RUN**. Không lấy package c4efad30 để chứng minh policy mới.

RV308-04/05/06/08 dưới đây tiếp tục mở theo gate tương ứng. Huy chuẩn bị test/evidence và bàn giao đúng owner; không tự sửa scope hoặc tự nghiệm thu thay các thành viên. Mọi seed/DML/migration/restore trong kế hoạch chỉ dùng PostgreSQL 17 disposable đã xác minh; **không thao tác ghi, reset, seed hoặc migration trên Supabase dùng chung**.

## 2. RV308-04 — recovery bao gồm sequence, policy và quyền

**Mức: MEDIUM · Gate: RELEASE · Trạng thái: NOT VERIFIED ngoài phạm vi synthetic restore c4 đã PASS.** Theo dõi [#293](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/293), [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264), [#242](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/242).

**Owner:** Yến chủ trì contract Database/Security và quyền tối thiểu; Huy triển khai rehearsal/evidence; Trung review độc lập, điều phối SHA và chấp thuận kế hoạch triển khai. Thăng review thay đổi yêu cầu/CSDL nếu phát sinh. Đây là phân công theo phạm vi hiện hữu tại #293/#242, chưa ghi nhận các owner đã ký nhận kế hoạch này.

**Thứ tự thực hiện:** sau khi schema/TO-BE/runtime role được duyệt, dựng PG17 riêng từ baseline/fresh và live-like AS-IS; thu catalog trước dump, restore vào cluster mới, tái tạo deployment/runtime roles theo contract, chạy chứng từ bằng đúng login `smartmart_backend`. Không mở rộng quyền chỉ để test xanh. Giữ bộ dữ liệu synthetic và bộ restore `--no-owner --no-acl` hiện tại dưới nhãn giới hạn cũ.

**Retest bắt buộc:**

- So sánh sequence definition, ownership/OWNED BY, `last_value` và `is_called`; `nextval` sau restore không trùng ID đã có. Ghi rõ các sequence có dữ liệu trống và đã gọi.
- So sánh policy role, command, permissive/restrictive, `USING` và `WITH CHECK`; table/column/sequence/function owner và grants, default privileges nếu thuộc contract.
- Kiểm effective ACL bằng kết nối thật: `current_user = session_user = smartmart_backend`, `row_security=on`, không SUPERUSER/BYPASSRLS/CREATEDB/CREATEROLE. Cả allowed writes và denied writes phải có assertion, không chỉ liệt kê GRANT.
- Tạo chứng từ mới sau restore: ID/code không trùng, invoice/stock/cash/loyalty lịch sử nhất quán, rollback khi lỗi và không ghi dở; chạy WR-06–10 cùng paths đã được owner sửa.
- Lưu source/schema/role version, dump hash, catalog trước/sau, named TRX, cleanup và giới hạn RPO/RTO; Yến/Trung xác minh độc lập trước gỡ gate. Không coi fingerprint 31 bảng hiện tại đã bao phủ sequence/policy/effective ACL.

## 3. RV308-05 — NFR và tương thích theo owner module

**Mức: MEDIUM · Gate: RELEASE · Trạng thái: còn NOT VERIFIED ở metric/môi trường liệt kê.** Huy tổng hợp [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264), không tự nhận trách nhiệm hiện thực mọi module. Owner xác định từ SRS hiện hành và các issue: Yến [#260](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/260) (SP/NH/KHO), Hoài [#262](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/262) (POS/DT), Trung [#266](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/266) (BC/KH/KM), Thăng (AUTH/SRS), Trang (responsive/UI/thiết bị/in); phạm vi theo [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257).

| Phần còn mở | Owner triển khai/phối hợp | Tiêu chí retest để có evidence đúng yêu cầu |
|---|---|---|
| HN-01 typeahead | Hoài POS; Yến lookup/tối ưu; Huy đo | Source hiện dùng submit GET. Owner xử lý/chốt hành vi gõ → gợi ý; trên staging đã duyệt đo keypress→render với dữ liệu 1.000 SP/10.000 hóa đơn, ngưỡng 1 giây, không dùng GET proxy thay thế. |
| HN-02 browser/staging | Hoài POS, Huy benchmark, Trang UI | Nhiều mẫu checkout→receipt theo giao thức được duyệt trên dataset staging; ghi startup/cache/network, lỗi/max và số mẫu. Kiểm invoice/stock/cash cùng scope loyalty freeze đã tích hợp; một mẫu mỗi browser ở c4 không phải percentile. |
| HN-03 BC-01 tháng | Trung BC, Thăng SRS, Huy retest | Chốt cách hiểu ‘Dashboard/báo cáo một tháng’ đối chiếu BR-BC; nếu yêu cầu monthly Dashboard còn áp dụng thì owner cung cấp route/UI có nhận range và data assertions. Hiện `/Dashboard` hôm nay, report Dashboard 7 ngày; BC-02/03 monthly đã có proxy, chưa là browser/staging acceptance. |
| HN-04 AUTH-05/UI và các trang | Thăng AUTH, Trang UI; Yến SP/NH, Hoài POS-10 | AUTH-05 hiện có API nhưng thiếu list UI tương ứng. Đo trang đầu/kế tiếp sau render, dữ liệu đủ phân trang, role/filter/sort và đúng rows; áp ≤2 giây/trang trên staging. API response/HTML proxy đã đo vẫn giữ đúng nhãn. |
| HN-05 concurrency | Huy điều phối tải; cả ba owner module; Trung duyệt môi trường | ≥5 phiên 3 TN/1 NK/1 AD cùng workload nghiệp vụ, giữ HN-01–04 theo metric đã chốt; ghi overlap/think time, lỗi, p50/p95/max, CPU/RAM/DB role/network. Không coi 10 vòng mixed CI là sustained staging acceptance. |
| TC-01/02 responsive/browser | Trang UI, Huy chạy và lưu evidence | Ma trận viewport/màn hình/OS/phiên bản browser được duyệt; xác minh Chrome/Edge/Firefox stable tại ngày chạy. 12 viewport POS trên Linux và Playwright Firefox chưa đại diện toàn ứng dụng/máy trạm. |
| TC-03 máy trạm/in | Trang thiết bị/UI, Huy kiểm chứng; Hoài POS | Máy trạm sạch chỉ cần browser và driver; lưu OS/browser/driver/model máy in, thao tác và bản in K80 thực. Ảnh receipt/trace không thay bản in giấy. |
| BM-07 response contract | Yến SP, Trung KH, Thăng xác nhận tiêu chí | SRS yêu cầu TN/NK không có trường giá vốn; tests c4 hiện chấp nhận `giaVon: null`. Sửa hoặc chốt contract đúng quy trình, kiểm JSON field absence/AD visibility và masked phone qua phiên TN. Đây là khác biệt contract, không phải evidence lộ mật khẩu/hash. |

Huy ghi giá trị đo hoặc **NOT VERIFIED**, severity, steps, source SHA, owner và điều kiện retest tại #264, liên kết #260/#262/#266. Hoàn thành checkbox *báo cáo NFR* không tự đóng các defect hoặc đánh dấu toàn bộ NFR SRS PASS. Mọi thay đổi yêu cầu phải được chốt tại #257; không sửa SRS để hợp với lỗi runtime.

## 4. RV308-06 — SHA tích hợp cuối

**Mức: HIGH · Gate: RELEASE BLOCKER · Trạng thái: BLOCKED chờ tích hợp được duyệt.** Trung điều phối [#305](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/305), [#307](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/307) và remediation DB theo [#293](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/293); Hoài/Trung/Yến chịu trách nhiệm module; Huy chạy regression, Thăng kiểm scope/truy vết. Liên kết [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264), [#242](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/242), [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257).

Sau approval từng PR, Trung chốt một source/checkout SHA tích hợp chứa đúng scope KEEP/CUT/DISABLED/LOCKED và DB contract. Huy chạy trên chính SHA đó: full regression (ghi tổng thực tế và named results), CUT DT-03/06/KH-07, KH-08 locked ở server, KH-06 freeze cho hóa đơn mới và reversal lịch sử; WR-06–10; exact TO-BE ACL/RLS; backup/restore đầy đủ; browser/NFR cần thiết; candidate dispatch. Mọi artifacts phải khớp source/checkout/run/attempt/checksum và base được ghi riêng. Không dùng 915/915 tại c4 để nhận diện source tích hợp khác; không cộng suite chạy lặp thành coverage unique.

Điều kiện gỡ blocker: reviewer kỹ thuật và tài liệu xác nhận đúng integrated HEAD, bằng chứng đủ các gate và quyết định release rõ. Sau merge được phê duyệt chạy lại CI trên `develop`, cập nhật #264; CI PR không thay push-run sau merge. Deployment/HTTPS/migration thực tế vẫn theo approval #242/#293.

## 5. RV308-08 — review tài liệu và xác nhận cá nhân

**Mức: MEDIUM · Gate: DOCUMENT REVIEW · Trạng thái: PENDING human review.** Theo dõi [#245](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/245), [#265](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/265), [#257](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/257), [#264](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/issues/264).

| Người xác nhận | Nội dung và tiêu chí bàn giao |
|---|---|
| Thăng | Đọc DOCX 8 trang và PPTX 10 slide; đối chiếu SRS/truy vết/citation/scope với SHA tích hợp được duyệt; ghi review và quyết định ghép vào báo cáo/slide chung. Theo comment R1, cập nhật số liệu sau merge bằng đúng SHA mới. |
| Yến | Xác minh evidence QA/DB/Security và giới hạn independent review; không coi manifest do người tạo ghi là approval. |
| Trang | Xác nhận master/template đúng mẫu nhóm; kiểm native PowerPoint (font/layout/table/diagram/notes/slide show), ghi phiên bản ứng dụng và kết quả/ảnh. Native PowerPoint hiện **NOT VERIFIED**. |
| Huy | Tự xác nhận nhật ký AI và đóng góp cá nhân: công cụ, phần trực tiếp kiểm tra/chỉnh sửa, quyết định của mình. Không điền thay lời cam kết hoặc phần việc của người khác. |

Hai binary Huy giữ nguyên số liệu snapshot b315: **904/904 + Chromium 1/1**. Lượt R1 chỉ cập nhật citation/hyperlink DOCX và speaker notes slide 5/7 sang PR301 `ecc72e4` (Word 29/11), đồng nhất với Markdown/mapping; [comparison](test-cases/srs-reference-review-20261129.json) chứng minh 27 Must và BM/HN/TC không đổi tiêu chí. Hai file được render lại và manifest cập nhật hash; render/layout verification không phải human approval. Số liệu Office chỉ cập nhật sau review/integration bằng đúng SHA mới.

## 6. Quy tắc đóng và cập nhật evidence

Giữ các issue QA #44/#103/#242/#244/#245/#264/#265 OPEN theo BL-R08 đến nghiệm thu tương ứng. Nội dung owner/kế hoạch/retest ở đây cần được backlink vào issue đích; sự tồn tại của tài liệu không chứng minh đã gửi yêu cầu hay được owner chấp thuận. Không tự đóng issue vì merge hoặc CI xanh. Ledger b315/139b/c4 là các snapshot tách biệt; remediation HEAD và integrated release SHA cần evidence mới. Release Gate giữ **HOLD** đến quyết định được phê duyệt.
