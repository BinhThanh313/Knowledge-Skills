# Factory Method trong Python

- `__iter__`: `for` gọi nó để lấy iterator.
- `logging.Logger.makeRecord`: lớp con quyết định tạo loại `LogRecord` nào.
- `json.loads(..., parse_float=Decimal)`, `collections.defaultdict(list)`: truyền thẳng hàm tạo object. Class trong Python cũng gọi được như hàm, nên nhiều chỗ không cần lớp con.

Ví dụ: `Logger.makeRecord` là factory method đúng kiểu GoF. `Logger.info` giữ nguyên, lớp con đổi loại object được tạo.

```python
class RequestRecord(logging.LogRecord):
    def __init__(self, *args) -> None:
        super().__init__(*args)
        self.request_id = "abc"


class RequestLogger(logging.Logger):
    """Logger.info giữ nguyên, lớp con chỉ quyết định tạo loại LogRecord nào."""

    def makeRecord(
        self, name, level, fn, lno, msg, args, exc_info, func=None, extra=None, sinfo=None
    ):
        return RequestRecord(name, level, fn, lno, msg, args, exc_info, func, sinfo)
```

`__iter__` cũng vậy: `for` không cần biết `list` hay `deque` tạo iterator nào.

Test cho các ví dụ: [`test_python_factory_method.py`](test_python_factory_method.py)
