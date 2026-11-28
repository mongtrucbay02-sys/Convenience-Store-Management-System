# D5-01 — Observed baseline

Snapshot 2026-11-28 19:04:35 UTC / 29-11-2026 02:04:35 ICT. [JSON](../../../../06-testing/evidence/d5-loyalty-freeze/baseline/baseline.json), [SHA256SUMS](../../../../06-testing/evidence/d5-loyalty-freeze/baseline/SHA256SUMS). SHA-256 2a7e33f09968281c6d0957eb3999e160e3acf1886c1fc6065ab1e281925a654c. Previously read back from GitHub and matched. Catalog session postgres/postgres, transaction read-only; not runtime login or TLS proof. No writes.
 
31 tables, 3 views, 20 sequences, 3 functions, 31 policies, 17 triggers; 31 RLS-enabled tables. Owner postgres. Role smartmart_backend LOGIN, NOINHERIT, NOSUPERUSER, NOBYPASSRLS, NOCREATEDB, NOCREATEROLE, NOREPLICATION. Membership observed: postgres is member of smartmart_backend (ADMIN true, SET/INHERIT false); no outbound membership of runtime observed. Schema USAGE only. No explicit column ACL observed. Functions invoker, owner-only EXECUTE in recorded schema. Snapshot does not establish global/default ACL, all callable objects in other schemas, or Data API exposure.
 
Rule id=1, 10000 VND/point, true, effective 2026-11-16T11:59:57.140872Z; no future rules at capture. Rule table SIU; ledger SI; customer SIU; cash SIU; role S. Rule sequence USAGE+SELECT. Existing ledger trigger rejects UPDATE/DELETE; not INSERT. Trusted-server permissive FOR ALL policies use CURRENT_USER = smartmart_backend. No direct runtime auth verification performed in this capture.
 
Re-capture catalog and effective privileges (including columns, PUBLIC, inherited roles, grant options, sequence dependencies, default ACL, function/view exposure) immediately before B04/B07. STOP on drift; do not overwrite historical evidence. Preserve old #300 artifacts.
