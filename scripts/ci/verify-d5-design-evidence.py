#!/usr/bin/env python3
"""Read-only D5 V2 baseline/ACL evidence gate (PR #306).

Validates committed evidence, not live effective privileges, RLS or migration.
Use from repository root: python3 scripts/ci/verify-d5-design-evidence.py
"""
from __future__ import annotations

import argparse
import csv
import hashlib
import json
from collections import Counter
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
BASE = ROOT / "docs/06-testing/evidence/d5-loyalty-freeze/baseline"
MATRIX = ROOT / "docs/04-system-design/database/security-contract/d5-loyalty-freeze/D5-03-acl-matrix.csv"
KINDS = {"S": "sequence", "r": "table", "v": "view"}
EXPECTED = {"sequence": 20, "table": 31, "view": 3, "function": 3, "schema": 1}
FIELDS = (
    "object_type", "object_name", "as_is_direct_acl",
    "as_is_effective_acl", "target_effective_acl_A_B2",
    "decision", "verification_status",
)


def check(baseline: Path = BASE / "baseline.json", sums: Path = BASE / "SHA256SUMS",
          matrix: Path = MATRIX) -> dict:
    failures: list[str] = []
    raw = baseline.read_bytes()
    digest = hashlib.sha256(raw).hexdigest()
    entries = {}
    for line in sums.read_text(encoding="utf-8").splitlines():
        if not line.strip():
            continue
        parts = line.split(maxsplit=1)
        if len(parts) != 2 or parts[1].lstrip("*") != "baseline.json":
            failures.append("Unexpected checksum manifest entry")
            continue
        if "baseline.json" in entries:
            failures.append("Duplicate baseline checksum entry")
        entries["baseline.json"] = parts[0].lower()
    if entries.get("baseline.json") != digest:
        failures.append("baseline.json SHA256 does not match SHA256SUMS")

    data = json.loads(raw)
    if data.get("writes") != 0:
        failures.append("Baseline must be read-only (writes=0)")
    if data.get("status") != "OBSERVED_AS_IS_NOT_DEPLOYMENT_APPROVAL":
        failures.append("Baseline must not be represented as deployment approval")
    counts = data.get("counts", {})
    for key, want in {
        "tables": 31, "views": 3, "sequences": 20,
        "functions": 3, "policies": 31, "triggers": 17, "rls_tables": 31
    }.items():
        if counts.get(key) != want:
            failures.append(f"Baseline {key} differs from reviewed snapshot: {counts.get(key)}")

    role = data.get("snapshot", {}).get("role", {})
    if role.get("rolname") != "smartmart_backend":
        failures.append("Wrong snapshot role")
    for flag in ("rolsuper", "rolbypassrls", "rolcreatedb", "rolcreaterole"):
        if role.get(flag) is not False:
            failures.append(f"Role snapshot must have {flag}=false")

    with matrix.open(newline="", encoding="utf-8-sig") as stream:
        reader = csv.DictReader(stream)
        if tuple(reader.fieldnames or ()) != FIELDS:
            failures.append("ACL matrix header mismatch")
        rows = list(reader)
    names = [(x.get("object_type", ""), x.get("object_name", "")) for x in rows]
    if len(names) != len(set(names)):
        failures.append("Duplicate ACL matrix object")
    if any(not x.get(field) for x in rows for field in FIELDS):
        failures.append("ACL matrix has missing required cells")
    if len(rows) != 58:
        failures.append(f"Expected 58 reviewed ACL entries, got {len(rows)}")
    types = Counter(x[0] for x in names)
    if dict(types) != EXPECTED:
        failures.append(f"ACL type inventory mismatch: {dict(types)}")
    observed = {
        (KINDS.get(o.get("kind"), o.get("kind")), o.get("name"))
        for o in data.get("snapshot", {}).get("objects", [])
    }
    listed = set(names)
    if observed - listed or (listed - observed) - {
        ("schema", "smartmart"),
        *{("function", r[1]) for r in names if r[0] == "function"},
    }:
        failures.append("Catalog table/view/sequence inventory differs from ACL matrix")
    if len(observed) != 54:
        failures.append("Expected 54 table/view/sequence catalog objects")
    if len(data.get("snapshot", {}).get("policies", [])) != 31:
        failures.append("Policy inventory incomplete")
    # This flag must remain explicit: direct grants are NOT effective privileges.
    if any(row.get("as_is_effective_acl") != "NOT_VERIFIED"
           or row.get("verification_status") != "DIRECT_MATCH_EFFECTIVE_PENDING"
           for row in rows):
        failures.append("Effective ACL evidence status changed; independent proof required")

    return {"result": "PASS" if not failures else "FAIL",
            "baseline_sha256": digest, "acl_rows": len(rows),
            "catalog_objects": len(observed), "failures": failures,
            "limitations": "Static files only; no database connection or effective ACL/RLS proof"}


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--baseline", type=Path, default=BASE / "baseline.json")
    parser.add_argument("--sums", type=Path, default=BASE / "SHA256SUMS")
    parser.add_argument("--matrix", type=Path, default=MATRIX)
    args = parser.parse_args()
    try:
        report = check(args.baseline, args.sums, args.matrix)
    except (OSError, ValueError, KeyError, csv.Error) as exc:
        report = {"result": "FAIL", "failures": [str(exc)]}
    print(json.dumps(report, ensure_ascii=False, indent=2))
    return 0 if report["result"] == "PASS" else 1


if __name__ == "__main__":
    raise SystemExit(main())
