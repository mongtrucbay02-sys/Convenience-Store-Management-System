#!/usr/bin/env python3
"""Verify the FrontendE2E synthetic print fixture, not physical printer acceptance."""

import argparse
from collections import Counter
from dataclasses import dataclass
import json
from pathlib import Path
import re
import sys
import unicodedata

from pypdf import PdfReader
from pypdf.errors import PdfReadError


SCOPE = "Headless browser print-to-PDF; native dialog and physical printer NOT VERIFIED"
PAPER_TOLERANCE_MM = 0.8
EXPECTED = {
    "pos-k80.pdf": (80, 200, "Sữa tươi UI"),
    "invoice-reprint-k80.pdf": (80, 200, "Sữa tươi UI"),
    "return-k80.pdf": (80, 200, "Phiếu trả hàng"),
    "purchase-a4.pdf": (210, 297, "PHIẾU NHẬP HÀNG"),
}
# These values come from SeedFrontendAsync in PostgreSqlRuntimeTests.Frontend.cs.
FIRST_PRODUCT = "Sữa tươi UI nguyên chất không đường — hộp giấy kiểm tra tiếng Việt và tên sản phẩm dài"
SYNTHETIC_PRODUCT = "Sản phẩm mô phỏng tiếng Việt có tên dài để kiểm tra xuống dòng trong bản in phiếu nhập"
PURCHASE_NAMES = {FIRST_PRODUCT: FIRST_PRODUCT} | {
    f"UI-{index:03}": f"UI-{index:03} {SYNTHETIC_PRODUCT}" for index in range(2, 36)
}
ROW_MARKER = re.compile(re.escape(FIRST_PRODUCT) + r"|(?<![\w-])UI-\d{3}(?![\w-])")
TABLE_HEADER = "Sản phẩm Đơn vị Số lượng Giá nhập Thành tiền"
SIGNATURES = "Người giao hàng Ký, ghi rõ họ tên Người nhận hàng Ký, ghi rõ họ tên"
FOOTNOTE = "Phiếu nội bộ · Trạng thái trên phiếu phản ánh dữ liệu tại thời điểm mở bản in."


class VerificationError(ValueError):
    """An exported document does not match the known browser test fixture."""


@dataclass(frozen=True)
class PageObservation:
    width_mm: float
    height_mm: float
    text: str


def normalize(text: str) -> str:
    """Ignore line wrapping and canonically equivalent Vietnamese glyphs."""
    return " ".join(unicodedata.normalize("NFC", text).split())


def read_pages(path: Path) -> list[PageObservation]:
    pdf = PdfReader(path)
    return [
        PageObservation(
            float(page.mediabox.width) * 25.4 / 72,
            float(page.mediabox.height) * 25.4 / 72,
            page.extract_text() or "",
        )
        for page in pdf.pages
    ]


