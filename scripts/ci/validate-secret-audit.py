#!/usr/bin/env python3
"""Fail closed unless both fresh Gitleaks 8.30.1 reports and exit codes agree."""

import datetime
import hashlib
import json
from pathlib import Path
import subprocess
import sys


def unique_object(pairs):
    value = {}
    for key, item in pairs:
        if key in value:
            raise ValueError("duplicate_json_key")
        value[key] = item
    return value


def reject_constant(_value):
    raise ValueError("non_finite_json_number")


def read_report(path, exit_code):
    result = {"valid": False, "findings": None, "sha256": None, "errors": []}
    if path.is_symlink() or not path.is_file():
        result["errors"].append("missing_or_non_regular_report")
        return result
    try:
        raw = path.read_bytes()
        result["sha256"] = hashlib.sha256(raw).hexdigest()
        report = json.loads(raw, object_pairs_hook=unique_object, parse_constant=reject_constant)
    except (OSError, ValueError, UnicodeError):
        # Never include report content or a parser excerpt in logs.
        result["errors"].append("unreadable_or_invalid_json")
        return result
    if not isinstance(report, list):
        result["errors"].append("report_must_be_array")
        return result
    for finding in report:
        if not isinstance(finding, dict):
            result["errors"].append("finding_must_be_object")
            return result
        if any(not isinstance(finding.get(key), str) or not finding[key]
               for key in ("RuleID", "File", "Fingerprint")):
            result["errors"].append("finding_identity_fields_invalid")
            return result
        if any(not isinstance(finding.get(key), str) for key in ("Description", "Match", "Secret")):
            result["errors"].append("finding_text_fields_invalid")
            return result
        if (any(type(finding.get(key)) is not int for key in ("StartLine", "EndLine"))
                or finding["StartLine"] < 0 or finding["EndLine"] < finding["StartLine"]):
            result["errors"].append("finding_line_range_invalid")
            return result
        if finding["Secret"] != "REDACTED":
            result["errors"].append("finding_secret_not_redacted")
            return result
    result["valid"] = True
    result["findings"] = len(report)
    if exit_code not in (0, 1):
        result["errors"].append("scanner_execution_failed")
    elif (exit_code == 0) != (len(report) == 0):
        result["errors"].append("exit_code_and_findings_disagree")
    if report:
        result["errors"].append("findings_detected")
    return result


def main():
    if len(sys.argv) != 5:
        raise SystemExit("Usage: validate-secret-audit.py REPOSITORY OUTPUT HISTORY_EXIT CURRENT_EXIT")
    repo, output = map(Path, sys.argv[1:3])
    history_exit, current_exit = map(int, sys.argv[3:5])

    def git(*args):
        return subprocess.check_output(["git", "-C", str(repo), *args], text=True).strip()

    reports = {
        "history": read_report(output / "history-redacted.json", history_exit),
        "current": read_report(output / "current-redacted.json", current_exit),
    }
    for kind, report in reports.items():
        # Finding objects may carry raw text in Match, commit messages, or
        # scanner extension fields even when Secret says REDACTED. Publish
        # only validated empty arrays; retain digest/count/error metadata for
        # every nonempty or invalid report without uploading its contents.
        path = output / f"{kind}-redacted.json"
        report["withheld"] = not report["valid"] or report["findings"] != 0
        report["withheld_reason"] = (
            "invalid_report" if not report["valid"] else
            "nonempty_report" if report["findings"] else None
        )
        if report["withheld"] and (path.is_file() or path.is_symlink()):
            path.unlink()
    passed = history_exit == current_exit == 0 and all(
        report["valid"] and report["findings"] == 0 and not report["errors"]
        for report in reports.values()
    )
    summary = {
        "schema_version": 2,
        "source_checkout_sha": git("rev-parse", "HEAD"),
        "checked_at_utc": datetime.datetime.now(datetime.timezone.utc).isoformat(),
        "scanner": "gitleaks", "version": "8.30.1",
        "history_scope": "All refs fetched into this checkout; unreachable/deleted remote history is not available.",
        "reachable_commits": int(git("rev-list", "--all", "--count")),
        "tracked_tree_scope": "git archive HEAD, excluding untracked local configuration and build outputs",
        "config_sha256": hashlib.sha256((repo / ".gitleaks.toml").read_bytes()).hexdigest(),
        "history_exit_code": history_exit, "current_exit_code": current_exit,
        "history_findings": reports["history"]["findings"],
        "current_findings": reports["current"]["findings"],
        "report_validation": reports,
        "result": "PASS" if passed else "FAIL",
        "limits": "Pattern scan does not prove absence of every secret, credential rotation, or live Admin password change.",
    }
    (output / "summary.json").write_text(json.dumps(summary, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps(summary, ensure_ascii=False))
    return 0 if passed else 1


if __name__ == "__main__":
    sys.exit(main())
