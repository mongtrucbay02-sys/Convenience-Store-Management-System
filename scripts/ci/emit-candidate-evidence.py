#!/usr/bin/env python3
"""Export a checksum/provenance binding after a job has produced its real evidence."""

import argparse
import json
import os
from pathlib import Path

from candidate_evidence import EvidenceError, KINDS, binding_for, context_from_environment, read_directory


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("kind", choices=KINDS)
    parser.add_argument("directory")
    args = parser.parse_args()
    binding = binding_for(read_directory(args.directory), args.kind, context_from_environment())
    destination = os.environ.get("GITHUB_OUTPUT")
    if not destination:
        raise EvidenceError("GITHUB_OUTPUT is required to bind the producing job.")
    serialized = json.dumps(binding, sort_keys=True, separators=(",", ":"))
    with Path(destination).open("a", encoding="utf-8") as output:
        output.write("binding=" + serialized + "\n")
    print(f"Bound {args.kind}: {binding['payload_count']} verified payloads to source/run/attempt.")


if __name__ == "__main__":
    try:
        main()
    except (EvidenceError, OSError) as error:
        raise SystemExit("Candidate evidence binding failed: " + str(error)) from None
