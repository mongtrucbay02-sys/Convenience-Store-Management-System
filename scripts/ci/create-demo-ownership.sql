-- Runner-only bootstrap, sent through docker exec to a freshly created container.
-- No IF NOT EXISTS/overwrite path: an existing marker must never be adopted.
CREATE SCHEMA smartmart_demo_guard;
REVOKE ALL ON SCHEMA smartmart_demo_guard FROM PUBLIC;
CREATE TABLE smartmart_demo_guard.runner_ownership (
    singleton boolean PRIMARY KEY CHECK (singleton),
    protocol text NOT NULL,
    token_sha256 text NOT NULL CHECK (token_sha256 ~ '^[0-9a-f]{64}$'),
    container_id text NOT NULL CHECK (container_id ~ '^[0-9a-f]{64}$'),
    system_identifier text NOT NULL,
    postmaster_started_at timestamp with time zone NOT NULL,
    database_name name NOT NULL,
    database_oid oid NOT NULL,
    data_directory text NOT NULL,
    created_by name NOT NULL,
    created_at timestamp with time zone NOT NULL DEFAULT clock_timestamp()
);
REVOKE ALL ON smartmart_demo_guard.runner_ownership FROM PUBLIC;
INSERT INTO smartmart_demo_guard.runner_ownership
    (singleton,protocol,token_sha256,container_id,system_identifier,postmaster_started_at,
     database_name,database_oid,data_directory,created_by)
SELECT TRUE,'smartmart-demo-disposable-v1',:'runner_token_sha256',:'runner_container_id',
       c.system_identifier::text,pg_catalog.pg_postmaster_start_time(),current_database(),
       d.oid,current_setting('data_directory'),session_user
FROM pg_catalog.pg_control_system() c
JOIN pg_catalog.pg_database d ON d.datname=current_database();
