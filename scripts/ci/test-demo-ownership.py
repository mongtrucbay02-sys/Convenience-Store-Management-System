#!/usr/bin/env python3
"""Run seed-ownership rejection probes only inside the runner's owned tmpfs PG17.

The caller must already have created the container and its three demo databases.
The raw random token and passwords are never included in output/evidence.
"""

import argparse
import hashlib
import json
import os
from pathlib import Path, PurePosixPath
import re
import subprocess
import tempfile
import uuid


REPO = Path(__file__).resolve().parents[2]
PROTOCOL = "smartmart-demo-disposable-v1"


def require(condition, message):
    # These checks authorize fixture writes and determine PASS. Unlike assert,
    # they must remain active under python -O / PYTHONOPTIMIZE.
    if not condition:
        raise RuntimeError(message)


def run(arguments, *, input=None, env=None):
    result = subprocess.run(arguments, input=input, env=env, text=True, capture_output=True)
    if result.returncode:
        # Command arguments/output can include synthetic credentials. Keep the
        # diagnostic bounded to the operation and status, never echo the command.
        raise RuntimeError(f"Ownership fixture operation {arguments[0]} failed with status {result.returncode}")
    return result.stdout.strip()


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--container-id", required=True)
    parser.add_argument("--port", required=True)
    parser.add_argument("--tool", required=True)
    parser.add_argument("--output", required=True)
    args = parser.parse_args()
    token = os.environ.get("SMARTMART_DEMO_RUN_TOKEN", "")
    container_id = args.container_id
    if not re.fullmatch(r"[0-9a-f]{64}", container_id) or not re.fullmatch(r"[0-9a-f]{64}", token):
        raise RuntimeError("Missing runner container/token; no fixture writes permitted.")
    if os.environ.get("SMARTMART_DEMO_CONTAINER_ID") != container_id:
        raise RuntimeError("Runner container identity differs; no fixture writes permitted.")
    token_hash = hashlib.sha256(token.encode()).hexdigest()
    inspect = json.loads(run(["docker", "inspect", "--type", "container", container_id]))
    if len(inspect) != 1:
        raise RuntimeError("Expected one owned container.")
    container = inspect[0]
    labels = container["Config"]["Labels"]
    pgdata = [value[7:] for value in container["Config"]["Env"] if value.startswith("PGDATA=")]
    require(container["Id"] == container_id and container["State"]["Running"], "Owned container is not running.")
    require(labels["smartmart.demo.protocol"] == PROTOCOL and labels["smartmart.demo.token-sha256"] == token_hash,
            "Container label/token mismatch; fixture writes refused.")
    require(len(pgdata) == 1 and pgdata[0].startswith("/") and pgdata[0] != "/" and
            PurePosixPath(pgdata[0]).as_posix() == pgdata[0] and ".." not in PurePosixPath(pgdata[0]).parts and
            pgdata[0] in container["HostConfig"].get("Tmpfs", {}),
            "Owned PGDATA is not unambiguous tmpfs storage.")
    require(not container["HostConfig"].get("Binds") and not container["HostConfig"].get("VolumesFrom"),
            "Owned container reuses storage; fixture writes refused.")
    require(all((m["Destination"] != pgdata[0] and not m["Destination"].startswith(pgdata[0].rstrip("/") + "/"))
                or m["Type"] == "tmpfs" for m in container["Mounts"]),
            "PGDATA or its descendants have a persistent mount; fixture writes refused.")
    require(container["NetworkSettings"]["Ports"]["5432/tcp"] == [{"HostIp": "127.0.0.1", "HostPort": args.port}],
            "Owned published loopback port mismatch.")
    runner_connection = os.environ.get("SMARTMART_DEMO_CONNECTION", "")
    require(runner_connection.startswith(f"Host=127.0.0.1;Port={args.port};Database=smartmart_demo_source;"),
            "Runner TCP connection differs from the owned local fixture.")

    def sql(database, statement, variables=()):
        command = ["docker", "exec", "-i", container_id, "psql", "-X", "-At", "-v", "ON_ERROR_STOP=1",
                   "-U", "postgres", "-d", database]
        for variable in variables:
            command.extend(["-v", variable])
        return run(command, input=statement)

    server = json.loads(sql("postgres", """
        SELECT json_build_object('system_identifier',system_identifier::text,
          'postmaster_started_at',pg_postmaster_start_time(),
          'data_directory',current_setting('data_directory'),
          'version_num',current_setting('server_version_num')) FROM pg_control_system();
    """))
    require(170000 <= int(server["version_num"]) < 180000 and server["data_directory"] == pgdata[0],
            "Owned server version/data directory mismatch.")
    owned_databases = []
    for database in ("smartmart_demo_source", "smartmart_demo_restore", "smartmart_demo_repeat"):
        marker = json.loads(sql(database, "SELECT row_to_json(m) FROM smartmart_demo_guard.runner_ownership m;"))
        actual_oid = sql(database, "SELECT oid::text FROM pg_database WHERE datname=current_database();")
        require(marker["protocol"] == PROTOCOL and marker["container_id"] == container_id,
                "Existing runner marker protocol/container mismatch.")
        require(marker["token_sha256"] == token_hash and marker["system_identifier"] == server["system_identifier"],
                "Existing runner marker token/server mismatch.")
        require(marker["database_name"] == database and str(marker["database_oid"]) == actual_oid,
                "Existing runner marker database identity mismatch.")
        require(marker["postmaster_started_at"] == server["postmaster_started_at"] and
                marker["data_directory"] == server["data_directory"] and marker["created_by"] == "postgres",
                "Existing runner marker server start/data directory/issuer mismatch.")
        owned_databases.append(marker)

    # Only after control-plane and server checks may this test create any fixture.
    marker_sql = (REPO / "scripts/ci/create-demo-ownership.sql").read_text()
    wrong_hex = "0" * 64 if token != "0" * 64 else "1" * 64
    cases = [
        ("missing-run-token", "", {"SMARTMART_DEMO_RUN_TOKEN": None}, "missing or invalid runner-issued"),
        ("malformed-run-token", "", {"SMARTMART_DEMO_RUN_TOKEN": "invalid"}, "missing or invalid runner-issued"),
        ("wrong-run-token", "", {"SMARTMART_DEMO_RUN_TOKEN": wrong_hex}, "container ownership label"),
        ("missing-container-id", "", {"SMARTMART_DEMO_CONTAINER_ID": None}, "missing or invalid runner-issued"),
        ("wrong-container-id", "", {"SMARTMART_DEMO_CONTAINER_ID": "0" * 64}, "Docker could not verify"),
        ("missing-marker", "DROP TABLE smartmart_demo_guard.runner_ownership;", {}, "no runner-issued ownership marker"),
        ("empty-marker", "DELETE FROM smartmart_demo_guard.runner_ownership;", {}, "runner marker does not match"),
        ("wrong-protocol", "UPDATE smartmart_demo_guard.runner_ownership SET protocol='unowned';", {}, "runner marker does not match"),
        ("wrong-marker-token", "UPDATE smartmart_demo_guard.runner_ownership SET token_sha256=repeat('0',64);", {}, "runner marker does not match"),
        ("wrong-marker-container", "UPDATE smartmart_demo_guard.runner_ownership SET container_id=repeat('0',64);", {}, "runner marker does not match"),
        ("wrong-server-identity", "UPDATE smartmart_demo_guard.runner_ownership SET system_identifier='not-the-owned-server';", {}, "runner marker does not match"),
        ("wrong-database-name", "UPDATE smartmart_demo_guard.runner_ownership SET database_name='smartmart_demo_other';", {}, "runner marker does not match"),
        ("wrong-database-oid", "UPDATE smartmart_demo_guard.runner_ownership SET database_oid=(database_oid::bigint+1)::oid;", {}, "runner marker does not match"),
        ("stale-server-start", "UPDATE smartmart_demo_guard.runner_ownership SET postmaster_started_at=postmaster_started_at-interval '1 second';", {}, "runner marker does not match"),
        ("wrong-data-directory", "UPDATE smartmart_demo_guard.runner_ownership SET data_directory='/not-owned';", {}, "runner marker does not match"),
        ("wrong-marker-issuer", "UPDATE smartmart_demo_guard.runner_ownership SET created_by='not_the_runner';", {}, "runner marker does not match"),
    ]

    def snapshot(database):
        # Catalogue names/OIDs detect any schema/table/index/sequence creation;
        # marker rows and a sentinel detect data changes in the prepared fixture.
        catalogue = json.loads(sql(database, """
            SELECT json_build_object(
              'schemas',(SELECT json_agg(nspname ORDER BY nspname) FROM pg_namespace
                WHERE nspname NOT LIKE 'pg_%' AND nspname<>'information_schema'),
              'relations',(SELECT json_agg(json_build_array(n.nspname,c.relname,c.relkind,c.oid)
                ORDER BY n.nspname,c.relname) FROM pg_class c JOIN pg_namespace n ON n.oid=c.relnamespace
                WHERE n.nspname NOT LIKE 'pg_%' AND n.nspname<>'information_schema'),
              'canary',(SELECT row_to_json(t) FROM smartmart_demo_guard.no_mutation_canary t));
        """))
        exists = sql(database, "SELECT to_regclass('smartmart_demo_guard.runner_ownership') IS NOT NULL;") == "t"
        catalogue["marker"] = json.loads(sql(database,
            "SELECT COALESCE(json_agg(row_to_json(m)),'[]'::json) FROM smartmart_demo_guard.runner_ownership m;")) if exists else None
        return hashlib.sha256(json.dumps(catalogue, sort_keys=True).encode()).hexdigest()

    results = []
    with tempfile.TemporaryDirectory(prefix="smartmart-owned-seed-probes-") as temporary:
        for name, mutation, overrides, expected_reason in cases:
            database = "smartmart_demo_probe_" + uuid.uuid4().hex[:16]
            created = False
            try:
                run(["docker", "exec", container_id, "createdb", "-U", "postgres", database])
                created = True
                sql(database, marker_sql, (f"runner_token_sha256={token_hash}", f"runner_container_id={container_id}"))
                sql(database, "CREATE TABLE smartmart_demo_guard.no_mutation_canary(id int PRIMARY KEY,value text NOT NULL); INSERT INTO smartmart_demo_guard.no_mutation_canary VALUES(1,'keep-before-and-after-seed');")
                if mutation:
                    sql(database, mutation)
                before = snapshot(database)
                environment = os.environ.copy()
                # The runner supplies the sole connection; replace its known demo
                # database field, never accept an arbitrary host or replacement DSN.
                environment["SMARTMART_DEMO_CONNECTION"] = runner_connection.replace("Database=smartmart_demo_source;", f"Database={database};", 1)
                for key, value in overrides.items():
                    if value is None:
                        environment.pop(key, None)
                    else:
                        environment[key] = value
                output = Path(temporary) / (name + ".json")
                attempt = subprocess.run(["dotnet", args.tool, "seed", "2026-11-29", str(output)],
                                         cwd=REPO, env=environment, text=True, capture_output=True)
                after = snapshot(database)
                require(attempt.returncode != 0, f"Seed unexpectedly accepted {name}")
                require(expected_reason in attempt.stderr, f"Wrong rejection reason for {name}")
                require(before == after and not output.exists(), f"Rejected seed changed database/output: {name}")
                results.append({"case": name, "database": database, "exit_code": attempt.returncode,
                                "expected_reason": expected_reason, "fingerprint_before": before,
                                "fingerprint_after": after, "no_mutation": True})
            finally:
                # Do not adopt/drop a pre-existing name if createdb failed.
                if created:
                    run(["docker", "exec", container_id, "dropdb", "-U", "postgres", database])
    result = {"status": "PASS", "protocol": PROTOCOL, "container_id": container_id,
              "token_sha256": token_hash, "raw_token_in_evidence": False,
              "published_host": "127.0.0.1", "published_port": int(args.port),
              "pgdata_storage": "tmpfs", "server": server, "owned_databases": owned_databases,
              "negative_cases": results, "probe_databases_removed": True,
              "scope": "Runner-created disposable instance proof and rejected seed no-mutation probes; not shared-Supabase or production ACL acceptance."}
    output = Path(args.output)
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n")
    print(f"Seed ownership PASS: {len(results)} rejected cases; database fingerprints unchanged; all owned probe databases removed.")


if __name__ == "__main__":
    main()
