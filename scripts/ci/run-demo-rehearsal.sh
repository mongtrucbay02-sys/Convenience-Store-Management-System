#!/usr/bin/env bash
# #103/#264: all writes are confined to a newly created local Docker PG17 cluster.
set -euo pipefail
repo_root=$(git rev-parse --show-toplevel)
cd "$repo_root"
anchor=${1:-2026-11-29}
output=${2:-artifacts/demo-rehearsal}
mkdir -p "$output"
output=$(realpath "$output")
if find "$output" -mindepth 1 -print -quit | read -r _; then
  echo 'Refusing to mix a new rehearsal with an existing evidence directory.' >&2
  exit 1
fi
source_sha=$(git rev-parse HEAD)
container="smartmart-demo-${GITHUB_RUN_ID:-local}-${GITHUB_RUN_ATTEMPT:-1}-$$"
container_id=''
source scripts/ci/demo-container-cleanup.sh
database_password=$(python3 -c 'import secrets; print(secrets.token_hex(24))')
export SMARTMART_DEMO_PASSWORD
SMARTMART_DEMO_PASSWORD=$(python3 -c 'import secrets; print(secrets.token_hex(24))')
export SMARTMART_DEMO_ISOLATED=1
cleanup() {
  original_status=$?
  trap - EXIT
  set +e
  cleanup_demo_container "$original_status" "$container_id" "$output"
  cleanup_status=$?
  exit "$cleanup_status"
}
trap cleanup EXIT
created_id=$(docker create --name "$container" -e POSTGRES_PASSWORD="$database_password" \
  -p 127.0.0.1::5432 postgres:17-alpine)
# Do not acquire ownership by name: a failed create (including a collision)
# must never remove an unrelated existing container during EXIT cleanup.
if [[ ! "$created_id" =~ ^[0-9a-f]{64}$ ]]; then
  echo 'Docker did not return a valid owned container ID.' >&2; exit 1
fi
container_id=$created_id
docker start "$container_id" >/dev/null
for attempt in $(seq 1 60); do
  if docker exec "$container_id" pg_isready -h 127.0.0.1 -U postgres >/dev/null 2>&1; then break; fi
  sleep 1
done
docker exec "$container_id" pg_isready -h 127.0.0.1 -U postgres
port=$(docker port "$container_id" 5432/tcp | head -1 | awk -F: '{print $NF}')
for database in smartmart_demo_source smartmart_demo_restore smartmart_demo_repeat; do
  docker exec "$container_id" createdb -U postgres "$database"
done
dotnet build tools/DemoData/DemoData.csproj -c Release --nologo
tool=tools/DemoData/bin/Release/net10.0/DemoData.dll
connection_for() {
  printf 'Host=127.0.0.1;Port=%s;Database=%s;Username=postgres;Password=%s;Pooling=false;' "$port" "$1" "$database_password"
}
export SMARTMART_DEMO_CONNECTION
SMARTMART_DEMO_CONNECTION=$(connection_for smartmart_demo_source)
dotnet "$tool" seed "$anchor" "$output/source.json" | tee "$output/seed.log"

# Re-running against a populated database must fail without changing its data.
if dotnet "$tool" seed "$anchor" "$output/should-not-exist.json" > "$output/refuse-existing.log" 2>&1; then
  echo 'ERROR: seed accepted an existing database.' >&2; exit 1
fi
dotnet "$tool" verify "$anchor" "$output/source-after-refusal.json"
cmp "$output/source.json" "$output/source-after-refusal.json"
rm "$output/source-after-refusal.json"

# Guard failures occur before any connection attempt. No shared host is contacted.
if SMARTMART_DEMO_CONNECTION='Host=shared.example.invalid;Database=smartmart_demo_guard;Username=postgres' \
  dotnet "$tool" verify "$anchor" "$output/should-not-exist.json" > "$output/refuse-remote.log" 2>&1; then
  echo 'ERROR: remote-host guard did not reject.' >&2; exit 1
fi
if SMARTMART_DEMO_CONNECTION='Host=127.0.0.1;Database=postgres;Username=postgres' \
  dotnet "$tool" verify "$anchor" "$output/should-not-exist.json" > "$output/refuse-database.log" 2>&1; then
  echo 'ERROR: database-name guard did not reject.' >&2; exit 1
fi
if SMARTMART_DEMO_ISOLATED=0 dotnet "$tool" verify "$anchor" "$output/should-not-exist.json" > "$output/refuse-acknowledgement.log" 2>&1; then
  echo 'ERROR: acknowledgement guard did not reject.' >&2; exit 1
fi

backup_name="smartmart-demo-${anchor}-${source_sha:0:12}.dump"
docker exec "$container_id" pg_dump -U postgres -Fc --schema=smartmart smartmart_demo_source > "$output/$backup_name"
(cd "$output" && sha256sum "$backup_name" > dump-SHA256SUMS.txt && sha256sum -c dump-SHA256SUMS.txt)
docker exec -i "$container_id" pg_restore -U postgres --exit-on-error --no-owner --no-acl \
  -d smartmart_demo_restore < "$output/$backup_name"
SMARTMART_DEMO_CONNECTION=$(connection_for smartmart_demo_restore)
dotnet "$tool" verify "$anchor" "$output/restored.json" | tee "$output/restore.log"
cmp "$output/source.json" "$output/restored.json"

SMARTMART_DEMO_CONNECTION=$(connection_for smartmart_demo_repeat)
dotnet "$tool" seed "$anchor" "$output/repeat.json" | tee "$output/repeat.log"
python3 - "$output" "$anchor" "$source_sha" <<'PY'
import json
from pathlib import Path
import subprocess
import sys
out, anchor, source = Path(sys.argv[1]), sys.argv[2], sys.argv[3]
a = json.loads((out / 'source.json').read_text())
b = json.loads((out / 'repeat.json').read_text())
# Password salts and setup timestamps vary on a new database; business records,
# all report values and inventory/cash reconciliation must be reproducible.
for field in ('scope', 'period', 'counts', 'expectedRevenue', 'soldUnits', 'closingUnits',
              'cashOpening', 'cashClosing', 'reconciliation', 'reports'):
    assert a[field] == b[field], f'Non-reproducible business evidence: {field}'
result = {
    'status': 'PASS', 'source_sha': source,
    'worktree_dirty_at_verification': bool(subprocess.check_output(['git', 'status', '--porcelain', '--untracked-files=no'], text=True).strip()),
    'anchor': anchor, 'synthetic_data_only': True, 'postgres_major': 17,
    'existing_data_refused_without_mutation': True, 'remote_host_refused': True,
    'non_demo_database_refused': True, 'missing_acknowledgement_refused': True,
    'restored_all_31_table_fingerprints_match': True,
    'repeat_on_empty_database_business_evidence_matches': True,
    'triggers_enabled': 17,
    'limitations': 'Restore uses --no-owner --no-acl; does not validate production ownership/ACL, live demo data, or TO-BE deployment.'
}
(out / 'result.json').write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
print(json.dumps(result, ensure_ascii=False))
PY
for database in smartmart_demo_source smartmart_demo_restore smartmart_demo_repeat; do
  docker exec "$container_id" dropdb -U postgres "$database"
done
remaining=$(docker exec "$container_id" psql -X -At -U postgres -d postgres -c \
  "SELECT COUNT(*) FROM pg_database WHERE datname LIKE 'smartmart_demo_%'")
test "$remaining" = 0
printf 'remaining_demo_databases=%s\n' "$remaining" > "$output/cleanup.txt"
echo 'Synthetic demo data, read-back, repeatability, backup/restore and cleanup PASS.'
