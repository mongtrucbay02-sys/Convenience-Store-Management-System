#!/usr/bin/env bash
# Scan committed source and all fetched Git history. Reports always redact values.
set -euo pipefail

repo_root=$(git rev-parse --show-toplevel)
script_dir=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
out_dir=${1:-"$repo_root/artifacts/secret-audit"}
mkdir -p "$out_dir"
out_dir=$(cd "$out_dir" && pwd)
# A scanner that returns zero without writing a report must not reuse a prior PASS.
rm -f "$out_dir/history-redacted.json" "$out_dir/current-redacted.json" "$out_dir/summary.json"
scan_tmp=$(mktemp -d)
trap 'rm -rf "$scan_tmp"' EXIT

if [[ -n "${SMARTMART_GITLEAKS_BIN:-}" ]]; then
  scanner="$SMARTMART_GITLEAKS_BIN"
else
  # Pin both version and the upstream release asset digest; do not execute latest.
  version=8.30.1
  archive="$scan_tmp/gitleaks.tar.gz"
  curl --fail --show-error --silent --location --retry 3 --retry-all-errors \
    --retry-delay 2 --retry-max-time 120 --connect-timeout 15 --max-time 60 \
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

python3 "$script_dir/validate-secret-audit.py" \
  "$repo_root" "$out_dir" "$scan_status" "$current_status"
