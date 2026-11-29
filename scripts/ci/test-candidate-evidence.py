#!/usr/bin/env python3
"""Negative artifact/identity tests; no GitHub credentials, network or database."""

from copy import deepcopy
import importlib.util
import io
import json
import os
from pathlib import Path
import stat
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch
import urllib.error
import warnings
import zipfile

import candidate_evidence as evidence

SCRIPT_DIR = Path(__file__).resolve().parent
spec = importlib.util.spec_from_file_location("candidate_policy", SCRIPT_DIR / "require-candidate-gates.py")
policy = importlib.util.module_from_spec(spec)
spec.loader.exec_module(policy)


def encode(value):
    return (json.dumps(value, sort_keys=True) + "\n").encode()


def manifest(files):
    files["SHA256SUMS.txt"] = "".join(
        evidence.sha256(data) + "  " + name + "\n"
        for name, data in sorted(files.items()) if name != "SHA256SUMS.txt"
    ).encode()


def zip_bytes(files, extra=()):
    buffer = io.BytesIO()
    with warnings.catch_warnings():
        warnings.simplefilter("ignore", UserWarning)
        with zipfile.ZipFile(buffer, "w", zipfile.ZIP_DEFLATED) as archive:
            for name, data in files.items():
                archive.writestr(name, data)
            for name, data in extra:
                archive.writestr(name, data)
    return buffer.getvalue()


def files_for(kind, context):
    files = {"provenance.json": encode({
        "source_head_sha": context.source_sha, "checkout_sha": context.checkout_sha,
        "base_sha": context.base_sha, "run_id": context.run_id, "run_attempt": context.run_attempt,
        "workflow": context.workflow, "job": evidence.KINDS[kind][1],
        "run_url": f"https://github.com/{context.repository}/actions/runs/{context.run_id}",
    }), "payload.txt": b"Synthetic test payload only.\n"}
    if kind == "demo":
        files["result.json"] = encode({
            "status": "PASS", "source_sha": context.source_sha,
            "restored_all_31_table_fingerprints_match": True,
            "repeat_on_empty_database_business_evidence_matches": True,
            "runner_owned_tmpfs_database_required": True,
        })
        files["source.json"] = b'{"reconciled":true}\n'
        files["restored.json"] = files["source.json"]
        files["repeat.json"] = files["source.json"]
        files["restore.log"] = b"Restore PASS\n"
        files["ownership.json"] = encode({"status": "PASS"})
        dump_name = "smartmart-demo-2026-11-29-" + context.source_sha[:12] + ".dump"
        files[dump_name] = b"synthetic pg_dump fixture bytes"
        files["dump-SHA256SUMS.txt"] = (
            evidence.sha256(files[dump_name]) + "  " + dump_name + "\n"
        ).encode()
        files["cleanup.txt"] = b"remaining_demo_databases=0\ncontainer_removed=true; owned disposable cluster removed\n"
    else:
        if kind == "browser":
            names = [
                "PostgreSqlRuntimeTests.PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation"
                + "(browserTarget: " + browser + ")"
                for browser in ("chromium", "chrome", "msedge", "firefox")
            ]
        else:
            names = ["synthetic-one", "synthetic-two"]
        result_rows = "".join(
            '<UnitTestResult testName="' + name + '" outcome="Passed" />' for name in names
        )
        count = str(len(names))
        trx = ('<TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">'
               '<Results>' + result_rows + '</Results>'
               '<ResultSummary><Counters total="' + count + '" executed="' + count
               + '" passed="' + count
               + '" failed="0" error="0" timeout="0" notExecuted="0" /></ResultSummary></TestRun>')
        files[evidence.KINDS[kind][2]] = trx.encode()
    manifest(files)
    return files


class FakeArtifacts:
    def __init__(self, artifacts):
        self.artifacts = artifacts
        self.calls = []

    def metadata(self, artifact_id):
        self.calls.append(("metadata", artifact_id))
        return self.artifacts[artifact_id]["metadata"]

    def download(self, artifact_id):
        self.calls.append(("download", artifact_id))
        return self.artifacts[artifact_id]["zip"]


