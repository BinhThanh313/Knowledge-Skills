from collections.abc import Sequence
from decimal import Decimal

from design_patterns.template_method.example.reports import CsvExporter, HtmlExporter, ReportExporter, Sale

SALES = [Sale("Pen", Decimal("10.5")), Sale("Free", Decimal(0))]


class MinimalExporter(ReportExporter):
    """Lớp con tối giản: test khung export mà không dính tới CSV hay HTML."""

    def _format_header(self) -> str:
        return "["

    def _format_body(self, rows: Sequence[Sale]) -> str:
        return ",".join(row.product for row in rows)

    def _format_footer(self) -> str:
        return "]"


def test_export_any_exporter_filters_then_writes_header_body_footer():
    assert MinimalExporter().export(SALES) == "[Pen]"


def test_export_csv_writes_header_and_rows():
    assert CsvExporter().export(SALES) == 'Product,Amount\n"Pen",10.5'


def test_export_html_writes_table():
    assert HtmlExporter().export(SALES) == "<table><tr><td>Pen</td><td>10.5</td></tr></table>"


def test_export_special_characters_are_escaped():
    sales = [Sale('a,"b"<c>', Decimal(1))]
    assert CsvExporter().export(sales).endswith('"a,""b""<c>",1')
    assert "a,&quot;b&quot;&lt;c&gt;" in HtmlExporter().export(sales)


def test_export_amount_in_scientific_notation_is_written_in_full():
    assert CsvExporter().export([Sale("Pen", Decimal("1E+3"))]).endswith(",1000")
