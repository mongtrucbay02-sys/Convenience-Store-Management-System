# PostgreSQL 17 backup and restore — #101 #181 #264

## 1. Trạng thái đã thực thi

**Đã chạy rehearsal baseline schema + reference data trên PostgreSQL 17 cô lập sau sửa RV304.** Source = checkout `9460e39fc46033167e9f3d76d4da0ed0a42c3065`, base `f102268690e5ae22a571c71e9c4a887ab2258ca9`; [run 46174016753](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753), PASS. [Full baseline artifact 15274762368](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274762368) SHA256 `a2aaf2adee972fe3a81c2c88c191e6136a108ae4a10d3364e66d03a1f52a6539`; [synthetic artifact 15274509410](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46174016753/artifacts/15274509410) SHA256 `6b5a17996e5e0b7d280b7544c5ee797bfd743fdca4c12b1650c416512183ec51`. Cả hai ZIP đã được tải/đối chiếu độc lập. Bằng chứng thuộc implementation SHA này; latest PR HEAD theo [rolling QA report](../06-testing/test-reports/2026-11-27-qa-regression.md) và bảng final-head ở [PR #304](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/pull/304).

[Workflow qa-backup-rehearsal.yml](../../.github/workflows/qa-backup-rehearsal.yml) có hai phần: synthetic stock drill và Smart Mart baseline/reference drill. Phần thứ hai dùng đúng file [schema_postgresql.sql](../db/schema_postgresql.sql) và [seed_postgresql_reference.sql](../db/seed_postgresql_reference.sql) của checkout, dump schema `smartmart`, kiểm checksum, restore vào DB mới rồi so sánh counts.

| Có bằng chứng từ rehearsal | Chưa được chứng minh |
|---|---|
| pg_dump custom → checksum → pg_restore thành công trong PG17 riêng | Backup/restore dữ liệu thực hoặc shared Supabase |
| Restore baseline đã check-in; đối chiếu 31 bảng, 3 view, 3 dòng vai trò và số dòng quy tắc điểm/chính sách đổi trả/quỹ | Mọi row/value/business total, toàn bộ catalog definition, demo 10.000 hóa đơn hoặc lịch sử giao dịch đầy đủ |
| Upload log kết quả, checksum và source/restore count files; xóa dump trước upload | RPO/RTO được duyệt, retention/encryption/offsite và recovery vận hành |
| Restore dùng `--no-owner --no-acl` | Ownership, GRANT/ACL, runtime login/global roles, TO-BE restrictive policies và migration adoption |

`--no-owner --no-acl` cố ý bỏ phục hồi owner và quyền ACL. PASS ở đây **chỉ là baseline + reference rehearsal**, không phải security/production recovery hoặc migration gate. RLS có thể nằm trong DDL dump, nhưng workflow này không kiểm tra đầy đủ policy definitions/effective grants qua login runtime sau restore.

## 2. Trigger và phạm vi gate

RV304-02 đã sửa path filters ở 9460e39: workflow theo dõi chính file workflow, `docs/db/schema_postgresql.sql`, `docs/db/seed_postgresql_reference.sql`, script evidence và QA reports. Run 46174016753 đã PASS với source checkout trực tiếp và provenance/checksum. Khi input đổi phải chạy lại, không tái sử dụng artifact cũ.

Quy trình hiện tại không apply EF migration/Up/Down/re-Up và không mô phỏng Supabase schema adoption. Vì vậy không gắn nhãn “migration acceptance”. Nếu sau này dùng làm migration gate, owner phải mở rộng trigger tới migration/contract liên quan và thực thi đúng chuỗi migration, catalog/ACL/role và rollback acceptance; chỉ thêm path filter là chưa đủ.

## 3. Runbook cho backup được owner phê duyệt

Các bước này là quy trình vận hành cần thực hiện và ghi evidence cho môi trường được duyệt; rehearsal CI không chứng minh chúng đã chạy trên demo/staging/live.

1. Chốt source, window, access role, schema scope, retention, encryption, storage, RPO/RTO và release SHA. Ghi timestamp UTC và PostgreSQL version. Dùng secret manager hoặc protected pgpass; không đặt credential trong Git, command history hay artifact.
2. Dùng PostgreSQL 17 client với service nguồn đã được cấu hình riêng:

```sh
umask 077
backup_stamp=$(date -u +%Y%m%dT%H%M%SZ)
backup_file="smartmart-${backup_stamp}.dump"
pg_dump --dbname="service=smartmart_backup_source" --format=custom --file="$backup_file"
pg_restore --list "$backup_file" > "$backup_file.list"
sha256sum "$backup_file" > "$backup_file.sha256"
```

3. Mã hóa/lưu ở nơi hạn chế truy cập, ghi size/hash. Chỉ chia sẻ evidence đã redact, không đưa customer dump lên repo. Global roles/ownership/managed Supabase objects cần inventory và provider plan riêng.
4. Kiểm tra checksum, host/database identity và restore vào **database mới cô lập**. Ví dụ dưới đây chỉ tái hiện chế độ baseline/reference không owner/ACL; không dùng nó để ký nhận recovery quyền:

```sh
sha256sum -c "$backup_file.sha256"
pg_restore --exit-on-error --no-owner --no-acl --dbname="service=smartmart_restore_isolated" "$backup_file"
```

5. Với recovery đầy đủ, owner phải duyệt cách tạo/ánh xạ role, owner, ACL/RLS, managed objects và lệnh restore tương ứng. Đối chiếu bảng/constraint/index/trigger/view, row values, invoice/stock/cash/report totals, lịch sử loyalty và smoke bằng runtime login. So sánh duration với RPO/RTO được duyệt.
6. Ghi source/target đã redact, timestamp, hash, log, reconciliation, defect/retest và reviewer. Cleanup chỉ DB do rehearsal tạo. Một dump hoặc count bằng nhau chưa đủ để ký nhận recovery đầy đủ.

Không dùng `--clean` hoặc restore/DML/reset/migration lên shared Supabase cho QA. Các bước backup thật cần đúng quyền/đích đã phê duyệt.

## 4. Lịch sử evidence

- `baa30035`, [run 46160034432](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46160034432): chỉ synthetic-table rehearsal. Không gọi đây là full Smart Mart restore.
- `5325248f028af730008db64c2600cd0fd0c2cc62`, [run 46165517023](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517023), [artifact 15271711914](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46165517023/artifacts/15271711914): baseline schema/reference restore và count/checksum files đã kiểm tra. Những file đó thuộc run này, không phải revision sửa RV304.
- Source `dd7d6214`, [run 46166373934](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46166373934), từng PASS trước sửa RV304. Kết quả implementation hiện tại ở mục 1 là run riêng 46174016753 tại 9460e39; không trộn artifacts giữa hai lượt.

## 5. Acceptance

[Merge gate RV304](../06-testing/qa-acceptance-status-20261128.md) yêu cầu trigger đúng scope, CI revision cuối và reviewer; **system release HOLD** còn cần demo/full recovery, owner/ACL/runtime role, schema adoption và sign-off. Chấp thuận PR QA không cho phép tự chạy migration/recovery hoặc đóng các issue lịch sử #101/#181.
