import html
from abc import ABC, abstractmethod
from collections.abc import Iterable, Sequence
from dataclasses import dataclass
from decimal import Decimal
from typing import final


@dataclass(frozen=True)
class Sale:
    product: str
    amount: Decimal


class ReportExporter(ABC):
    @final
    def export(self, sales: Iterable[Sale]) -> str:
        """Template method: @final nhắc lớp con không override, để thứ tự các bước cố định."""
        rows = [sale for sale in sales if sale.amount > 0]
        return self._format_header() + self._format_body(rows) + self._format_footer()

    @abstractmethod
    def _format_body(self, rows: Sequence[Sale]) -> str: ...

    def _format_header(self) -> str:
        return ""

    def _format_footer(self) -> str:
        return ""

    @staticmethod
    def _format_amount(amount: Decimal) -> str:
        # Không dùng str(): Decimal("1E+3") sẽ ra "1E+3" thay vì "1000" và làm hỏng cột CSV.
        return f"{amount:f}"


class CsvExporter(ReportExporter):
    def _format_header(self) -> str:
        return "Product,Amount\n"

    def _format_body(self, rows: Sequence[Sale]) -> str:
        return "\n".join(
            f"{self._quote(row.product)},{self._format_amount(row.amount)}" for row in rows
        )

    @staticmethod
    def _quote(value: str) -> str:
        return '"' + value.replace('"', '""') + '"'


class HtmlExporter(ReportExporter):
    def _format_header(self) -> str:
        return "<table>"

    def _format_body(self, rows: Sequence[Sale]) -> str:
        return "".join(self._format_row(row) for row in rows)

    def _format_footer(self) -> str:
        return "</table>"

    def _format_row(self, row: Sale) -> str:
        amount = self._format_amount(row.amount)
        return f"<tr><td>{html.escape(row.product)}</td><td>{amount}</td></tr>"
