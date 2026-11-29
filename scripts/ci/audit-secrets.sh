#!/usr/bin/env bash
# Scan committed source and all fetched Git history. Reports always redact values.
set -euo pipefail

repo_root=$(git rev-parse --show-toplevel)
out_dir=${1:-"$repo_root/artifacts/secret-audit"}
mkdir -p "$out_dir"
out_dir=$(cd "$out_dir" && pwd)
scan_tmp=$(mktemp -d)
trap 'rm -rf "$scan_tmp"' EXIT

if [[ -n "${SMARTMART_GITLEAKS_BIN:-}" ]]; then
  scanner="$SMARTMART_GITLEAKS_BIN"
else
  # Pin both version and the upstream release asset digest; do not execute latest.
  version=8.30.1
  archive="$scan_tmp/gitleaks.tar.gz"
  curl --fail --show-error --silent --location \
    "https://github.com/gitleaks/gitleaks/releases/download/v${version}/gitleaks_${version}_linux_x64.tar.gz" \
    --output "$archive"
  printf '%s  %s\n' '551f6fc83ea457d62a0d98237cbad105af8d557003051f41f3e7ca7b3f2470eb' "$archive" | sha256sum --check --status
  tar -xzf "$archive" -C "$scan_tmp" gitleaks
  scanner="$scan_tmp/gitleaks"
fi

if [[ "$("$scanner" version)" != "8.30.1" ]]; then
  echo 'Expected Gitleaks 8.30.1; use the pinned scanner for reproducible evidence.' >&2
  exit 1
fi

mkdir "$scan_tmp/current"
git -C "$repo_root" archive HEAD | tar -x -C "$scan_tmp/current"
scan_status=0
"$scanner" git --no-banner --redact=100 --config "$repo_root/.gitleaks.toml" \
  --log-opts='--all' --report-format json --report-path "$out_dir/history-redacted.json" \
  "$repo_root" || scan_status=$?
current_status=0
"$scanner" dir --no-banner --redact=100 --config "$repo_root/.gitleaks.toml" \
  --report-format json --report-path "$out_dir/current-redacted.json" \
  "$scan_tmp/current" || current_status=$?

python3 - "$repo_root" "$out_dir" "$scan_status" "$current_status" <<'PY'
import datetime, hashlib, json, pathlib, subprocess, sys
repo, output = map(pathlib.Path, sys.argv[1:3])
history_exit, current_exit = map(int, sys.argv[3:5])
def git(*args):
    return subprocess.check_output(['git', '-C', str(repo), *args], text=True).strip()
def findings(name):
    p = output / name
    return len(json.loads(p.read_text())) if p.exists() else None
summary = {
    'source_checkout_sha': git('rev-parse', 'HEAD'),
    'checked_at_utc': datetime.datetime.now(datetime.timezone.utc).isoformat(),
    'scanner': 'gitleaks', 'version': '8.30.1',
    'history_scope': 'All refs fetched into this checkout; unreachable/deleted remote history is not available.',
    'reachable_commits': int(git('rev-list', '--all', '--count')),
    'tracked_tree_scope': 'git archive HEAD, excluding untracked local configuration and build outputs',
    'config_sha256': hashlib.sha256((repo / '.gitleaks.toml').read_bytes()).hexdigest(),
    'history_exit_code': history_exit, 'current_exit_code': current_exit,
    'history_findings': findings('history-redacted.json'),
    'current_findings': findings('current-redacted.json'),
    'result': 'PASS' if history_exit == current_exit == 0 else 'FAIL',
    'limits': 'Pattern scan does not prove absence of every secret, credential rotation, or live Admin password change.'
}
(output / 'summary.json').write_text(json.dumps(summary, ensure_ascii=False, indent=2) + '\n')
print(json.dumps(summary, ensure_ascii=False))
PY

if [[ "$scan_status" -ne 0 || "$current_status" -ne 0 ]]; then
  exit 1
fi
