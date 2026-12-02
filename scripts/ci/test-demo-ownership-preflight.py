#!/usr/bin/env python3
"""Reject unsafe Docker metadata under python -O before any fixture operation."""

import copy
import hashlib
import json
import os
from pathlib import Path
import subprocess
import tempfile


REPO = Path(__file__).resolve().parents[2]
CONTAINER = "a" * 64
TOKEN = "b" * 64
PGDATA = "/var/lib/postgresql/data"


def main():
    baseline = {
        "Id": CONTAINER, "State": {"Running": True},
        "Config": {"Labels": {"smartmart.demo.protocol": "smartmart-demo-disposable-v1",
                              "smartmart.demo.token-sha256": hashlib.sha256(TOKEN.encode()).hexdigest()},
                   "Env": ["PGDATA=" + PGDATA]},
        "HostConfig": {"Tmpfs": {PGDATA: "rw"}, "Binds": None, "VolumesFrom": None},
        "Mounts": [],
        "NetworkSettings": {"Ports": {"5432/tcp": [{"HostIp": "127.0.0.1", "HostPort": "5432"}]}},
    }
    cases = [
        ("label-mismatch", lambda d: d["Config"]["Labels"].update({"smartmart.demo.token-sha256": "0" * 64})),
        ("stopped-container", lambda d: d["State"].update(Running=False)),
        ("wrong-container", lambda d: d.update(Id="c" * 64)),
        ("no-tmpfs", lambda d: d["HostConfig"].update(Tmpfs={})),
        ("persistent-pgdata", lambda d: d.update(Mounts=[{"Type": "volume", "Destination": PGDATA}])),
        ("persistent-descendant", lambda d: d.update(Mounts=[{"Type": "volume", "Destination": PGDATA + "/base"}])),
        ("bind-reuse", lambda d: d["HostConfig"].update(Binds=["/existing:" + PGDATA])),
        ("volume-reuse", lambda d: d["HostConfig"].update(VolumesFrom=["existing"])),
        ("wrong-port", lambda d: d["NetworkSettings"]["Ports"].update({"5432/tcp": [{"HostIp": "127.0.0.1", "HostPort": "6432"}]})),
        ("noncanonical-pgdata", lambda d: (d["Config"].update(Env=["PGDATA=" + PGDATA + "/"]),
                                          d["HostConfig"].update(Tmpfs={PGDATA + "/": "rw"}))),
    ]
    with tempfile.TemporaryDirectory(prefix="demo-ownership-preflight-") as temporary:
        root = Path(temporary)
        binary, descriptor, log = root / "docker", root / "inspect.json", root / "calls.txt"
        binary.write_text("""#!/usr/bin/env python3
import os,sys
from pathlib import Path
with Path(os.environ['MOCK_CALLS']).open('a') as log:
    log.write(sys.argv[1]+'\\n')
if sys.argv[1]!='inspect':
    sys.exit(99)
print(Path(os.environ['MOCK_INSPECT']).read_text())
""")
        binary.chmod(0o755)
        environment = os.environ | {
            "PATH": temporary + os.pathsep + os.environ["PATH"],
            "SMARTMART_DEMO_RUN_TOKEN": TOKEN, "SMARTMART_DEMO_CONTAINER_ID": CONTAINER,
            "SMARTMART_DEMO_CONNECTION": "Host=127.0.0.1;Port=5432;Database=smartmart_demo_source;Username=postgres;",
            "MOCK_CALLS": str(log), "MOCK_INSPECT": str(descriptor),
        }
        for name, mutate in cases:
            item = copy.deepcopy(baseline)
            mutate(item)
            descriptor.write_text(json.dumps([item]))
            log.write_text("")
            output = root / (name + ".json")
            result = subprocess.run([
                "python3", "-O", "scripts/ci/test-demo-ownership.py", "--container-id", CONTAINER,
                "--port", "5432", "--tool", "not-executed.dll", "--output", str(output),
            ], cwd=REPO, env=environment, text=True, capture_output=True)
            if result.returncode == 0 or log.read_text().splitlines() != ["inspect"] or output.exists():
                raise AssertionError("Optimized ownership preflight reached fixture operations: " + name)
    print(f"Seed ownership preflight PASS: {len(cases)} unsafe metadata cases rejected under python -O; no fixture operations.")


if __name__ == "__main__":
    main()
