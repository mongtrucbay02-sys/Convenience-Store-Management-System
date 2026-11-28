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

## Slide 3 — Kết quả đã kiểm tra trước RV304

- Source `dd7d6214d66134da4712058edd806b73022cd346`; [CI 46166373892](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892): **889/889 PASS, 0 FAIL, 0 SKIP**, 2 phút 6 giây.
- [TRX artifact 15272415158](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373892/artifacts/15272415158) có NH-02/POS-02/KHO-01/NH-04 named PASS. 889 không có nghĩa 27 Must đã nghiệm thu.
- Browser [46166373916](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373916): 1/1 happy path, tồn 20 → 19, một hóa đơn, quỹ tăng 20.000; có trace/ảnh.
- Revision sửa RV304 phải chạy lại; lấy actual totals và final-head table trước khi ghi “revision cuối PASS”.

## Slide 4 — NFR và recovery đã làm được

- [NFR run 46166373917](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373917): tạo raw HTTP measurements trên 1.000 SP/10.000 HĐ/5 phiên.
- HTTP proxies chưa thay user-visible latency, BC-02/03, các list SRS hoặc acceptance HN/BM/TC đầy đủ.
- [Backup run 46166373934](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373934): baseline schema + reference restore, 31 bảng/3 view/counts.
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

- **Merge QA:** RV304-01…06 — KHO assertion, backup triggers, comment CSRF, docs, fixture order/fault cleanup evidence, develop sync + exact final-head CI/review.
- **Release HOLD:** official Must, WR/TO-BE/freeze, browser negative/đổi trả, NFR/UAT, demo recovery, schema/HTTPS, DOCX/PPTX cuối và sign-off.
- Dependency backend/security có owner riêng; merge đóng góp QA không tự release/migrate/đóng issue.

## Hỏi đáp dự kiến

- **“100% PASS nghĩa là không còn lỗi?”** Chỉ 889 ca của source/run đã nêu đạt các assertion. Review vẫn phát hiện assertion có thể false-PASS; coverage và acceptance độc lập với số test.
- **“Đã có browser thật chưa?”** Có một Chromium POS happy path với trace/ảnh/TRX. Các negative/đổi trả/freeze và deployment gate vẫn cần bổ sung/xác minh.
- **“NFR xanh nghĩa hệ thống đáp ứng mọi ngưỡng?”** Chỉ xác nhận benchmark tạo số đo HTTP đúng workflow; còn thiếu metric/phạm vi/môi trường để nghiệm thu đầy đủ.
- **“Đã backup đầy đủ chưa?”** Đã rehearsal baseline/reference; owner/ACL/runtime role, bộ demo và recovery vận hành chưa được chứng minh.
- **“CI có tự deploy không?”** Chưa có bằng chứng deploy gate/runtime URL được nghiệm thu. Cần owner cấu hình, chạy và bàn giao theo guide.

## Ghi chú lịch sử cho người thuyết trình

877 và 885 PASS là các mốc cũ; không dùng làm current count. Lượt 5325248 từng 888 PASS/1 FAIL đã được sửa và xanh ở dd7, nhưng RV304 yêu cầu negative assertion và isolation proof mới. Số đo NFR trong tài liệu nguồn gắn với run riêng; không đổi SHA của số liệu lịch sử. Không trình bày outline draft như PPTX final đã ký nhận.
