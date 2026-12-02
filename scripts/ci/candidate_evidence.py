"""Bind candidate inputs to real, complete artifacts from the current workflow run."""

from dataclasses import dataclass
import hashlib
import io
import json
import os
from pathlib import Path, PurePosixPath
import re
import stat
import subprocess
import urllib.error
import urllib.parse
import urllib.request
import xml.etree.ElementTree as ET
import zipfile


KINDS = {
    "regression": ("test-results", "build-and-test", "tests.trx"),
    "browser": ("browser-pos-e2e", "pos-browser", "browser.trx"),
    "demo": ("demo-seed-restore", "demo-rehearsal", "result.json"),
}
MAX_ARCHIVE_BYTES = 128 * 1024 * 1024
MAX_PAYLOAD_BYTES = 512 * 1024 * 1024
SHA = re.compile(r"[0-9a-f]{40}\Z")
DIGEST = re.compile(r"[0-9a-f]{64}\Z")
NUMBER = re.compile(r"[1-9][0-9]{0,19}\Z")


class EvidenceError(ValueError):
    pass


def require(condition, message):
    if not condition:
        raise EvidenceError(message)


def json_object(raw):
    def unique(pairs):
        result = {}
        for key, value in pairs:
            require(key not in result, "Duplicate JSON key.")
            result[key] = value
        return result
    def invalid_constant(_):
        raise EvidenceError("Non-finite JSON constant.")
    try:
        result = json.loads(raw, object_pairs_hook=unique, parse_constant=invalid_constant)
    except (TypeError, ValueError, UnicodeError) as error:
        raise EvidenceError("Missing or malformed JSON object.") from error
    require(isinstance(result, dict), "Expected a JSON object.")
    return result


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def digest_value(value):
    require(isinstance(value, str), "Missing artifact digest.")
    value = value.removeprefix("sha256:")
    require(DIGEST.fullmatch(value) is not None, "Malformed SHA-256 digest.")
    return value


@dataclass(frozen=True)
class Context:
    source_sha: str
    checkout_sha: str
    run_id: str
    run_attempt: str
    repository: str
    repository_id: str
    workflow: str
    base_sha: str | None = None

    def validate(self):
        require(isinstance(self.source_sha, str) and SHA.fullmatch(self.source_sha), "Invalid source SHA.")
        require(self.checkout_sha == self.source_sha, "Checkout differs from source SHA.")
        for value in (self.run_id, self.run_attempt, self.repository_id):
            require(isinstance(value, str) and NUMBER.fullmatch(value), "Missing or malformed run/attempt/repository ID.")
        require(isinstance(self.repository, str) and re.fullmatch(r"[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+", self.repository), "Invalid repository.")
        require(isinstance(self.workflow, str) and bool(self.workflow.strip()), "Missing workflow name.")
        require(self.base_sha is None or (isinstance(self.base_sha, str) and SHA.fullmatch(self.base_sha)), "Malformed base SHA.")


def context_from_environment():
    event_path = os.environ.get("GITHUB_EVENT_PATH")
    event = json_object(Path(event_path).read_bytes()) if event_path else {}
    pr = event.get("pull_request") or {}
    require(isinstance(pr, dict), "Malformed pull request event.")
    context = Context(
        pr.get("head", {}).get("sha") or os.environ.get("GITHUB_SHA"),
        subprocess.check_output(["git", "rev-parse", "HEAD"], text=True).strip(),
        os.environ.get("GITHUB_RUN_ID"), os.environ.get("GITHUB_RUN_ATTEMPT"),
        os.environ.get("GITHUB_REPOSITORY"), os.environ.get("GITHUB_REPOSITORY_ID"),
        os.environ.get("GITHUB_WORKFLOW"), pr.get("base", {}).get("sha"),
    )
    context.validate()
    return context


def relative_name(name):
    require(isinstance(name, str) and name and not any(ord(c) < 32 for c in name), "Invalid payload path.")
    path = PurePosixPath(name)
    require(bool(path.parts) and not path.is_absolute() and path.as_posix() == name and ".." not in path.parts
            and "\\" not in name and ":" not in name, "Unsafe or noncanonical payload path.")
    return name


