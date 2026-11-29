# Dàn ý slide kiểm thử và triển khai — #265

**Nội dung draft chờ chốt scope #257, mẫu #6 và review/bàn giao PPTX cuối.** Outline này không tự chứng minh deck hiện có đã nghiệm thu. Dùng [QA status](../06-testing/qa-acceptance-status-20261128.md), [report](../06-testing/test-reports/2026-11-27-qa-regression.md) và bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304) để cập nhật số liệu trước trình bày.

## Slide 1 — Mục tiêu và phạm vi

- Kiểm thử AUTH, SP, NH, KHO, POS, KH, KM, DT, BC; ưu tiên đúng dữ liệu, giao dịch và quyền.
- 27 ID Must đã có nguồn SRS v1.0.3 qua PR #301; PR nguồn/per-UC acceptance còn chờ review.
- Dữ liệu tổng hợp trên PostgreSQL 17 riêng; không ghi shared Supabase.

## Slide 2 — Các lớp kiểm thử

- Unit → PG17 integration → HTTP → Chromium; benchmark/recovery là workflow riêng.
- Service/HTTP chứng minh hành vi được assert; browser chứng minh một đường đi thực qua UI.
- App AD/TN/NK authentication khác PostgreSQL effective grants; AS-IS security suite dùng login `smartmart_backend` riêng.
- Nhãn PASS/FAIL/BLOCKED/NOT RUN gắn đúng test, actor, SHA và artifact.

## Slide 3 — Implementation đã kiểm tra sau RV304

- Source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`; [CI 46174016725](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725): **904/904 PASS, 0 FAIL/SKIP/error/timeout**, 2 phút 4 giây.
- [TRX artifact 15275295350](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016725/artifacts/15275295350) có bốn HTTP cases sau sửa và 15 isolation cases named PASS. 904 không có nghĩa 27 Must đã nghiệm thu.
- Browser [46174016717](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016717): 1/1 happy path, tồn 20 → 19, một hóa đơn, quỹ tăng 20.000; có trace/ảnh.
- [Isolation 46174016819](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016819): A2/B5/order-fault15 PASS, baseline fingerprint không đổi, không dư DB/role; không cộng reruns vào 904.
- Sáu workflow và tám artifacts đã kiểm tra cho implementation 9460e39. Latest documentation HEAD có checks riêng trong PR table; không suy đoán PASS của commit về sau.

## Slide 4 — NFR và recovery đã làm được

- [NFR run 46174016720](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016720): tạo raw HTTP measurements trên 1.000 SP/10.000 HĐ/5 phiên.
- HTTP proxies chưa thay user-visible latency, BC-02/03, các list SRS hoặc acceptance HN/BM/TC đầy đủ.
- [Backup run 46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753): baseline schema + reference restore, 31 bảng/3 view/counts.
- `--no-owner --no-acl`: chưa chứng minh demo/full recovery, ownership/ACL/runtime roles, TO-BE hoặc RPO/RTO.

## Slide 5 — Nghiệp vụ và scope còn cần nghiệm thu

- Luồng retained: POS → hóa đơn → kho/quỹ → đổi trả trong scope → báo cáo.
- KH-06 cần tắt cộng điểm mới; KH-07 CUT; KH-08 khóa server; giữ lịch sử/reversal hợp lệ, BC-10 và KM.
- KH-08 có code/CI PASS ở Draft PR #305, head `6262429`; chưa merge. PR đó không triển khai KH-06.
- LF-01…08 scope cuối, negative/role/concurrency, WR-06–10/TO-BE và per-UC reviewer còn thiếu.

## Slide 6 — Triển khai và rollback

- HTTPS reverse proxy → .NET 10 → PG17/private role/TLS; PostgreSQL-only publish guard.
- Đã có deployment/backup guides và browser workflow; chưa xác minh URL HTTPS, clean deployment hoặc gate chặn deploy.
- Adoption #283/migration và recovery theo owner approval, không auto-apply baseline trên schema hiện có.
- Rollback ứng dụng về artifact/config bất biến; dữ liệu theo kế hoạch recovery được duyệt.

## Slide 7 — Gate merge và gate release

- **Merge QA:** RV304-01…06 corrections đã có evidence ở 9460e39: KHO assertion, backup triggers, comment CSRF, docs, fixture order/fault proof và develop sync. Latest-head checks theo PR body; reviewer approval vẫn cần.
- **Release HOLD:** official Must, WR/TO-BE/freeze, browser negative/đổi trả, NFR/UAT, demo recovery, schema/HTTPS, DOCX/PPTX cuối và sign-off.
- Dependency backend/security có owner riêng; merge đóng góp QA không tự release/migrate/đóng issue.

## Hỏi đáp dự kiến

- **“100% PASS nghĩa là không còn lỗi?”** Chỉ 904 ca của source/run đã nêu đạt các assertion. Lỗi assertion được review chỉ ra đã sửa và retest; coverage và acceptance vẫn độc lập với số test.
- **“Đã có browser thật chưa?”** Có một Chromium POS happy path với trace/ảnh/TRX và README hướng dẫn chạy. Các negative/đổi trả/freeze và deployment gate vẫn cần bổ sung/xác minh.
- **“NFR xanh nghĩa hệ thống đáp ứng mọi ngưỡng?”** Chỉ xác nhận benchmark tạo số đo HTTP đúng workflow; còn thiếu metric/phạm vi/môi trường để nghiệm thu đầy đủ.
- **“Đã backup đầy đủ chưa?”** Đã rehearsal baseline/reference; owner/ACL/runtime role, bộ demo và recovery vận hành chưa được chứng minh.
- **“CI có tự deploy không?”** Chưa có bằng chứng deploy gate/runtime URL được nghiệm thu. Cần owner cấu hình, chạy và bàn giao theo guide.

## Ghi chú lịch sử cho người thuyết trình

877, 885 và dd7/889 PASS là các mốc cũ; không dùng làm current count. Lượt 5325248 từng 888 PASS/1 FAIL đã được sửa và xanh ở dd7; correction negative assertion và isolation proof của RV304 đã được xác minh tại 9460e39/904. Số đo NFR trong tài liệu nguồn gắn với run riêng; không đổi SHA của số liệu lịch sử. Không trình bày outline draft như PPTX final đã ký nhận.
