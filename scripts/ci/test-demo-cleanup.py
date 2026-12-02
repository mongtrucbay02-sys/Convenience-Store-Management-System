#!/usr/bin/env python3
"""Exercise owned-container cleanup without Docker or shared database access."""

import os
from pathlib import Path
import shlex
import subprocess
import tempfile


REPO = Path(__file__).resolve().parents[2]
OWNED_ID = "a" * 64
MOCK = r'''#!/usr/bin/env python3
import os, sys
from pathlib import Path
command = sys.argv[1]
# Never log create environment arguments (even synthetic passwords).
with Path(os.environ['MOCK_LOG']).open('a') as log:
    log.write(command + (' ' + sys.argv[-1] if command == 'rm' else '') + '\n')
if command == 'create':
    status = int(os.environ.get('MOCK_CREATE', '0'))
    if status == 0: print(os.environ['MOCK_ID'])
    else: print('name already in use', file=sys.stderr)
    sys.exit(status)
if command == 'start': sys.exit(int(os.environ.get('MOCK_START', '0')))
if command == 'rm': sys.exit(int(os.environ.get('MOCK_REMOVE', '0')))
print('Unexpected Docker command in cleanup test', file=sys.stderr)
sys.exit(99)
'''


def main():
    cases = 0
    with tempfile.TemporaryDirectory(prefix="smartmart-cleanup-test-") as temporary:
        base = Path(temporary)
        binary = base / "bin"
        binary.mkdir()
        docker = binary / "docker"
        docker.write_text(MOCK)
        docker.chmod(0o755)
        env = os.environ | {"PATH": str(binary) + os.pathsep + os.environ["PATH"], "MOCK_ID": OWNED_ID}
        helper = shlex.quote(str(REPO / "scripts/ci/demo-container-cleanup.sh"))

        for label, original, owned, remove, expected in (
            ("success", 0, OWNED_ID, 0, 0),
            ("daemon-unavailable", 0, OWNED_ID, 1, 1),
            ("preserve-original-error", 17, OWNED_ID, 1, 17),
            ("cleanup-after-error", 17, OWNED_ID, 0, 17),
            ("never-owned", 125, "", 0, 125),
            ("invalid-id", 0, "unrelated-container-name", 0, 1),
        ):
            output = base / label
            output.mkdir()
            log = output / "docker.log"
            current = env | {"MOCK_LOG": str(log), "MOCK_REMOVE": str(remove)}
            code = f"source {helper}; cleanup_demo_container {original} {shlex.quote(owned)} {shlex.quote(str(output))}"
            result = subprocess.run(["bash", "-c", code], env=current, capture_output=True, text=True)
            assert result.returncode == expected, (label, result.returncode)
            calls = log.read_text().splitlines() if log.exists() else []
            if owned == OWNED_ID:
                assert calls == ["rm " + OWNED_ID], (label, calls)
                assert ("container_removed=true" in (output / "cleanup.txt").read_text()) == (remove == 0)
            else:
                assert not calls, (label, calls)
            cases += 1

        # Run the real orchestration through a name collision. No rm is allowed.
        for label, create, start, remove, expected in (
            ("runner-name-collision", 125, 0, 0, 125),
            ("runner-start-failure", 0, 17, 1, 17),
        ):
            output = base / label
            log = base / (label + ".log")
            current = env | {"MOCK_LOG": str(log), "MOCK_CREATE": str(create),
                             "MOCK_START": str(start), "MOCK_REMOVE": str(remove)}
            result = subprocess.run(["bash", "scripts/ci/run-demo-rehearsal.sh", "2026-11-29", str(output)],
                                    cwd=REPO, env=current, capture_output=True, text=True)
            assert result.returncode == expected, (label, result.returncode, result.stderr)
            calls = log.read_text().splitlines()
            expected_calls = ["create"] if create else ["create", "start", "rm " + OWNED_ID]
            assert calls == expected_calls, (label, calls)
            cases += 1
    print(f"Demo cleanup PASS: {cases} ownership, daemon-failure and exit-status scenarios.")


if __name__ == "__main__":
    main()