def read_archive(data):
    require(len(data) <= MAX_ARCHIVE_BYTES, "Artifact ZIP is too large.")
    files, names = {}, set()
    try:
        with zipfile.ZipFile(io.BytesIO(data)) as archive:
            entries = archive.infolist()
            require(0 < len(entries) <= 10000, "Empty or oversized artifact file list.")
            require(sum(x.file_size for x in entries) <= MAX_PAYLOAD_BYTES, "Artifact payloads are too large.")
            for entry in entries:
                name = relative_name(entry.filename.rstrip("/") if entry.is_dir() else entry.filename)
                require(name not in names, "Duplicate artifact payload path.")
                names.add(name)
                require(not entry.flag_bits & 1, "Encrypted artifact payload is unsupported.")
                mode = stat.S_IFMT(entry.external_attr >> 16)
                require(mode in (0, stat.S_IFREG, stat.S_IFDIR), "Artifact contains a link or special file.")
                if not entry.is_dir():
                    require(mode != stat.S_IFDIR, "Artifact file has directory mode.")
                    files[name] = archive.read(entry)
    except (zipfile.BadZipFile, RuntimeError, NotImplementedError) as error:
        raise EvidenceError("Invalid artifact ZIP.") from error
    return files


def read_directory(directory):
    directory = Path(directory)
    require(directory.is_dir() and not directory.is_symlink(), "Missing or linked evidence directory.")
    files = {}
    for path in directory.rglob("*"):
        require(not path.is_symlink(), "Evidence directory contains a symlink.")
        if path.is_file():
            files[relative_name(path.relative_to(directory).as_posix())] = path.read_bytes()
        else:
            require(path.is_dir(), "Evidence directory contains a special file.")
    return files


def verify_manifest(files):
    require("SHA256SUMS.txt" in files, "Missing checksum manifest.")
    try:
        lines = files["SHA256SUMS.txt"].decode("utf-8").splitlines()
    except UnicodeError as error:
        raise EvidenceError("Malformed checksum manifest.") from error
    entries = {}
    require(bool(lines), "Empty checksum manifest.")
    for line in lines:
        match = re.fullmatch(r"([0-9a-f]{64})  (.+)", line)
        require(match is not None, "Malformed checksum entry.")
        checksum, name = match.groups()
        name = relative_name(name)
        require(name != "SHA256SUMS.txt" and name not in entries, "Duplicate or recursive manifest entry.")
        entries[name] = checksum
    require(set(entries) == set(files) - {"SHA256SUMS.txt"}, "Manifest does not cover exactly every payload.")
    for name, checksum in entries.items():
        require(sha256(files[name]) == checksum, "Payload checksum mismatch: " + name)
    return entries


def verify_provenance(provenance, kind, context):
    expected = {
        "source_head_sha": context.source_sha, "checkout_sha": context.source_sha,
        "base_sha": context.base_sha, "run_id": context.run_id, "run_attempt": context.run_attempt,
        "workflow": context.workflow, "job": KINDS[kind][1],
        "run_url": f"https://github.com/{context.repository}/actions/runs/{context.run_id}",
    }
    for key, value in expected.items():
        require(key in provenance and provenance[key] == value, "Evidence provenance mismatch: " + key)


def expected_regression_names():
    """Approved Must trace inventory; read from the checked-out source, not a CI count."""
    source = Path(__file__).resolve().parents[2] / "docs/06-testing/test-cases/official-must-method-evidence.json"
    matrix = json_object(source.read_bytes())
    rows = matrix.get("rows")
    baseline = matrix.get("execution")
    require(isinstance(rows, list) and len(rows) == 27, "Missing official 27-Must inventory.")
    require(isinstance(baseline, dict) and type(baseline.get("total")) is int
            and baseline["total"] > 0, "Invalid approved regression baseline.")
    names = set()
    for row in rows:
        selected = row.get("selected_test_results")
        require(isinstance(selected, list) and selected, "Must entry has no executable results.")
        for result in selected:
            name = result.get("test_name")
            require(isinstance(name, str) and name.strip(), "Missing named Must result.")
            names.add(name)
    require(len(names) >= len(rows), "Must inventory has insufficient named results.")
    return names, baseline["total"]


BROWSERS = frozenset(("chromium", "chrome", "msedge", "firefox"))
BROWSER_METHOD = "PosBrowserE2e_LoginAddPayAndReceipt_WithTraceAndDatabaseReconciliation"


