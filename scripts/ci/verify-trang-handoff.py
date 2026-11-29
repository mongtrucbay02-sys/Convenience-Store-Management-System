#!/usr/bin/env python3
"""Verify the exact Git bytes of the Trang report and design handoff bundle.

Uses Python's standard library and read-only Git commands. No credentials,
database, downloads, document rendering, or approval actions are involved.
"""

import argparse
from collections import Counter
from datetime import datetime, timezone
import hashlib
import io
import json
from pathlib import Path, PurePosixPath
import re
import subprocess
import sys
import xml.etree.ElementTree as ET
import zipfile


REVIEWED_COMMIT = "dca85e758cedca05aae59f55b89c6b2ea268c2c0"
REPORT_ROOT = "docs/10-final-report/"
REPORT_NAME = "trang-khao-sat-giao-dien-254"
DESIGN_MANIFEST = "docs/04-system-design/ui/trang-ui-source-manifest.json"


class VerificationError(Exception):
    pass


def require(condition, message):
    if not condition:
        raise VerificationError(message)


def safe_path(path):
    value = PurePosixPath(path)
    require(bool(path) and not value.is_absolute() and ".." not in value.parts
            and "\\" not in path, f"Unsafe repository/archive path: {path}")
    return path


def digest(data):
    return hashlib.sha256(data).hexdigest()


