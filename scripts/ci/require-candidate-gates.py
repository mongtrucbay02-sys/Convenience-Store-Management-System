#!/usr/bin/env python3
"""Fail closed before publishing a QA candidate; this never authorizes deployment."""

import argparse
import itertools
import json
import os
from pathlib import Path
import re
import subprocess


REQUIRED = ("regression", "browser", "demo", "policy")


def validate(needs, source_sha, checkout_sha):
    if not isinstance(needs, dict) or set(needs) != set(REQUIRED):
        raise ValueError("Missing or unexpected QA job verdicts.")
    for job in REQUIRED:
        if not isinstance(needs[job], dict) or needs[job].get("result") != "success":
            raise ValueError(f"Candidate blocked by {job}: success is required.")
    if not isinstance(source_sha, str) or not re.fullmatch(r"[0-9a-f]{40}", source_sha):
        raise ValueError("A complete source commit SHA is required.")
    if checkout_sha != source_sha:
        raise ValueError("Candidate checkout differs from the tested source SHA.")
    return {
        "qa_jobs": {job: {"result": needs[job]["result"]} for job in REQUIRED},
        "source_head_sha": source_sha,
        "checkout_sha": checkout_sha,
        "release_gate": "HOLD",
        "deployed": False,
        "scope": "Candidate packaging only; not online deployment or release approval.",
    }


def self_test():
    sha = "a" * 40
    cases = 0
    # Exercise every success/failure/cancelled/skipped combination. The only
    # allowed package is the all-success case; expected rejections keep CI green.
    for outcomes in itertools.product(("success", "failure", "cancelled", "skipped"), repeat=len(REQUIRED)):
        needs = {job: {"result": outcome} for job, outcome in zip(REQUIRED, outcomes)}
        should_allow = all(outcome == "success" for outcome in outcomes)
        try:
            result = validate(needs, sha, sha)
        except ValueError:
            if should_allow:
                raise AssertionError("A valid all-success candidate was blocked.")
        else:
            if not should_allow or result["release_gate"] != "HOLD" or result["deployed"]:
                raise AssertionError("An invalid candidate was permitted.")
        cases += 1
    good = {job: {"result": "success"} for job in REQUIRED}
    invalid = [
        (None, sha, sha),
        ({job: value for job, value in good.items() if job != "browser"}, sha, sha),
        (good | {"unexpected": {"result": "success"}}, sha, sha),
        (good | {"browser": "success"}, sha, sha),
        (good | {"browser": {}}, sha, sha),
        (good | {"browser": {"result": "neutral"}}, sha, sha),
        (good | {"browser": {"result": "timed_out"}}, sha, sha),
        (good, "", sha),
        (good, "a" * 7, sha),
        (good, sha, "b" * 40),
    ]
    for needs, source, checkout in invalid:
        try:
            validate(needs, source, checkout)
        except ValueError:
            pass
        else:
            raise AssertionError("Malformed verdict or SHA mismatch was permitted.")
        cases += 1
    print(f"Candidate gate policy PASS: {cases} scenarios; failure/cancelled/skipped/missing/unknown/SHA mismatch are blocked.")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--self-test", action="store_true")
    parser.add_argument("--output", default="artifacts/candidate/gates.json")
    args = parser.parse_args()
    if args.self_test:
        self_test()
        return
    needs = json.loads(os.environ.get("QA_NEEDS", "null"))
    source = os.environ.get("QA_SOURCE_SHA", "")
    checkout = subprocess.check_output(["git", "rev-parse", "HEAD"], text=True).strip()
    result = validate(needs, source, checkout)
    output = Path(args.output)
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print("All current-source QA gates passed. Candidate packaging allowed; release remains HOLD.")


if __name__ == "__main__":
    main()