def verify_result(files, kind, context):
    required = KINDS[kind][2]
    require(required in files and files[required], "Missing required test/rehearsal result.")
    if kind == "demo":
        result = json_object(files[required])
        require(result.get("status") == "PASS" and result.get("source_sha") == context.source_sha
                and result.get("restored_all_31_table_fingerprints_match") is True
                and result.get("repeat_on_empty_database_business_evidence_matches") is True
                and result.get("runner_owned_tmpfs_database_required") is True,
                "Demo result lacks successful owned restore/repeat assertions.")
        require(files.get("source.json") and files.get("restored.json")
                and files["source.json"] == files["restored.json"], "Demo restored data is missing or different.")
        require(files.get("repeat.json") and files.get("restore.log") and files.get("ownership.json"),
                "Missing demo repeat, restore or ownership evidence.")
        ownership = json_object(files["ownership.json"])
        require(ownership.get("status") == "PASS", "Demo ownership evidence is not successful.")
        dump_entries = [name for name in files if re.fullmatch(r"smartmart-demo-[0-9-]+-[0-9a-f]{12}\.dump", name)]
        require(len(dump_entries) == 1 and files[dump_entries[0]], "Missing or ambiguous demo backup dump.")
        checksum_lines = files.get("dump-SHA256SUMS.txt", b"").decode("utf-8").splitlines()
        require(checksum_lines == [sha256(files[dump_entries[0]]) + "  " + dump_entries[0]],
                "Demo dump checksum does not match restored backup.")
        try:
            cleanup = files.get("cleanup.txt", b"").decode("utf-8").splitlines()
        except UnicodeError as error:
            raise EvidenceError("Malformed demo cleanup evidence.") from error
        require(cleanup == [
            "remaining_demo_databases=0", "container_removed=true; owned disposable cluster removed"
        ], "Demo cleanup evidence is missing or unsuccessful.")
    else:
        try:
            root = ET.fromstring(files[required])
            ns = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
            counters = root.find(".//" + ns + "Counters")
            results = root.findall(".//" + ns + "UnitTestResult")
            require(counters is not None and results, "TRX contains no executed tests.")
            total = int(counters.attrib["total"])
            require(total == len(results) and total > 0 and int(counters.attrib["executed"]) == total
                    and int(counters.attrib["passed"]) == total
                    and all(r.get("outcome") == "Passed" for r in results), "TRX is incomplete or not all Passed.")
            require(all(int(counters.attrib.get(k, "0")) == 0 for k in
                        ("failed", "error", "timeout", "aborted", "notExecuted")), "TRX contains unsuccessful results.")
            names = [r.get("testName") for r in results]
            require(all(isinstance(name, str) and name.strip() for name in names)
                    and len(set(names)) == total, "TRX has missing or duplicate test names.")
            if kind == "regression":
                expected, baseline = expected_regression_names()
                require(total >= baseline, "Regression is smaller than approved test baseline.")
                require(expected.issubset(set(names)), "Regression TRX lacks one or more official Must named results.")
            elif kind == "browser":
                targets = []
                for name in names:
                    require(BROWSER_METHOD in name, "Non-POS result in browser evidence.")
                    matches = [browser for browser in BROWSERS
                               if re.search(r"(?<![a-z])" + browser + r"(?![a-z])", name, re.IGNORECASE)]
                    require(len(matches) == 1, "Cannot identify exactly one browser target in TRX result.")
                    targets.extend(matches)
                require(len(targets) == len(BROWSERS) and set(targets) == BROWSERS,
                        "Browser TRX must include exactly four distinct required targets.")
        except EvidenceError:
            raise
        except (ET.ParseError, KeyError, ValueError) as error:
            raise EvidenceError("Malformed or unsuccessful TRX.") from error


def binding_for(files, kind, context):
    context.validate()
    require(kind in KINDS, "Unknown QA artifact kind.")
    entries = verify_manifest(files)
    require("provenance.json" in files, "Missing provenance payload.")
    provenance = json_object(files["provenance.json"])
    verify_provenance(provenance, kind, context)
    verify_result(files, kind, context)
    return {
        "schema_version": 1, "kind": kind, "source_head_sha": context.source_sha,
        "checkout_sha": context.checkout_sha, "base_sha": context.base_sha,
        "run_id": context.run_id, "run_attempt": context.run_attempt,
        "repository": context.repository, "job": KINDS[kind][1],
        "manifest_sha256": sha256(files["SHA256SUMS.txt"]),
        "provenance_sha256": sha256(files["provenance.json"]), "payload_count": len(entries),
    }


def parse_outputs(outputs, kind, context):
    require(isinstance(outputs, dict) and set(outputs) == {"artifact_id", "artifact_digest", "evidence_binding"},
            "Missing or unexpected reusable-workflow outputs.")
    artifact_id = outputs["artifact_id"]
    require(isinstance(artifact_id, str) and NUMBER.fullmatch(artifact_id), "Missing or malformed artifact ID.")
    digest = digest_value(outputs["artifact_digest"])
    binding = json_object(outputs["evidence_binding"])
    expected = {
        "schema_version": 1, "kind": kind, "source_head_sha": context.source_sha,
        "checkout_sha": context.checkout_sha, "base_sha": context.base_sha,
        "run_id": context.run_id, "run_attempt": context.run_attempt,
        "repository": context.repository, "job": KINDS[kind][1],
    }
    require(set(binding) == set(expected) | {"manifest_sha256", "provenance_sha256", "payload_count"}, "Malformed evidence binding.")
    require(type(binding["schema_version"]) is int and all(binding[k] == v for k, v in expected.items()),
            "Output evidence identity differs from this source/run/attempt.")
    digest_value(binding["manifest_sha256"])
    digest_value(binding["provenance_sha256"])
    require(type(binding["payload_count"]) is int and binding["payload_count"] > 0, "Invalid payload count.")
    return artifact_id, digest, binding