def verify_purchase(page_texts: list[str]) -> dict:
    """Check every fixture row, not just the final row or an aggregate count."""
    if len(page_texts) < 2:
        raise VerificationError("long receipt did not exercise pagination")
    text = " ".join(page_texts)
    rows = list(ROW_MARKER.finditer(text))
    counts = Counter(row.group() for row in rows)
    if counts != Counter(PURCHASE_NAMES.keys()):
        missing = sorted(set(PURCHASE_NAMES) - counts.keys())
        unexpected = sorted(counts.keys() - set(PURCHASE_NAMES))
        duplicates = sorted(name for name, count in counts.items() if count > 1)
        raise VerificationError(
            f"expected all 35 unique purchase lines; missing={missing}, "
            f"unexpected={unexpected}, duplicates={duplicates}"
        )

    total_label = "Tổng cộng:"
    if text.count(total_label) != 1:
        raise VerificationError("expected exactly one purchase total")
    total_position = text.index(total_label)
    if total_position < rows[-1].end():
        raise VerificationError("purchase total appears before the final product line")

    # Header repetition can fall between two rows in extracted text. A complete
    # row must still contain its own name, unit, quantity, unit cost and amount.
    for index, row in enumerate(rows):
        end = rows[index + 1].start() if index + 1 < len(rows) else total_position
        content = normalize(text[row.start():end].replace(TABLE_HEADER, " "))
        expected = f"{PURCHASE_NAMES[row.group()]} Hộp 2 5.000 đ 10.000 đ"
        if content != expected:
            raise VerificationError(f"purchase line {row.group()!r}: name or 2 × 5.000 đ = 10.000 đ missing/wrong")

    header_pages = []
    for number, page_text in enumerate(page_texts, start=1):
        first_row = ROW_MARKER.search(page_text)
        if first_row:
            if page_text.count(TABLE_HEADER) != 1 or page_text.index(TABLE_HEADER) > first_row.start():
                raise VerificationError(f"purchase page {number}: repeated table header missing or misplaced")
            header_pages.append(number)

    # Keep totals and both signature spaces together after the last product.
    # The page count may change with browser font metrics; pagination is tested
    # without hard-coding today's four-page output.
    final_page = page_texts[-1]
    if total_label not in final_page:
        raise VerificationError("purchase total and signatures must be on the final page")
    expected_footer = f"Tổng cộng: 350.000 đ 35 mặt hàng · 70 đơn vị {SIGNATURES} {FOOTNOTE}"
    if final_page[final_page.index(total_label):] != expected_footer:
        raise VerificationError("purchase final-page total, 35 lines / 70 units, signatures or footer missing/wrong")
    for label, expected_count in (("Người giao hàng", 1), ("Người nhận hàng", 1), ("Ký, ghi rõ họ tên", 2)):
        if text.count(label) != expected_count:
            raise VerificationError(f"purchase signature field missing or duplicated: {label}")

    return {
        "lines": 35,
        "units": 70,
        "total_vnd": 350000,
        "line_values_check": "PASS",
        "table_header_pages": header_pages,
        "signatures_page": len(page_texts),
        "signatures_check": "PASS",
    }


def verify_document(filename: str, pages: list[PageObservation]) -> dict:
    width_mm, height_mm, content = EXPECTED[filename]
    if not pages:
        raise VerificationError(f"{filename}: no pages")
    if filename.endswith("-k80.pdf") and len(pages) != 1:
        raise VerificationError(f"{filename}: this single-item fixture must fit one page without an orphan footer")
    widths = [page.width_mm for page in pages]
    heights = [page.height_mm for page in pages]
    for dimension, measurements, expected in (("width", widths, width_mm), ("height", heights, height_mm)):
        if any(abs(value - expected) > PAPER_TOLERANCE_MM for value in measurements):
            raise VerificationError(f"{filename}: wrong paper {dimension} {measurements}; expected {expected}mm")
    page_texts = [normalize(page.text) for page in pages]
    if any(not text for text in page_texts):
        raise VerificationError(f"{filename}: blank page")
    text = " ".join(page_texts)
    if content.casefold() not in text.casefold():
        raise VerificationError(f"{filename}: document text missing: {content}")
    for forbidden in ("Hủy hóa đơn đã thanh toán", "Xác nhận nhập kho", "Đăng xuất"):
        if forbidden.casefold() in text.casefold():
            raise VerificationError(f"{filename}: screen controls leaked into print: {forbidden}")
    result = {
        "file": filename,
        "pages": len(pages),
        "widths_mm": widths,
        "heights_mm": heights,
        "text_check": "PASS",
        "paper_check": "PASS",
        "pagination_check": "PASS",
    }
    if filename == "purchase-a4.pdf":
        try:
            result["purchase_fixture"] = verify_purchase(page_texts)
        except VerificationError as error:
            raise VerificationError(f"{filename}: {error}") from error
    return result


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("directory", type=Path, help="directory containing the four FrontendE2E PDF exports")
    root = parser.parse_args(argv).directory
    report = {"status": "PASS", "scope": SCOPE, "documents": []}
    try:
        for filename in EXPECTED:
            report["documents"].append(verify_document(filename, read_pages(root / filename)))
    except (VerificationError, OSError, PdfReadError) as error:
        # A rerun must never leave a stale PASS report for an invalid export.
        report["status"] = "FAIL"
        report["error"] = str(error)
    (root / "print-verification.json").write_text(
        json.dumps(report, indent=2, ensure_ascii=False) + "\n", encoding="utf-8"
    )
    print(json.dumps(report, ensure_ascii=False))
    return 0 if report["status"] == "PASS" else 1


if __name__ == "__main__":
    sys.exit(main())