def git_blob_sha(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()


def check_bytes(label, data, expected_sha256, expected_size=None, expected_blob=None):
    require(digest(data) == expected_sha256, f"{label}: SHA-256 mismatch")
    if expected_size is not None:
        require(len(data) == expected_size, f"{label}: byte count mismatch")
    if expected_blob is not None:
        require(git_blob_sha(data) == expected_blob, f"{label}: Git blob SHA mismatch")
    return {"path": label, "bytes": len(data), "sha256": digest(data),
            "git_blob_sha": git_blob_sha(data)}


class GitSource:
    def __init__(self, repository):
        self.repository = repository
        self.cache = {}

    def read(self, commit, path):
        require(re.fullmatch(r"[0-9a-f]{40}", commit) is not None,
                "Use a complete 40-character commit SHA, not a moving branch name")
        safe_path(path)
        key = (commit, path)
        if key not in self.cache:
            result = subprocess.run(["git", "cat-file", "blob", commit + ":" + path],
                                    cwd=self.repository, capture_output=True)
            require(result.returncode == 0,
                    f"Cannot read {commit}:{path}; fetch that exact commit before retrying")
            self.cache[key] = result.stdout
        return self.cache[key]


def read_zip(data, label):
    try:
        archive = zipfile.ZipFile(io.BytesIO(data))
        infos = [member for member in archive.infolist() if not member.is_dir()]
        names = [safe_path(member.filename) for member in infos]
        require(len(names) == len(set(names)), f"{label}: duplicate ZIP member names")
        require(archive.testzip() is None, f"{label}: ZIP CRC failure")
        return archive, infos
    except (zipfile.BadZipFile, RuntimeError) as error:
        raise VerificationError(f"{label}: unreadable ZIP: {error}") from error


def verify(repository, commit):
    source = GitSource(repository)
    report = json.loads(source.read(commit, REPORT_ROOT + REPORT_NAME + ".manifest.json"))
    qa = json.loads(source.read(commit, REPORT_ROOT + REPORT_NAME + ".qa.json"))
    design = json.loads(source.read(commit, DESIGN_MANIFEST))
    checked = []
    for field in ("document", "markdown", "generator", "evidence"):
        record = report[field]
        require(PurePosixPath(record["path"]).name == record["path"], "Report filenames must be local basenames")
        path = REPORT_ROOT + record["path"]
        checked.append(check_bytes(path, source.read(commit, path), record["sha256"], record.get("bytes")))
    document = source.read(commit, REPORT_ROOT + report["document"]["path"])
    require(qa["docx_sha256"] == digest(document), "QA record is bound to a different Word file")
    require(qa["markdown_sha256"] == report["markdown"]["sha256"], "QA Markdown hash mismatch")
    require(report["source_commit"] == qa["source_commit"], "Report/QA application source mismatch")
    evidence = json.loads(source.read(commit, REPORT_ROOT + report["evidence"]["path"]))
    require(evidence["source_commit"] == report["source_commit"], "Figure evidence source mismatch")
    figure_hashes = []
    for figure in report["figures"]:
        checked.append(check_bytes(figure["path"], source.read(commit, figure["path"]), figure["sha256"]))
        figure_hashes.append(figure["sha256"])
    require(Counter(figure_hashes) == Counter(item["sha256"] for item in evidence["screenshots"]),
            "Report figures differ from the evidence index")

    doc_zip, doc_members = read_zip(document, "Word")
    with doc_zip:
        names = [member.filename for member in doc_members]
        require(not any("vba" in name.lower() or name.startswith("word/embeddings/") for name in names),
                "Unexpected macro or embedded attachment in Word")
        media = [name for name in names if name.startswith("word/media/")]
        require(Counter(digest(doc_zip.read(name)) for name in media) == Counter(figure_hashes),
                "Embedded Word images differ from the reviewed figure bytes")
        xml = ET.fromstring(doc_zip.read("word/document.xml"))
        properties = xml.findall(".//{http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing}docPr")
        require(len(properties) == len(figure_hashes) and all(p.attrib.get("descr") for p in properties),
                "Missing figure description in Word")
        relations = ET.fromstring(doc_zip.read("word/_rels/document.xml.rels"))
        external = {r.attrib["Target"] for r in relations if r.attrib.get("TargetMode") == "External"}
        require(external == {link["target"] for link in report["external_links"]},
                "Word external relationships do not match the report manifest")

    archive_path = design["archive_path"]
    archive_bytes = source.read(commit, archive_path)
    checked.append(check_bytes(archive_path, archive_bytes, design["archive_sha256"],
                               expected_blob=design["archive_git_blob_sha"]))
    archive, infos = read_zip(archive_bytes, "QuickMart design ZIP")
    members = design["members"]
    require(len(members) == len({m["path"] for m in members}), "Duplicate member in design manifest")
    require({i.filename for i in infos} == {m["path"] for m in members}, "ZIP member inventory mismatch")
    require(len(infos) == design["member_count"], "ZIP member count mismatch")
    with archive:
        for member in members:
            check_bytes(member["path"], archive.read(member["path"]), member["sha256"], member["size_bytes"])

    references = design["referenced_sources"]
    require(len(references) == design["referenced_source_count"], "Source count mismatch")
    require(len(references) == len({(r["commit"], r["path"]) for r in references}), "Duplicate source reference")
    for record in references:
        check_bytes(record["path"], source.read(record["commit"], record["path"]),
                    record["sha256"], record["size_bytes"], record["git_blob_sha"])

    result = {
        "schema_version": 1, "status": "PASS_BYTES_AND_STRUCTURE",
        "checked_at": datetime.now(timezone.utc).isoformat(), "bundle_commit": commit,
        "verifier_sha256": digest(Path(__file__).read_bytes()),
        "application_source": report["source_commit"],
        "checks": {"report_files": 4, "embedded_figures": len(media),
                   "unique_external_relationships": len(external), "design_zip_members": len(members),
                   "referenced_source_hashes": len(references), "source_sha256_and_git_blob_verified": True},
        "verified_files": checked,
        "recorded_render": {"status": "EXISTING_RECORD_HASH_BOUND_NOT_RERENDERED",
                            "pages": qa["page_count"], "figures": qa["figures"],
                            "pdf_sha256": qa["render_pdf_sha256"]},
        "limitations": ["This helper does not render Word or visually inspect pages.",
                        "ZIP member hashes do not evaluate workbook cell contents or design quality.",
                        "Technical checks do not confirm human design handoff, academic acceptance or physical printing."]
    }
    return result, {report["document"]["path"]: document, PurePosixPath(archive_path).name: archive_bytes}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--repository", type=Path, default=Path("."))
    parser.add_argument("--commit", default=REVIEWED_COMMIT, help="Full commit SHA containing the report bundle")
    parser.add_argument("--output", type=Path, help="Write the verification JSON (otherwise stdout)")
    parser.add_argument("--materialize-to", type=Path, help="Copy exact Word and design ZIP bytes into this directory")
    args = parser.parse_args()
    try:
        result, binaries = verify(args.repository, args.commit)
        if args.materialize_to:
            args.materialize_to.mkdir(parents=True, exist_ok=True)
            for name, data in binaries.items():
                target = args.materialize_to / name
                if target.exists():
                    require(target.is_file() and target.read_bytes() == data,
                            f"Refusing to replace different existing file: {target}")
                else:
                    with target.open("xb") as stream:
                        stream.write(data)
        rendered = json.dumps(result, ensure_ascii=False, indent=2) + "\n"
        if args.output:
            args.output.parent.mkdir(parents=True, exist_ok=True)
            args.output.write_text(rendered, encoding="utf-8")
            print(json.dumps({"status": result["status"], "bundle_commit": args.commit,
                              "checks": result["checks"], "output": str(args.output)}, ensure_ascii=False))
        else:
            print(rendered, end="")
    except (VerificationError, KeyError, ValueError, OSError, ET.ParseError) as error:
        print(f"Handoff verification failed: {error}", file=sys.stderr)
        raise SystemExit(1)


if __name__ == "__main__":
    main()