def verify_metadata(metadata, artifact_id, digest, kind, context):
    require(isinstance(metadata, dict), "Missing artifact API metadata.")
    expected_name = f"{KINDS[kind][0]}-{context.run_id}-{context.run_attempt}"
    require(type(metadata.get("id")) is int and metadata["id"] == int(artifact_id), "Artifact API ID mismatch.")
    require(metadata.get("name") == expected_name and metadata.get("expired") is False, "Wrong or expired artifact.")
    require(digest_value(metadata.get("digest")) == digest, "Artifact output/API digest mismatch.")
    require(type(metadata.get("size_in_bytes")) is int and 0 < metadata["size_in_bytes"] <= MAX_ARCHIVE_BYTES,
            "Invalid artifact API size.")
    run = metadata.get("workflow_run")
    require(isinstance(run, dict) and type(run.get("id")) is int and run["id"] == int(context.run_id),
            "Artifact comes from another workflow run.")
    require(run.get("head_sha") == context.source_sha, "Artifact API source SHA mismatch.")
    for key in ("repository_id", "head_repository_id"):
        require(type(run.get(key)) is int and run[key] == int(context.repository_id), "Artifact repository mismatch.")


def verify_artifact(outputs, kind, context, client):
    artifact_id, digest, output_binding = parse_outputs(outputs, kind, context)
    metadata = client.metadata(artifact_id)
    verify_metadata(metadata, artifact_id, digest, kind, context)
    archive = client.download(artifact_id)
    require(len(archive) == metadata["size_in_bytes"] and sha256(archive) == digest, "Downloaded ZIP digest/size mismatch.")
    files = read_archive(archive)
    actual = binding_for(files, kind, context)
    require(actual == output_binding, "Downloaded evidence differs from the producing job's binding.")
    return {
        "artifact_id": artifact_id, "artifact_name": metadata["name"], "zip_sha256": digest,
        "zip_bytes": len(archive), "binding": actual, "provenance": json_object(files["provenance.json"]),
        "payload_sha256": verify_manifest(files),
        "artifact_url": f"https://github.com/{context.repository}/actions/runs/{context.run_id}/artifacts/{artifact_id}",
    }


class NoRedirect(urllib.request.HTTPRedirectHandler):
    def redirect_request(self, request, fp, code, message, headers, new_url):
        return None


class GitHubArtifacts:
    """Read artifacts by immutable ID; never forward the GitHub token to storage redirects."""

    def __init__(self, context, token):
        require(isinstance(token, str) and bool(token), "Missing read-only Actions token.")
        require(os.environ.get("GITHUB_API_URL", "https://api.github.com") == "https://api.github.com", "Unexpected GitHub API origin.")
        self.base = f"https://api.github.com/repos/{context.repository}/actions/artifacts/"
        self.headers = {"Accept": "application/vnd.github+json", "Authorization": "Bearer " + token,
                        "X-GitHub-Api-Version": "2022-11-28", "User-Agent": "SmartMart-candidate-evidence"}
        self.opener = urllib.request.build_opener(NoRedirect())

    def metadata(self, artifact_id):
        try:
            request = urllib.request.Request(self.base + artifact_id, headers=self.headers)
            with self.opener.open(request, timeout=45) as response:
                return json_object(response.read(2 * 1024 * 1024 + 1))
        except urllib.error.URLError as error:
            raise EvidenceError("Cannot read artifact API metadata.") from error

    def download(self, artifact_id):
        request = urllib.request.Request(self.base + artifact_id + "/zip", headers=self.headers)
        try:
            with self.opener.open(request, timeout=45) as response:
                return response.read(MAX_ARCHIVE_BYTES + 1)
        except urllib.error.HTTPError as error:
            require(error.code == 302, "Cannot obtain artifact archive redirect.")
            location = error.headers.get("Location", "")
            parsed = urllib.parse.urlsplit(location)
            require(parsed.scheme == "https" and parsed.hostname and not parsed.username and not parsed.password,
                    "Invalid archive storage redirect.")
            try:
                # Deliberately construct a new request without Authorization.
                with urllib.request.urlopen(location, timeout=45) as response:
                    return response.read(MAX_ARCHIVE_BYTES + 1)
            except urllib.error.URLError as download_error:
                raise EvidenceError("Cannot download artifact archive.") from download_error
        except urllib.error.URLError as error:
            raise EvidenceError("Cannot download artifact archive.") from error
