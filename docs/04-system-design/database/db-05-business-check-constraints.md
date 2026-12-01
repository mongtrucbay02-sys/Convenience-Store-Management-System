# DB-05 — Bổ sung CHECK nghiệp vụ PostgreSQL

Phạm vi môn Công nghệ phần mềm: giữ nguyên 31 bảng, chỉ thêm 6 CHECK. Nhánh `fix/293-business-constraints`, base `b3159dd817cd17b0a67c9f93a713def62429344a`; worktree riêng `artifacts/db05-business-constraints`. Không ghi đè 5 file local của worktree chính hoặc 7 Markdown WR-06 đang dở. Không merge/push/áp migration Live.

## Lý do và AS-IS / TO-BE

Sau chuyển MySQL→PostgreSQL, các cột bigint có dấu chưa có đủ CHECK để giữ miền nghiệp vụ mà backend đã kiểm. Baseline PostgreSQL có 89 CHECK; target migration có 95. Catalog Live của các bảng liên quan được đối chiếu riêng bên dưới. Không sửa baseline SQL/Designer đã phát hành, kiểu cột, PK/FK, index, sequence, ACL, RLS hoặc trigger.

| Bảng | CHECK mới | Biểu thức TO-BE | AS-IS Live / vi phạm tại preflight |
|---|---|---|---|
| ct_phieu_nhap | ck_ctpn_gia_nhap | `gia_nhap >= 0` | Chưa có /0 |
| ct_phieu_nhap | ck_ctpn_so_luong_max | `so_luong <= 2147483647` | Chưa có /0 |
| phieu_nhap | ck_pn_tong_tien | `tong_tien >= 0` | Chưa có /0 |
| ct_gio_hang | ck_ctgh_gia_hop_le | `don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0` | Chưa có /0 |
| ct_hoa_don | ck_cthd_gia_hop_le | `don_gia > 0 AND don_gia % 100 = 0 AND giam_don_vi >= 0` | Chưa có /0 |
| ct_phieu_doi_tra | ck_ctdt_don_gia_thuc_tra | `don_gia_thuc_tra >= 0` | Chưa có /0 |

Giữ nguyên CHECK hiện hữu: số lượng dương; giảm giá không vượt đơn giá, là bội 100 và phải có tham chiếu khuyến mãi khi khác 0. Giá nhập 0 và đơn giá thực trả 0 được phép ở database. Giá niêm yết bán 0 không hợp lệ; giảm 100% có thể tạo thành tiền dòng 0. CHECK scalar không thay thế tổng phiếu bằng tổng dòng, chống overflow, lifecycle hoặc transaction nghiệp vụ.

## Đối chiếu backend và nhánh liên quan

- [PurchaseReceiptService](../../../src/ConvenienceStore.Web/Modules/Purchasing/PurchaseReceiptService.cs): input quantity int dương, UnitCost không âm (L110–122); tổng checked (L138).
- [PosCartService](../../../src/ConvenienceStore.Web/Services/Pos/PosCartService.cs): giá dương/bội 100 (L90,206–210); [checkout store](../../../src/ConvenienceStore.Web/Services/Pos/PostgreSqlPosCheckoutStore.cs) kiểm giá và giảm giá (L473–482).
- [ReturnOrderService](../../../src/ConvenienceStore.Web/Modules/Returns/Services/ReturnOrderService.cs): lấy giá thực trả từ snapshot, từ chối `paid < 0` (L389–395). Không mở rộng use case bởi CHECK `>=0`.
- Đã đọc baseline, helper mapping, model snapshot, factory design-time và migration hiện hữu. Trước sửa, EF CLI báo không pending model changes. Factory cố định localhost, không đọc `.env`.
- Đã fetch/đọc nhánh remote và worktree remediation. WR-06 là 7 Markdown untracked riêng; PR305/306/307/308 chưa merge. File lists các PR này không trùng các file DB-05 sửa; vẫn cần regression lại khi tích hợp source sau này. Không lấy code PR mở làm develop.

