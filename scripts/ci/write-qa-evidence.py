#!/usr/bin/env python3
"""Record the tested PR source, checkout and checksums beside QA artifacts."""

import hashlib
import json
import os
from pathlib import Path
import subprocess
import sys


def main() -> None:
    if len(sys.argv) != 2:
        raise SystemExit("Usage: write-qa-evidence.py ARTIFACT_DIRECTORY")
    directory = Path(sys.argv[1])
    directory.mkdir(parents=True, exist_ok=True)
    checkout = subprocess.check_output(
        ["git", "rev-parse", "HEAD"], text=True
    ).strip()
    event_path = os.environ.get("GITHUB_EVENT_PATH")
    event = json.loads(Path(event_path).read_text()) if event_path else {}
    pull_request = event.get("pull_request", {})
    source = pull_request.get("head", {}).get("sha") or os.environ.get("GITHUB_SHA") or checkout
    base = pull_request.get("base", {}).get("sha")
    run_id = os.environ.get("GITHUB_RUN_ID")
    repository = os.environ.get("GITHUB_REPOSITORY")
    server = os.environ.get("GITHUB_SERVER_URL", "https://github.com")
    provenance = {
        "source_head_sha": source,
        "checkout_sha": checkout,
        "base_sha": base,
        "pull_request": pull_request.get("number"),
        "workflow": os.environ.get("GITHUB_WORKFLOW"),
        "job": os.environ.get("GITHUB_JOB"),
        "run_id": run_id,
        "run_attempt": os.environ.get("GITHUB_RUN_ATTEMPT"),
        "run_url": f"{server}/{repository}/actions/runs/{run_id}" if repository and run_id else None,
        "scope": "Disposable CI PostgreSQL 17; evidence is limited to the recorded tests/rehearsal.",
    }
    (directory / "provenance.json").write_text(
        json.dumps(provenance, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    checksums = []
    for path in sorted(directory.rglob("*")):
        if path.is_file() and path != directory / "SHA256SUMS.txt":
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            checksums.append(f"{digest}  {path.relative_to(directory).as_posix()}")
    (directory / "SHA256SUMS.txt").write_text("\n".join(checksums) + "\n", encoding="utf-8")
    print(json.dumps(provenance, ensure_ascii=False))
    print(f"Recorded SHA-256 for {len(checksums)} evidence files in {directory}")


if __name__ == "__main__":
    main()