class CandidateEvidenceTests(unittest.TestCase):
    rejected_cases = 0

    def setUp(self):
        self.context = evidence.Context("a" * 40, "a" * 40, "1234", "2", "example/project", "5678", "QA release candidate gate")
        inventory_patch = patch.object(evidence, "expected_regression_names",
                                       return_value=({"synthetic-one", "synthetic-two"}, 2))
        inventory_patch.start()
        self.addCleanup(inventory_patch.stop)
        self.needs = {name: {"result": "success", "outputs": {}} for name in policy.REQUIRED}
        self.artifacts = {}
        for index, kind in enumerate(evidence.KINDS, 10):
            artifact_id = str(index)
            files = files_for(kind, self.context)
            archive = zip_bytes(files)
            digest = evidence.sha256(archive)
            self.artifacts[artifact_id] = {"files": files, "zip": archive, "metadata": {
                "id": index, "name": f"{evidence.KINDS[kind][0]}-1234-2", "expired": False,
                "digest": "sha256:" + digest, "size_in_bytes": len(archive),
                "workflow_run": {"id": 1234, "head_sha": self.context.source_sha,
                                 "repository_id": 5678, "head_repository_id": 5678},
            }}
            self.needs[kind]["outputs"] = {
                "artifact_id": artifact_id, "artifact_digest": digest,
                "evidence_binding": json.dumps(evidence.binding_for(files, kind, self.context)),
            }

    def repack(self, needs, artifacts, kind="regression", *, refresh_manifest=False, extra=()):
        output = needs[kind]["outputs"]
        artifact = artifacts[output["artifact_id"]]
        if refresh_manifest:
            manifest(artifact["files"])
        archive = zip_bytes(artifact["files"], extra)
        artifact["zip"] = archive
        output["artifact_digest"] = evidence.sha256(archive)
        artifact["metadata"]["digest"] = "sha256:" + output["artifact_digest"]
        artifact["metadata"]["size_in_bytes"] = len(archive)

    def rejected(self, needs=None, artifacts=None, context=None, message=None):
        client = FakeArtifacts(artifacts if artifacts is not None else self.artifacts)
        with tempfile.TemporaryDirectory() as temporary:
            output = Path(temporary) / "candidate" / "gates.json"
            published = Path(temporary) / "publish-would-run"
            with self.assertRaises(evidence.EvidenceError) as failure:
                # Mirrors the workflow: a failed evidence step cannot reach publish.
                policy.write_candidate(needs if needs is not None else self.needs,
                                       context or self.context, client, output)
                published.write_text("must never execute")
            if message:
                self.assertIn(message, str(failure.exception))
            self.assertFalse(output.exists())
            self.assertFalse(published.exists())
        type(self).rejected_cases += 1
        return client

    def test_valid_three_artifacts_bind_bytes_provenance_and_hold(self):
        with tempfile.TemporaryDirectory() as temporary:
            output = Path(temporary) / "gates.json"
            result = policy.write_candidate(self.needs, self.context, FakeArtifacts(self.artifacts), output)
            self.assertEqual(result, json.loads(output.read_text()))
            self.assertEqual("HOLD", result["release_gate"])
            self.assertIs(result["deployed"], False)
            self.assertEqual(set(evidence.KINDS), set(result["qa_evidence"]))
            for kind, item in result["qa_evidence"].items():
                self.assertEqual(self.context.source_sha, item["provenance"]["checkout_sha"])
                self.assertEqual("1234", item["binding"]["run_id"])
                self.assertEqual("2", item["binding"]["run_attempt"])
                self.assertEqual(len(item["payload_sha256"]), item["binding"]["payload_count"])

    def test_missing_malformed_reusable_outputs_never_download(self):
        invalid = [None, {}, "success"]
        good = self.needs["regression"]["outputs"]
        invalid += [{k: v for k, v in good.items() if k != missing} for missing in good]
        invalid += [good | {"artifact_id": v} for v in (None, "", "0", "../10", 10)]
        invalid += [good | {"artifact_digest": v} for v in (None, "", "z" * 64)]
        invalid += [good | {"evidence_binding": v} for v in (None, "", "[]", "{bad", '{"kind":"regression","kind":"browser"}')]
        for outputs in invalid:
            with self.subTest(outputs=outputs):
                needs = deepcopy(self.needs)
                needs["regression"]["outputs"] = outputs
                self.assertEqual([], self.rejected(needs=needs).calls)

    def test_output_binding_wrong_or_missing_identity_and_checksum(self):
        wrong = {
            "schema_version": True, "kind": "browser", "source_head_sha": "b" * 40,
            "checkout_sha": "b" * 40, "base_sha": "b" * 40, "run_id": "9999", "run_attempt": "1",
            "repository": "another/project", "job": "pos-browser", "manifest_sha256": "bad",
            "provenance_sha256": None, "payload_count": True,
        }
        for field, value in wrong.items():
            for missing in (False, True):
                with self.subTest(field=field, missing=missing):
                    needs = deepcopy(self.needs)
                    binding = json.loads(needs["regression"]["outputs"]["evidence_binding"])
                    if missing:
                        del binding[field]
                    else:
                        binding[field] = value
                    needs["regression"]["outputs"]["evidence_binding"] = json.dumps(binding)
                    self.assertEqual([], self.rejected(needs=needs).calls)

    def test_reusing_artifact_id_across_jobs_is_blocked(self):
        needs = deepcopy(self.needs)
        needs["browser"]["outputs"]["artifact_id"] = needs["regression"]["outputs"]["artifact_id"]
        self.assertEqual([], self.rejected(needs=needs).calls)

    def test_api_metadata_mismatches_fail_before_zip_download(self):
        changes = [
            ("id", 99), ("id", True), ("name", "test-results-1234-1"), ("expired", True),
            ("digest", "sha256:" + "b" * 64), ("digest", None), ("size_in_bytes", 0),
            ("workflow_run", None),
        ]
        for field, value in changes:
            with self.subTest(field=field, value=value):
                artifacts = deepcopy(self.artifacts)
                artifacts["10"]["metadata"][field] = value
                client = self.rejected(artifacts=artifacts)
                self.assertEqual([("metadata", "10")], client.calls)
        for field, value in (("id", 9999), ("head_sha", "b" * 40), ("repository_id", 9999), ("head_repository_id", 9999)):
            with self.subTest(run_field=field):
                artifacts = deepcopy(self.artifacts)
                artifacts["10"]["metadata"]["workflow_run"][field] = value
                client = self.rejected(artifacts=artifacts)
                self.assertEqual([("metadata", "10")], client.calls)

    def test_actual_provenance_missing_wrong_run_attempt_source_or_shape(self):
        fields = {"source_head_sha": "b" * 40, "checkout_sha": "b" * 40, "base_sha": "b" * 40,
                  "run_id": "9999", "run_attempt": "1", "workflow": "another workflow",
                  "job": "pos-browser", "run_url": "https://github.com/example/project/actions/runs/9999"}
        for field, value in fields.items():
            for missing in (False, True):
                with self.subTest(field=field, missing=missing):
                    needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                    provenance = json.loads(artifacts["10"]["files"]["provenance.json"])
                    if missing:
                        del provenance[field]
                    else:
                        provenance[field] = value
                    artifacts["10"]["files"]["provenance.json"] = encode(provenance)
                    self.repack(needs, artifacts, refresh_manifest=True)
                    self.rejected(needs, artifacts, message="provenance mismatch")
        non_finite = json.loads(self.artifacts["10"]["files"]["provenance.json"]) | {"invalid_constant": float("nan")}
        for raw in (b"[]", b"{broken", b'{"run_id":"1234","run_id":"9999"}', b"\xff", encode(non_finite)):
            with self.subTest(raw=raw):
                needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                artifacts["10"]["files"]["provenance.json"] = raw
                self.repack(needs, artifacts, refresh_manifest=True)
                self.rejected(needs, artifacts, message="JSON")

    def test_zip_tamper_invalid_zip_and_output_binding_checksum_mismatch(self):
        artifacts = deepcopy(self.artifacts)
        artifacts["10"]["zip"] += b"tampered"
        self.rejected(artifacts=artifacts, message="ZIP digest/size")
        needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
        artifacts["10"]["zip"] = b"not a zip"
        artifacts["10"]["metadata"]["size_in_bytes"] = 9
        digest = evidence.sha256(artifacts["10"]["zip"])
        artifacts["10"]["metadata"]["digest"] = digest
        needs["regression"]["outputs"]["artifact_digest"] = digest
        self.rejected(needs, artifacts, message="ZIP")
        for field in ("manifest_sha256", "provenance_sha256"):
            needs = deepcopy(self.needs)
            binding = json.loads(needs["regression"]["outputs"]["evidence_binding"])
            binding[field] = "b" * 64
            needs["regression"]["outputs"]["evidence_binding"] = json.dumps(binding)
            self.rejected(needs=needs, message="producing job's binding")

    def test_manifest_missing_extra_duplicate_unsafe_or_bad_checksum(self):
        def missing_manifest(files): del files["SHA256SUMS.txt"]
        def missing_payload(files): del files["payload.txt"]
        def extra_payload(files): files["unlisted.txt"] = b"not covered"
        def corrupted_payload(files): files["payload.txt"] += b"changed"
        def duplicate(files): files["SHA256SUMS.txt"] += files["SHA256SUMS.txt"].splitlines(keepends=True)[0]
        def traversal(files): files["SHA256SUMS.txt"] += ("a" * 64 + "  ../outside\n").encode()
        def absolute(files): files["SHA256SUMS.txt"] += ("a" * 64 + "  /outside\n").encode()
        def backslash(files): files["SHA256SUMS.txt"] += ("a" * 64 + "  ..\\outside\n").encode()
        def recursive(files): files["SHA256SUMS.txt"] += ("a" * 64 + "  SHA256SUMS.txt\n").encode()
        def malformed(files): files["SHA256SUMS.txt"] = b"not a manifest\n"
        def empty(files): files["SHA256SUMS.txt"] = b""
        for mutation in (missing_manifest, missing_payload, extra_payload, corrupted_payload, duplicate,
                         traversal, absolute, backslash, recursive, malformed, empty):
            with self.subTest(mutation=mutation.__name__):
                needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                mutation(artifacts["10"]["files"])
                self.repack(needs, artifacts)
                self.rejected(needs, artifacts)

    def test_zip_path_traversal_duplicates_and_symlinks_are_rejected(self):
        symlink = zipfile.ZipInfo("linked")
        symlink.create_system = 3
        symlink.external_attr = (stat.S_IFLNK | 0o777) << 16
        for name in ("../outside", "/outside", ".", "..\\outside", "C:/outside", "a/../outside", "payload.txt", symlink):
            with self.subTest(name=str(name)):
                needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                self.repack(needs, artifacts, extra=[(name, b"unsafe")])
                self.rejected(needs, artifacts)

    def test_missing_failed_or_malformed_required_results_are_rejected(self):
        for value in (None, b"not XML", b"<TestRun />"):
            needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
            if value is None:
                del artifacts["10"]["files"]["tests.trx"]
            else:
                artifacts["10"]["files"]["tests.trx"] = value
            self.repack(needs, artifacts, refresh_manifest=True)
            self.rejected(needs, artifacts)
        needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
        artifacts["10"]["files"]["tests.trx"] = artifacts["10"]["files"]["tests.trx"].replace(b'outcome="Passed"', b'outcome="Failed"')
        self.repack(needs, artifacts, refresh_manifest=True)
        self.rejected(needs, artifacts)
        for name, raw in (("result.json", b'{"status":"FAIL"}'), ("cleanup.txt", b"container_removed=false\n"), ("cleanup.txt", b"\xff")):
            needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
            artifacts["12"]["files"][name] = raw
            self.repack(needs, artifacts, "demo", refresh_manifest=True)
            self.rejected(needs, artifacts)

    def test_rv308_09_rejects_one_passed_regression_or_missing_must(self):
        needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
        trx = artifacts["10"]["files"]["tests.trx"]
        trx = trx.replace(b'<UnitTestResult testName="synthetic-two" outcome="Passed" />', b"")
        trx = trx.replace(b'total="2" executed="2" passed="2"', b'total="1" executed="1" passed="1"')
        artifacts["10"]["files"]["tests.trx"] = trx
        self.repack(needs, artifacts, refresh_manifest=True)
        self.rejected(needs, artifacts, message="baseline")

        needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
        artifacts["10"]["files"]["tests.trx"] = artifacts["10"]["files"]["tests.trx"].replace(
            b"synthetic-two", b"unapproved-test")
        self.repack(needs, artifacts, refresh_manifest=True)
        self.rejected(needs, artifacts, message="Must")

    def test_rv308_09_rejects_duplicate_test_names_and_missing_browser(self):
        for kind, artifact_id in (("regression", "10"), ("browser", "11")):
            with self.subTest(kind=kind):
                needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                trx = artifacts[artifact_id]["files"][evidence.KINDS[kind][2]]
                if kind == "regression":
                    trx = trx.replace(b"synthetic-two", b"synthetic-one")
                else:
                    trx = trx.replace(b"browserTarget: firefox", b"browserTarget: chromium")
                artifacts[artifact_id]["files"][evidence.KINDS[kind][2]] = trx
                self.repack(needs, artifacts, kind, refresh_manifest=True)
                self.rejected(needs, artifacts, message="duplicate")

    def test_rv308_09_rejects_demo_without_restore_or_dump(self):
        for missing in ("restored.json", "restore.log", "dump-SHA256SUMS.txt", "ownership.json"):
            with self.subTest(missing=missing):
                needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
                del artifacts["12"]["files"][missing]
                self.repack(needs, artifacts, "demo", refresh_manifest=True)
                self.rejected(needs, artifacts)
        needs, artifacts = deepcopy(self.needs), deepcopy(self.artifacts)
        result = json.loads(artifacts["12"]["files"]["result.json"])
        result["restored_all_31_table_fingerprints_match"] = False
        artifacts["12"]["files"]["result.json"] = encode(result)
        self.repack(needs, artifacts, "demo", refresh_manifest=True)
        self.rejected(needs, artifacts, message="restore")

    def test_failed_cancelled_or_skipped_job_never_reads_artifacts(self):
        for state in ("failure", "cancelled", "skipped"):
            needs = deepcopy(self.needs)
            needs["browser"]["result"] = state
            with self.assertRaises(ValueError):
                policy.verify_candidate(needs, self.context, FakeArtifacts(self.artifacts))

    def test_producer_reads_complete_directory_and_rejects_symlink(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary)
            for name, data in self.artifacts["10"]["files"].items():
                (root / name).write_bytes(data)
            self.assertEqual(evidence.binding_for(evidence.read_directory(root), "regression", self.context),
                             json.loads(self.needs["regression"]["outputs"]["evidence_binding"]))
            (root / "linked").symlink_to(root / "payload.txt")
            with self.assertRaises(evidence.EvidenceError):
                evidence.read_directory(root)

    def test_read_only_token_is_not_forwarded_to_archive_storage(self):
        client = evidence.GitHubArtifacts(self.context, "synthetic-unit-test-token")
        redirect = urllib.error.HTTPError("https://api.github.com/archive", 302, "redirect",
                                          {"Location": "https://storage.example.test/archive"}, None)
        response = io.BytesIO(b"synthetic zip bytes")
        with patch.object(client.opener, "open", side_effect=redirect) as api, \
             patch.object(evidence.urllib.request, "urlopen", return_value=response) as storage:
            self.assertEqual(b"synthetic zip bytes", client.download("10"))
            self.assertIn("Authorization", api.call_args.args[0].headers)
            storage.assert_called_once_with("https://storage.example.test/archive", timeout=45)

    def test_cli_bad_needs_fails_before_any_publish_output(self):
        with tempfile.TemporaryDirectory() as temporary:
            output = Path(temporary) / "gates.json"
            head = subprocess.check_output(["git", "rev-parse", "HEAD"], text=True).strip()
            environment = os.environ | {
                "QA_NEEDS": "{}", "GITHUB_SHA": head, "GITHUB_RUN_ID": "1234", "GITHUB_RUN_ATTEMPT": "2",
                "GITHUB_REPOSITORY": "example/project", "GITHUB_REPOSITORY_ID": "5678", "GITHUB_WORKFLOW": "policy test",
            }
            environment.pop("GITHUB_EVENT_PATH", None)
            environment.pop("GITHUB_TOKEN", None)
            run = subprocess.run([sys.executable, str(SCRIPT_DIR / "require-candidate-gates.py"), "--output", str(output)],
                                 env=environment, capture_output=True, text=True)
            self.assertNotEqual(0, run.returncode)
            self.assertIn("Missing or unexpected QA job verdicts", run.stderr)
            self.assertFalse(output.exists())

    def test_dispatch_only_candidate_and_verification_precedes_publish(self):
        workflow = (SCRIPT_DIR.parent.parent / ".github/workflows/qa-release-candidate.yml").read_text()
        triggers = workflow.split("on:\n", 1)[1].split("permissions:", 1)[0]
        self.assertIn("workflow_dispatch:", triggers)
        self.assertNotIn("pull_request:", triggers)
        self.assertNotIn("push:", triggers)
        self.assertLess(workflow.index("python3 scripts/ci/require-candidate-gates.py\n"), workflow.index("run: dotnet publish"))
        self.assertIn("needs: [regression, browser, demo, policy]", workflow)


if __name__ == "__main__":
    suite = unittest.defaultTestLoader.loadTestsFromTestCase(CandidateEvidenceTests)
    result = unittest.TextTestRunner(verbosity=2).run(suite)
    print(f"Candidate artifact policy: {result.testsRun} tests; {CandidateEvidenceTests.rejected_cases} corrupt/missing/mismatched inputs rejected before publish.")
    raise SystemExit(0 if result.wasSuccessful() else 1)
