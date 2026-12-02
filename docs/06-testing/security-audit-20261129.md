# Kiểm tra secrets trong Git — #44 — 29/11/2026

## Kết quả và phạm vi

Đã bổ sung `scripts/ci/audit-secrets.sh` vào workflow `DB schema and secret guard`. Script kiểm **cây source của commit đang checkout** và **toàn bộ lịch sử Git của các ref đã fetch**, ghi báo cáo JSON luôn redacted 100%, provenance và SHA-256 manifest. CI phải lỗi nếu scanner phát hiện secret hoặc scanner không hoàn tất.

Preflight trên clone đầy đủ tại source `b3159dd817cd17b0a67c9f93a713def62429344a` với cấu hình mới: **0 finding current tree, 0 finding fetched history**, 478 commit reachable (Gitleaks báo 368 commit có diff được scan). Đây là audit cấu hình trước commit; bằng chứng authoritative của revision bổ sung phải dùng artifact `secret-audit-<run_id>-<attempt>` tại CI thực. Kết quả không phải chứng minh mọi chuỗi bí mật đều có thể được pattern scanner phát hiện, không bao gồm ref đã xóa/unreachable không được máy chủ cung cấp, và không xác nhận đã đổi mật khẩu Admin thật.

## Phiên bản và ngoại lệ

### Bổ sung CI đã kiểm chứng

[Guard run 46231442107](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442107) của PR #308, source `139b28dde140bff92114b30fa78ebb8d667357cb`, checkout merge `40f61acf163f31f5edb4d94bdf03df48a7a2abb0`, base `b3159dd8`: **PASS; current/history đều 0 finding; 480 commit reachable**. [Artifact15298645103](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46231442107/artifacts/15298645103), ZIP 1.649 bytes, SHA-256 `f38e43681313f95dee85d86041d1c883cc7ca14e93bbce9d4fa51a276152c26e`. Đã kiểm 4/4 payload, cả hai JSON finding rỗng và exit code0. Đây là evidence tại source/merge checkout ghi trên; HEAD sau đó cần guard riêng. Chi tiết trong [ledger PR308](test-reports/evidence/pr308-139b28dd.json).

### Snapshot c4efad30 và remediation RV308-02/N2

[Guard run 46232366467](https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System/actions/runs/46232366467), source `c4efad3047cd1a1d8d0133a6def2a3be6bc41e19`, merge checkout `dd5b35f1448befde99ed4de53aa6c3ebad10541f`: current/history **0/0 findings**, **482 reachable commits**; artifact15297939358, ZIP1646 bytes, SHA-256 `5151a7471566797f1821cecaee0b22e3f0d4b04570fc16706009341184e74420`, 4/4 payload khớp. [Chỉ mục c4](test-reports/evidence/README.md) giữ snapshot này; report hợp lệ ở c4 chưa chứng minh nhánh report thiếu/sai bị chặn.

Remediation bổ sung `validate-secret-audit.py` và `test-secret-audit.py`: summary schema v2 chỉ PASS khi **cả hai report tồn tại, đúng list/object schema, findings hợp lệ và đều rỗng, cả hai scanner exit0**. Exit/finding không nhất quán, JSON lỗi/duplicate key/NaN, symlink, thiếu report, lỗi scanner hoặc output cũ đều fail closed. Ba file output cũ được loại trước invocation. Chỉ report rỗng đã validate mới được publish; mọi report có finding hoặc sai cấu trúc đều bị giữ lại ngoài artifact và xóa khỏi thư mục publish, chỉ lưu digest/count/error summary an toàn. Cách này còn tránh lộ giá trị qua `Match` hoặc extension fields dù trường `Secret` đã redacted. Không echo nội dung finding thô.

Bộ **23 mock-scanner end-to-end cases** gồm **1 valid-empty case được chấp nhận và 22 cases phải FAIL** (kể cả finding hợp lệ cần chặn merge): thiếu current/history; malformed/null/object/string; finding identity/line sai; không redacted; raw `Match` và raw extension field; exit0 có finding; exit1 rỗng; operational error; finding hợp lệ với exit1; duplicate JSON key; NaN; symlink và stale empty reports. Đây là test guard, không phải pentest hoặc bằng chứng live secret đã đổi. Lượt CI ở HEAD remediation **chưa được ghi nhận tại đây**; cần run/ZIP/provenance/manifest mới trước review lại.

Download Gitleaks thêm `curl --retry 3` cùng connect/max-time có giới hạn; version và archive checksum pin giữ nguyên. Retry giảm lỗi mạng tạm thời, không đổi điều kiện fail khi không lấy/kiểm được scanner.