## Kiểm tra Supabase chỉ đọc

Chạy đúng một SELECT tổng hợp lúc **2026-11-29 12:11:47.545415 UTC (19:11:47 ICT)** trên PostgreSQL 17.12; audit_user=postgres để đếm toàn bộ dữ liệu. Đây là audit dữ liệu/catalog, không là runtime-role write acceptance. [Query và kết quả gốc](evidence/db05-live-readonly-20261129.json) chỉ chứa counts/catalog, không dữ liệu cá nhân.

Cả sáu biểu thức có 0 vi phạm (`WHERE (biểu_thức) IS FALSE`, đúng ngữ nghĩa CHECK; các cột là NOT NULL). `ct_gio_hang` và `ct_hoa_don` mỗi bảng 48 dòng: giá bằng 0, giá âm, giá không chia hết 100 và giảm âm đều có 0 trường hợp. Catalog năm bảng chưa có sáu constraint mới. Không DDL/DML/negative test trên Live. Kết quả chỉ đúng thời điểm audit; cần SELECT lại trước triển khai, gặp vi phạm thì dừng constraint tương ứng, không tự sửa/xóa dữ liệu.

## Migration EF Core

EF CLI 10.0.13 sinh `20261129123820_AddBusinessCheckConstraints`; EF packages 10.0.12, Npgsql EF 10.0.3, DbContext `CuaHangDbContext`. Dùng project và startup project đều `src/ConvenienceStore.Web/ConvenienceStore.Web.csproj`:

```powershell
dotnet ef migrations add AddBusinessCheckConstraints --project src/ConvenienceStore.Web/ConvenienceStore.Web.csproj --startup-project src/ConvenienceStore.Web/ConvenienceStore.Web.csproj --context CuaHangDbContext --configuration Release --output-dir Data/Migrations
```

Up chỉ 6 AddCheckConstraint; Down chỉ 6 DropCheckConstraint. Designer và snapshot do CLI sinh; diff snapshot chỉ 6 CHECK (cộng BOM/định dạng do CLI). Tất cả 89 CHECK cũ giữ nguyên tên/biểu thức. Không sửa migration lịch sử hoặc snapshot catalog Supabase AS-IS.

## Kết quả kiểm thử

**PASS kỹ thuật DB-05:** full suite cuối đạt 939 PASS / 0 FAIL / 0 SKIP, không filter; mapping, migration và snapshot đồng bộ. Chưa áp dụng Live hoặc thay phê duyệt review.

- Build Release: 0 lỗi, 1 warning xUnit2031 có sẵn tại ObservedSecurityFixtureIsolationTests.cs:195; không sửa warning ngoài phạm vi.
- Targeted DB-05 + mapping/schema: 39 PASS / 0 FAIL / 0 SKIP. Trong đó 33 case DB-05 kiểm cả giá nhập/giá thực trả 0, INT_MAX, giá bán âm/0/không chia hết 100, giảm âm, dữ liệu hợp lệ, generated amounts, UPDATE trên bảng mutable, SQLSTATE 23514 và đúng ConstraintName.
- Up→Down→re-Up: đạt trong targeted test; target 95→baseline 89→target 95; migration history 2→1→2; catalog ngoài 6 CHECK và dữ liệu reference policy không đổi. Baseline cho phép giá nhập âm trong probe rollback, sau re-Up bị chặn đúng constraint. Không gọi baseline Down bị vô hiệu hóa.
- Lượt regression đầu (filter CI): 936 PASS / 1 FAIL / 0 SKIP; ca ActualAdminLogin_IsRejectedBeforeMappedQueries fail vì Password null khi dùng trust-auth. Giữ TRX cũ; thêm mật khẩu giả không rỗng vào connection string local, không đổi source; retest ca lỗi 1 PASS.
- Lượt full không filter đầu: 938 PASS / 1 FAIL do thiếu Chromium 1208; đã tải đúng revision vào artifacts riêng, browser retest 1 PASS. Giữ nguyên TRX lỗi môi trường.
- **Lượt cuối db05-all-verified.trx: 939 PASS / 0 FAIL / 0 SKIP**, gồm 33 case DB-05 mới, toàn bộ regression cũ, Chromium và NFR proxy hiện hữu. Không cộng các subset retests vào 939. NFR proxy PASS không đồng nghĩa nghiệm thu NFR staging.

