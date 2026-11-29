#!/usr/bin/env python3
"""Exercise the actual audit shell with a mock scanner, without network access."""

import json
import os
from pathlib import Path
import subprocess
import tempfile


REPO = Path(__file__).resolve().parents[2]
FINDING = {"RuleID": "synthetic-test", "Description": "No real credential",
           "File": "fixture.txt", "Fingerprint": "fixture:synthetic-test:1",
           "StartLine": 1, "EndLine": 1, "Match": "REDACTED", "Secret": "REDACTED"}
MOCK = r'''#!/usr/bin/env python3
import json, os, sys
from pathlib import Path
if sys.argv[1] == 'version':
    print('8.30.1')
    sys.exit(0)
kind = 'history' if sys.argv[1] == 'git' else 'current'
spec = json.loads(Path(os.environ['MOCK_SCAN_SPEC']).read_text())[kind]
path = Path(sys.argv[sys.argv.index('--report-path') + 1])
mode = spec.get('mode', 'json')
if mode == 'raw': path.write_text(spec['data'])
elif mode == 'symlink':
    target = path.parent / 'mock-target.json'
    target.write_text('[]')
    path.symlink_to(target)
elif mode != 'missing': path.write_text(json.dumps(spec['data']))
sys.exit(spec['exit'])
'''


def entry(data=None, code=0, mode="json"):
    return {"data": [] if data is None else data, "exit": code, "mode": mode}


def main():
    cases = [
        ("valid-empty", entry(), entry(), True),
        ("missing-history", entry(mode="missing"), entry(), False),
        ("missing-current", entry(), entry(mode="missing"), False),
        ("malformed-json", entry("{", mode="raw"), entry(), False),
        ("null-root", entry("null", mode="raw"), entry(), False),
        ("object-root", entry({}), entry(), False),
        ("string-root", entry("not-an-array"), entry(), False),
        ("non-object-finding", entry([None]), entry(), False),
        ("missing-identity", entry([{}]), entry(), False),
        ("invalid-line-type", entry([FINDING | {"StartLine": True}]), entry(), False),
        ("invalid-line-range", entry([FINDING | {"EndLine": 0}]), entry(), False),
        ("not-redacted", entry([FINDING | {"Secret": "dummy"}]), entry(), False),
        ("raw-match-with-redacted-secret", entry([FINDING | {"Match": "dummy"}], code=1), entry(), False),
        ("raw-extension-with-redacted-secret", entry([FINDING | {"Message": "dummy", "extension": "dummy"}], code=1), entry(), False),
        ("zero-exit-with-finding", entry([FINDING]), entry(), False),
        ("finding-exit-with-empty", entry(code=1), entry(), False),
        ("execution-error-empty", entry(code=2), entry(), False),
        ("detected-findings", entry([FINDING], code=1), entry(), False),
        ("current-exit-disagrees", entry(), entry([FINDING]), False),
        ("duplicate-json-key", entry('[{"RuleID":"one","RuleID":"two"}]', mode="raw"), entry(), False),
        ("non-finite-json", entry('[NaN]', mode="raw"), entry(), False),
        ("symlink-report", entry(mode="symlink"), entry(), False),
        ("stale-empty-report", entry(mode="missing"), entry(mode="missing"), False),
    ]
    with tempfile.TemporaryDirectory(prefix="smartmart-secret-guard-") as temporary:
        root = Path(temporary)
        checkout = root / "repo"
        checkout.mkdir()
        (checkout / ".gitleaks.toml").write_text('[extend]\nuseDefault = true\n')
        subprocess.run(["git", "init", "--quiet", str(checkout)], check=True)
        subprocess.run(["git", "-C", str(checkout), "add", ".gitleaks.toml"], check=True)
        subprocess.run(["git", "-C", str(checkout), "-c", "user.name=Guard test",
                        "-c", "user.email=guard-test@example.invalid", "commit", "--quiet", "-m", "Fixture"], check=True)
        scanner = root / "mock-gitleaks"
        scanner.write_text(MOCK)
        scanner.chmod(0o755)
        results = []
        for name, history, current, expected_pass in cases:
            output = root / name
            output.mkdir()
            if name == "stale-empty-report":
                for file in ("history-redacted.json", "current-redacted.json"):
                    (output / file).write_text("[]")
                (output / "summary.json").write_text('{"result":"PASS"}')
            spec = root / (name + "-spec.json")
            spec.write_text(json.dumps({"history": history, "current": current}))
            env = os.environ | {"SMARTMART_GITLEAKS_BIN": str(scanner), "MOCK_SCAN_SPEC": str(spec)}
            run = subprocess.run(["bash", str(REPO / "scripts/ci/audit-secrets.sh"), str(output)],
                                 cwd=checkout, env=env, capture_output=True, text=True)
            summary = json.loads((output / "summary.json").read_text())
            assert (run.returncode == 0) == expected_pass, (name, run.returncode)
            assert summary["result"] == ("PASS" if expected_pass else "FAIL"), name
            assert summary["source_checkout_sha"] == subprocess.check_output(
                ["git", "-C", str(checkout), "rev-parse", "HEAD"], text=True).strip()
            assert "dummy" not in run.stdout + run.stderr
            for kind, report in summary["report_validation"].items():
                if not report["valid"] or report["findings"] != 0:
                    assert report["withheld"]
                    assert not (output / f"{kind}-redacted.json").exists()
                    assert report["withheld_reason"] in ("invalid_report", "nonempty_report")
                else:
                    assert not report["withheld"]
                    assert json.loads((output / f"{kind}-redacted.json").read_text()) == []
            assert all("dummy" not in path.read_text() for path in output.glob("*.json")), name
            if expected_pass:
                assert summary["history_findings"] == summary["current_findings"] == 0
            if name == "stale-empty-report":
                assert summary["history_findings"] is summary["current_findings"] is None
            results.append({"case": name, "expected": "PASS" if expected_pass else "FAIL",
                            "observed": summary["result"], "exit_code": run.returncode,
                            "errors": {key: value["errors"] for key, value in summary["report_validation"].items()}})
        print(json.dumps({"result": "PASS", "scenarios": len(results), "cases": results}, indent=2))


if __name__ == "__main__":
    main()
