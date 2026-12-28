# Template Method trong Python

- `threading.Thread`: override `run`, còn `start` lo việc tạo thread.
- `json.JSONEncoder`: override `default`.
- `html.parser.HTMLParser`: hook `handle_starttag`, `handle_data`.
- `unittest.TestCase`: hook `setUp`, `tearDown`; class-based view của Django (`get`, `post`).

Ví dụ: `HTMLParser.feed` giữ khung duyệt HTML và gọi bước `handle_starttag` của lớp con.

```python
class LinkCollector(HTMLParser):
    """HTMLParser.feed giữ khung duyệt HTML, ta chỉ override bước xử lý thẻ mở."""

    def __init__(self) -> None:
        super().__init__()
        self.links: list[str] = []

    def handle_starttag(self, tag: str, attrs: list[tuple[str, str | None]]) -> None:
        href = dict(attrs).get("href")
        if tag == "a" and href:
            self.links.append(href)
```

`VietnameseDateEncoder` trong cùng file kế thừa `json.JSONEncoder` để ghi ngày dạng `dd/mm/yyyy`.

Code: [`python_hooks.py`](python_hooks.py)

Test cho các ví dụ: [`test_python_template_method.py`](test_python_template_method.py)