Để tái chạy: đặt hai biến ConnectionStrings__CuaHangPostgreSqlTest/ConnectionStrings__CuaHangPostgreSqlRoleTest tới hai PG17 loopback khác port với Password giả không rỗng; PLAYWRIGHT_BROWSERS_PATH trỏ artifacts/db05-browsers chứa revision 1208. Chạy dotnet test tests/ConvenienceStore.Web.Tests/ConvenienceStore.Web.Tests.csproj --configuration Release --no-build --no-restore không filter.

Test dùng hai container PostgreSQL 17.12 riêng, bind 127.0.0.1:35405/35406, tmpfs, fixture CsdlPostgreSqlTam và exact-role hiện hữu. Image `postgres:17-alpine`, digest `sha256:f9cf3e1f0066f0eb0c48707d864f0ac5941e9ff454a072077d97a4d278d07d73`. Không connection string Live trong test. Log/TRX/scripts ở `artifacts/db05-tests/` (local, không commit); [Summary và SHA-256 của toàn bộ lượt chạy](evidence/db05-verification-20261129.json) được lưu cùng báo cáo; các TRX lỗi trước không bị ghi đè. Sau test, cả hai cluster còn 0 database test; role fixture đã dọn role của nó và hai container đã dừng.

Kiểm tra cuối: git diff --check sạch; local links hợp lệ; EF CLI báo không pending model changes trước và sau. Đối chiếu 89 CHECK cũ, baseline Git blob, snapshot và operation types không phát hiện drift ngoài 6 CHECK. Không còn blocker kỹ thuật DB-05; review/triển khai Live thuộc quy trình riêng.

## File thay đổi

- Mapping helper CuaHangDbContext.PostgreSql.Constraints.cs; migration mới + Designer; CuaHangDbContextModelSnapshot.cs.
- BusinessCheckConstraintsTests.cs mới; cập nhật assertions SupabaseModelMappingTests.cs/PostgreSqlSchemaTests.cs để tách baseline 89 và target 95, giữ kiểm tra constraint cũ.
- Báo cáo này, evidence DB-05 và hai Data Dictionary [nhập hàng](product-purchase/data-dictionary.md), [hóa đơn/đổi trả](invoice-returns/data-dictionary.md). Các phần MySQL lịch sử giữ nguyên, bổ sung mục PostgreSQL TO-BE.

## Áp dụng và rollback

1. Sau review theo CONTRIBUTING, owner đối chiếu migration history/schema và SELECT lại sáu predicate. Nếu có vi phạm: dừng, báo owner; không clamp, UPDATE/DELETE hoặc dùng NOT VALID để bỏ qua yêu cầu.
2. Sinh/review script đúng một bước baseline→DB-05 bằng `dotnet ef migrations script 20261124050401_PostgreSqlBaseline 20261129123820_AddBusinessCheckConstraints` cùng project/startup/context ở trên. Script có 6 ALTER ADD CHECK trong transaction và ghi EF history; đã xuất local `up.sql`, chưa áp Live.
3. Áp dụng bởi owner theo quy trình hiện hữu; CHECK mới validate dữ liệu hiện có. Task không thêm migrate khi backend khởi động. Xác minh target 31 bảng/95 CHECK và đúng sáu tên/biểu thức.
4. Rollback dùng script chiều DB-05→baseline hoặc IMigrator tới `20261124050401_PostgreSqlBaseline` trong môi trường test. Down chỉ gỡ 6 CHECK mới và EF history tương ứng; không xóa dữ liệu, không DROP schema/31 bảng hoặc chạy baseline Down. Đã xuất local `down.sql`; không áp rollback Live trong task.

**Chưa merge PR hoặc áp dụng migration lên Supabase Live.**
