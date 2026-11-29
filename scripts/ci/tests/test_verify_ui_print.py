"""Regression checks based on immutable, real Chrome/Edge print exports."""

from contextlib import redirect_stdout
from dataclasses import replace
import importlib.util
import io
import json
from pathlib import Path
import shutil
import sys
import tempfile
import unittest

from pypdf import PdfReader, PdfWriter


REPOSITORY = Path(__file__).resolve().parents[3]
SPEC = importlib.util.spec_from_file_location("verify_ui_print", REPOSITORY / "scripts/ci/verify-ui-print.py")
verifier = importlib.util.module_from_spec(SPEC)
sys.modules[SPEC.name] = verifier
SPEC.loader.exec_module(verifier)
FIXTURES = REPOSITORY / "docs/06-testing/evidence/2026-11-29/trang-ui/print"


class VerifyUiPrintTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        # Read-only: tests never rewrite the historical PDFs or their reports.
        cls.observations = {
            (browser, filename): verifier.read_pages(FIXTURES / browser / filename)
            for browser in ("chrome", "msedge")
            for filename in verifier.EXPECTED
        }

    def purchase(self):
        return [replace(page, text=verifier.normalize(page.text))
                for page in self.observations["chrome", "purchase-a4.pdf"]]

    def rejected_purchase(self, pages, message):
        with self.assertRaisesRegex(verifier.VerificationError, message):
            verifier.verify_document("purchase-a4.pdf", pages)

    def test_real_chrome_and_edge_exports_pass(self):
        for (browser, filename), pages in self.observations.items():
            with self.subTest(browser=browser, filename=filename):
                result = verifier.verify_document(filename, pages)
                self.assertEqual(result["paper_check"], "PASS")
                self.assertEqual(len(result["heights_mm"]), len(pages))
                if filename == "purchase-a4.pdf":
                    fixture = result["purchase_fixture"]
                    self.assertEqual((fixture["lines"], fixture["units"], fixture["total_vnd"]), (35, 70, 350000))
                    self.assertEqual(fixture["table_header_pages"], list(range(1, len(pages) + 1)))
                    self.assertEqual(fixture["signatures_page"], len(pages))
                else:
                    self.assertEqual(result["pages"], 1)

    def test_rejects_wrong_a4_height_on_later_page_with_correct_width(self):
        pages = self.purchase()
        pages[2] = replace(pages[2], height_mm=280)
        self.rejected_purchase(pages, "wrong paper height")

    def test_rejects_wrong_k80_height(self):
        pages = [replace(self.observations["chrome", "return-k80.pdf"][0], height_mm=297)]
        with self.assertRaisesRegex(verifier.VerificationError, "wrong paper height"):
            verifier.verify_document("return-k80.pdf", pages)

    def test_rejects_orphan_blank_page_on_each_k80_document(self):
        for filename in ("pos-k80.pdf", "invoice-reprint-k80.pdf", "return-k80.pdf"):
            with self.subTest(filename=filename):
                pages = self.observations["chrome", filename]
                extra_page = replace(pages[0], text="")
                with self.assertRaisesRegex(verifier.VerificationError, "must fit one page"):
                    verifier.verify_document(filename, pages + [extra_page])

    def test_rejects_missing_middle_line_even_when_last_line_present(self):
        pages = self.purchase()
        start = pages[1].text.index("UI-018")
        end = pages[1].text.index("UI-019")
        pages[1] = replace(pages[1], text=pages[1].text[:start] + pages[1].text[end:])
        self.assertIn("UI-035", pages[-1].text)
        self.rejected_purchase(pages, "missing=.*UI-018")

    def test_rejects_duplicate_line_even_with_35_rows(self):
        pages = self.purchase()
        pages[1] = replace(pages[1], text=pages[1].text.replace("UI-019", "UI-018"))
        self.rejected_purchase(pages, "duplicates=.*UI-018")

    def test_rejects_missing_first_product_even_when_all_ui_codes_present(self):
        pages = self.purchase()
        start = pages[0].text.index("Sữa tươi UI")
        end = pages[0].text.index("UI-002")
        pages[0] = replace(pages[0], text=pages[0].text[:start] + pages[0].text[end:])
        self.rejected_purchase(pages, "expected all 35 unique purchase lines")

    def test_rejects_wrong_line_values_even_when_totals_unchanged(self):
        for replacement in ("Hộp 1 5.000 đ 10.000 đ", "Hộp 2 6.000 đ 10.000 đ", "Hộp 2 5.000 đ 9.000 đ"):
            with self.subTest(replacement=replacement):
                pages = self.purchase()
                pages[1] = replace(pages[1], text=pages[1].text.replace("Hộp 2 5.000 đ 10.000 đ", replacement, 1))
                self.rejected_purchase(pages, "name or .* missing/wrong")

    def test_rejects_wrong_money_or_summary_counts(self):
        for original, replacement in (("350.000 đ", "340.000 đ"), ("70 đơn vị", "69 đơn vị"), ("35 mặt hàng", "34 mặt hàng")):
            with self.subTest(replacement=replacement):
                pages = self.purchase()
                pages[-1] = replace(pages[-1], text=pages[-1].text.replace(original, replacement))
                self.rejected_purchase(pages, "final-page total")

    def test_rejects_missing_signature_labels_or_instruction(self):
        for label in ("Người giao hàng", "Người nhận hàng", "Ký, ghi rõ họ tên"):
            with self.subTest(label=label):
                pages = self.purchase()
                pages[-1] = replace(pages[-1], text=pages[-1].text.replace(label, "", 1))
                self.rejected_purchase(pages, "signatures or footer missing/wrong")

    def test_rejects_signatures_on_a_separate_page(self):
        pages = self.purchase()
        position = pages[-1].text.index("Người giao hàng")
        footer = pages[-1].text[position:]
        pages[-1] = replace(pages[-1], text=pages[-1].text[:position])
        pages.append(replace(pages[-1], text=footer))
        self.rejected_purchase(pages, "must be on the final page")

    def test_rejects_missing_repeated_table_header(self):
        pages = self.purchase()
        pages[1] = replace(pages[1], text=pages[1].text.replace("Sản phẩm Đơn vị Số lượng Giá nhập Thành tiền", ""))
        self.rejected_purchase(pages, "repeated table header missing")

    def test_rejects_single_page_purchase(self):
        pages = self.purchase()
        pages = [replace(pages[0], text=" ".join(page.text for page in pages))]
        self.rejected_purchase(pages, "did not exercise pagination")

    def test_rejects_screen_controls(self):
        pages = self.purchase()
        pages[0] = replace(pages[0], text=pages[0].text + " Đăng xuất")
        self.rejected_purchase(pages, "screen controls leaked")

    def test_cli_failure_replaces_stale_pass_report(self):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            for filename in verifier.EXPECTED:
                shutil.copyfile(FIXTURES / "chrome" / filename, root / filename)
            with redirect_stdout(io.StringIO()):
                self.assertEqual(verifier.main([str(root)]), 0)
            report_path = root / "print-verification.json"
            self.assertEqual(json.loads(report_path.read_text())["status"], "PASS")

            # Change a copied real PDF's second-page height, retaining its text
            # and A4 width. This exercises the actual pypdf/CLI boundary too.
            pdf = PdfReader(root / "purchase-a4.pdf")
            pdf.pages[1].mediabox.upper_right = (pdf.pages[1].mediabox.right, 280 * 72 / 25.4)
            writer = PdfWriter()
            for page in pdf.pages:
                writer.add_page(page)
            writer.write(root / "purchase-a4.pdf")
            with redirect_stdout(io.StringIO()):
                self.assertEqual(verifier.main([str(root)]), 1)
            report = json.loads(report_path.read_text())
            self.assertEqual(report["status"], "FAIL")
            self.assertIn("wrong paper height", report["error"])
            self.assertIn("physical printer NOT VERIFIED", report["scope"])


if __name__ == "__main__":
    unittest.main()
