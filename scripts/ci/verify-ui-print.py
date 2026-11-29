#!/usr/bin/env python3
"""Verify real Chromium print exports; never claim physical printer acceptance."""

import json
from pathlib import Path
import sys

from pypdf import PdfReader


def main() -> None:
    root = Path(sys.argv[1])
    expected = {
        "pos-k80.pdf": (80, "Sữa tươi UI"),
        "invoice-reprint-k80.pdf": (80, "Sữa tươi UI"),
        "return-k80.pdf": (80, "PHIẾU"),
        "purchase-a4.pdf": (210, "Phiếu"),
    }
    results = []
    for filename, (width_mm, content) in expected.items():
        pdf = PdfReader(root / filename)
        if not pdf.pages:
            raise SystemExit(f"{filename}: no pages")
        if filename in {"pos-k80.pdf", "invoice-reprint-k80.pdf"} and len(pdf.pages) != 1:
            raise SystemExit(f"{filename}: this single-item fixture must fit one page without an orphan footer")
        widths = [float(p.mediabox.width) * 25.4 / 72 for p in pdf.pages]
        if any(abs(w - width_mm) > 0.8 for w in widths):
            raise SystemExit(f"{filename}: wrong paper width {widths}; expected {width_mm}mm")
        text = "\n".join(p.extract_text() or "" for p in pdf.pages)
        # Some PDF extractors insert spaces around combined Vietnamese glyphs.
        normalized = " ".join(text.split())
        if content.casefold() not in normalized.casefold():
            raise SystemExit(f"{filename}: document text missing: {content}")
        for forbidden in ("Hủy hóa đơn đã thanh toán", "Xác nhận nhập kho", "Đăng xuất"):
            if forbidden in normalized:
                raise SystemExit(f"{filename}: screen controls leaked into print: {forbidden}")
        if filename == "purchase-a4.pdf":
            if len(pdf.pages) < 2:
                raise SystemExit("purchase-a4.pdf: long receipt did not exercise pagination")
            if "UI-035" not in text:
                raise SystemExit("purchase-a4.pdf: last synthetic purchase line missing")
        results.append({"file": filename, "pages": len(pdf.pages), "widths_mm": widths,
                        "text_check": "PASS", "paper_check": "PASS"})
    report = {"status": "PASS", "scope": "Headless browser print-to-PDF; native dialog and physical printer NOT VERIFIED",
              "documents": results}
    (root / "print-verification.json").write_text(json.dumps(report, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(json.dumps(report, ensure_ascii=False))


if __name__ == "__main__":
    main()
