# Template Method: ví dụ thực tế

## Vấn đề

Xuất CSV và HTML đều làm: lọc dữ liệu → header → body → footer. Viết riêng gây lặp code (DRY) và khó sửa quy trình chung. Ví dụ đời thực: pha trà và cà phê cùng quy trình đun nước → pha → rót → thêm topping.

![Pha trà, pha cà phê và khung xuất báo cáo](template-method.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Abstract Class | Quy trình pha đồ uống | `ReportExporter` |
| Template Method | Thứ tự các bước | `export` |
| Concrete Class | Trà, cà phê | `CsvExporter`, `HtmlExporter` |

## Sơ đồ

```mermaid
classDiagram
    class ReportExporter {
        <<abstract>>
        +export(sales) str
        #_format_body(rows)* str
        #_format_header() str
    }
    ReportExporter <|-- CsvExporter
    ReportExporter <|-- HtmlExporter
```

Template method (`export`) gắn `@final`: Python không cấm override lúc chạy, nhưng mypy/pyright sẽ báo lỗi. Bước có `@abstractmethod` bắt buộc override; hook (`_format_header`) có mặc định, tùy chọn override. Dấu `_` ở đầu tên nghĩa là chỉ dùng trong lớp cha và lớp con.

## Code

```python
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
```

Code chạy được: [`reports.py`](reports.py)

## Unit test

Test khung bằng một lớp con tối giản, rồi test riêng phần định dạng của từng lớp con.

```python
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
```

Test đầy đủ: [`test_reports.py`](../../../tests/template_method/test_reports.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/template_method
```
