# D5-04 — ACL/RLS design options

Design examples only; no executable migration. PostgreSQL 17 policy semantics: permissive OR, restrictive AND; a restrictive policy requires a matching permissive policy. Owner/superuser/BYPASSRLS exceptions remain. RLS does not grant ACL.

## A — core ACL (required; design accepted, execution pending)
```sql
REVOKE INSERT, UPDATE ON TABLE smartmart.quy_tac_tich_diem FROM smartmart_backend;
```
Assert SELECT true; INSERT/UPDATE/DELETE/TRUNCATE/REFERENCES/TRIGGER/MAINTAIN false; no column INSERT/UPDATE/REFERENCES or grant options, no indirect writer. Stop if inherited/PUBLIC/column grants or ownership drift; do not revoke unrelated grants automatically. Preserve rule SELECT and existing ledger/history access.

## B1 — HOLD (reference only; not in target rollout)
```sql
REVOKE USAGE ON SEQUENCE smartmart.quy_tac_tich_diem_id_seq FROM smartmart_backend;
```
SELECT retained; UPDATE false; nextval requires USAGE or UPDATE. Verify no application/seed dependency, no effective UPDATE or grant options. Owner remains able to append rule. Do not manipulate sequence values; sequence gaps on rollback are permitted.

## B2 — CONDITIONAL ACCEPT (recommended target)
In one transaction, verify exact old policy definition, then:
```sql
DROP POLICY smartmart_backend_trusted_server ON smartmart.quy_tac_tich_diem;
CREATE POLICY smartmart_backend_read_only ON smartmart.quy_tac_tich_diem
FOR SELECT TO smartmart_backend USING (CURRENT_USER = 'smartmart_backend');
```
No disable RLS. Retain policy on other tables. Assert policy count/definition/roles/command and actual runtime SELECT.

## B3 — HOLD (reference only; not in target rollout)
```sql
CREATE POLICY smartmart_loyalty_freeze_insert ON smartmart.lich_su_diem
AS RESTRICTIVE FOR INSERT TO smartmart_backend
WITH CHECK (loai IN ('THU_HOI_HUY_HOA_DON','THU_HOI_TRA_HANG') AND so_diem < 0);
```
Retain existing permissive trusted-server policy; historical SELECT unaffected; no UPDATE/DELETE grants. Deny positive recovery, TICH_DIEM and DIEU_CHINH; preserve valid negative recovery. Test valid FK/constraints so denials specifically demonstrate RLS, not unrelated failures. If helper updates balance first, denied ledger insert must rollback same transaction. This policy does not validate invoice ownership, eligibility, replay, or balance reconciliation; no claim of defense against privileged roles. Keep existing 17 triggers unchanged.

## Catalog/compatibility gates
Core only: 31 tables, 3 views, 20 sequences, 3 functions, 17 triggers, 31 policies. B2 net zero policies; B3 +1 (32 total). All 31 tables RLS on. Check exact names/definitions, not counts alone. Verify actual runtime login, no role escalation, no grant options, no unintended grants to anon/authenticated/PUBLIC, view and function access; no new API exposure. Do not change other module privileges. All negative writes only on disposable PG17.

## DR-03 / DR-05 guard compatibility and verification
B04 must assert effective privileges and grant options at table/column/schema/sequence levels, role escalation via transitive membership/SET ROLE and predefined roles, callable indirect write paths and PUBLIC/default ACL. No unrelated revokes. Inspect tools/SupabaseSmoke/SmokeRoleGuard.cs, SmokeRunner.cs, tests/PostgreSql contract (actual path tests/ConvenienceStore.Web.Tests/PostgreSql/supabase-schema-contract.json), and SupabaseRuntimeRoleIntegrationTests.cs. Update expected rule ACL and policy name/command/roles/predicate in a coordinated code PR; preserve 30 other policies and verify old ALL policy absent. Guard must distinguish approved pre-cutover and post-cutover profiles; do not silently weaken guard or break live pre-cutover smoke. Actual compatibility not yet verified. Test unexpected grant, wrong policy, missing policy, and correct target on clone. B1 requires nextval/currval/setval and identity/seed dependency audit; B3 requires valid negative recovery, partial returns, retry and rollback-of-balance tests, plus explicit cross-table threat model under WR-06. Positive recovery can already violate existing CHECK; do not misattribute that denial to RLS.
