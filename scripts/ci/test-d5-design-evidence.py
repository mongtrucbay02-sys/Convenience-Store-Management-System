#!/usr/bin/env python3
"""Negative tests for the read-only D5 V2 baseline/ACL verifier."""
import csv
import hashlib
import importlib.util
import io
import json
import tempfile
import unittest
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SCRIPT = ROOT / "scripts/ci/verify-d5-design-evidence.py"
spec = importlib.util.spec_from_file_location("d5_verifier", SCRIPT)
verifier = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verifier)


class D5DesignEvidenceTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="d5-evidence-")
        self.addCleanup(self.temp.cleanup)
        root = Path(self.temp.name)
        self.baseline = root / "baseline.json"
        self.sums = root / "SHA256SUMS"
        self.matrix = root / "acl.csv"
        self.baseline.write_bytes((verifier.BASE / "baseline.json").read_bytes())
        self.matrix.write_bytes(verifier.MATRIX.read_bytes())
        self.rehash()

    def rehash(self):
        self.sums.write_text(
            hashlib.sha256(self.baseline.read_bytes()).hexdigest() + "  baseline.json\n",
            encoding="utf-8")

    def check(self):
        return verifier.check(self.baseline, self.sums, self.matrix)

    def edit_json(self, fn):
        payload = json.loads(self.baseline.read_text(encoding="utf-8"))
        fn(payload)
        self.baseline.write_text(
            json.dumps(payload, ensure_ascii=False, indent=2) + "\n",
            encoding="utf-8")
        self.rehash()

    def edit_rows(self, fn):
        with self.matrix.open(newline="", encoding="utf-8") as fh:
            reader = csv.DictReader(fh)
            rows = list(reader)
        fn(rows)
        with self.matrix.open("w", newline="", encoding="utf-8") as fh:
            writer = csv.DictWriter(fh, fieldnames=verifier.FIELDS)
            writer.writeheader()
            writer.writerows(rows)

    def test_valid_historical_snapshot_passes(self):
        self.assertEqual("PASS", self.check()["result"])

    def test_baseline_byte_tampering_fails(self):
        self.baseline.write_bytes(self.baseline.read_bytes() + b" ")
        self.assertEqual("FAIL", self.check()["result"])

    def test_duplicate_acl_entry_fails(self):
        self.edit_rows(lambda rows: rows.append(dict(rows[0])))
        self.assertEqual("FAIL", self.check()["result"])

    def test_missing_acl_entry_fails(self):
        self.edit_rows(lambda rows: rows.pop())
        self.assertEqual("FAIL", self.check()["result"])

    def test_acl_role_claim_not_verified_must_remain_pending(self):
        self.edit_rows(lambda rows: rows[0].update(as_is_effective_acl="SELECT+USAGE"))
        self.assertEqual("FAIL", self.check()["result"])

    def test_baseline_catalog_drift_fails_even_when_rehashed(self):
        self.edit_json(lambda data: data["snapshot"]["objects"].pop())
        self.assertEqual("FAIL", self.check()["result"])

    def test_baseline_write_claim_fails_even_when_rehashed(self):
        self.edit_json(lambda data: data.update(writes=1))
        self.assertEqual("FAIL", self.check()["result"])

    def test_privileged_role_claim_fails_even_when_rehashed(self):
        self.edit_json(lambda data: data["snapshot"]["role"].update(rolbypassrls=True))
        self.assertEqual("FAIL", self.check()["result"])


if __name__ == "__main__":
    unittest.main()