### Cấu hình scanner

- Scanner: [Gitleaks v8.30.1](https://github.com/gitleaks/gitleaks/releases/tag/v8.30.1), dùng bộ rule mặc định mở rộng bằng `.gitleaks.toml`.
- SHA-256 upstream Linux x64 release archive được pin trong script: `551f6fc83ea457d62a0d98237cbad105af8d557003051f41f3e7ca7b3f2470eb`.
- SHA-256 cấu hình audit: `a2934b1c2bcd5d79f5c775261209d4781fa9e127ed8eec80586d33460201bd78`.
- Git tree lấy bằng `git archive HEAD`; không gom credential cục bộ, untracked files hoặc output build vào artifact.
- `.gitignore` hiện loại `.env`, `.env.*` trừ `.env.example`, `secrets.json`, `appsettings.Local.json` và `appsettings.*.local.json`. Guard có kiểm riêng file `.env` đã bị tracked.

Ở lần kiểm cấu hình ban đầu, rule mặc định báo các false positive trước khi thêm ngoại lệ hẹp. Các finding redacted của lần đó chỉ thuộc hai cấu trúc dưới đây; đây là lịch sử hiệu chỉnh rule, không phải số finding ở HEAD hiện tại:

| Loại | Ngoại lệ áp dụng | Vì sao không phải credential |
|---|---|---|
| SHA-256 trong `source-manifest.json` lịch sử | Chỉ rule `generic-api-key`, đúng đường dẫn evidence đã nêu, dòng JSON có key `src/…cs` hoặc `tests/…cs` và value đúng 64 hex | Tên file chứa Token/Key khiến rule generic match; value là digest nội dung file |
| `.NET UserSecretsId` trong hướng dẫn | Chỉ rule `generic-api-key`, đúng `docs/tests/README.md`, dòng `$secretId = "<UUID>"` | UUID định danh kho secret cục bộ, không phải giá trị lưu trong kho |

Không loại trừ toàn bộ thư mục test, không tắt rule mặc định, không bỏ qua chuỗi entropy cao nói chung. Rule hẹp dùng `condition = "AND"` giữa path và regex dòng.

## Kiểm tra ngoại lệ không che mất secret

Đã tạo các mẫu tổng hợp không phải credential thật để chạy scanner:

| Tình huống | Kỳ vọng | Kết quả |
|---|---|---|
| Token giả có hình dạng GitHub trong source | Exit 1, báo finding đã redacted | PASS |
| Cùng token giả trong đường dẫn source manifest | Exit 1, không được ngoại lệ nuốt | PASS |
| Dòng SHA-256 đúng cấu trúc manifest | Exit 0, không báo nhầm | PASS |

Kết quả **3/3 PASS**. Không đưa token mẫu hoặc credential vào báo cáo. Các kiểm tra này xác minh cấu hình ngoại lệ cụ thể; không mô tả như pentest hay phát hiện được mọi loại secret.

## Cách reviewer kiểm tra lại

```bash
git fetch --all --tags
git checkout <SHA-can-kiem-tra>
bash scripts/ci/audit-secrets.sh artifacts/secret-audit
python3 scripts/ci/write-qa-evidence.py artifacts/secret-audit
(cd artifacts/secret-audit && sha256sum -c SHA256SUMS.txt)
```

Workflow tự tạo manifest bằng `write-qa-evidence.py`; các lệnh trên làm tương tự khi chạy độc lập. Cần đối chiếu `summary.json`, cả hai báo cáo redacted, provenance và source/checkout SHA. Guard sử dụng checkout PR merge mặc định: checkout SHA có thể là merge thử, khác source HEAD; không gán chúng thành cùng SHA nếu provenance không ghi như vậy.

## Checklist #44

- Cấu hình qua biến môi trường: đã có trong source và hướng dẫn.
- Kiểm `.gitignore`/Git history: đã triển khai, preflight và kiểm artifact guard tại `139b28dd`; có thể tích phần thực hiện audit trong phạm vi đã ghi, không suy ra bảo đảm tuyệt đối không có mọi loại secret.
- **Đổi mật khẩu Admin mặc định trên môi trường thực: chưa có bằng chứng.** Test đổi mật khẩu/forced-password hiện có không thay hành động này. Không thực hiện DML hoặc thay tài khoản trên Supabase chung trong audit.

Nếu một finding thật xuất hiện ở lần sau, dừng bàn giao, báo đúng owner để thu hồi/đổi credential và xử lý lịch sử theo quy trình. Không sửa allowlist để bỏ qua credential thật.
