# Adapter trong Python

| Adapter | Adaptee (đang có) | Target (client cần) |
| --- | --- | --- |
| `io.TextIOWrapper` | File nhị phân (byte) | File dạng chữ (`TextIO`) |
| `functools.cmp_to_key` | Hàm so sánh hai phần tử | Hàm `key` mà `sorted` cần |
| `logging.Handler` của thư viện ngoài (Sentry, Loki) | API riêng của thư viện | `logging.Handler` |
| Driver theo DB-API 2.0 (`sqlite3`, `psycopg`) | Giao thức riêng của từng database | `Connection`, `Cursor` |

Ví dụ 1, `TextIOWrapper`: `count_lines` chỉ biết file dạng chữ, nhưng đọc được file, mạng hay bộ nhớ vì mọi file nhị phân đều bọc được.

```python
def count_lines(reader: TextIO) -> int:
    return sum(1 for _ in reader)


raw = io.BytesIO("Hà Nội\nĐà Nẵng".encode())
count_lines(io.TextIOWrapper(raw, encoding="utf-8"))  # 2
```

Ví dụ 2, `cmp_to_key`: `sorted` đòi `key`, ta chỉ có hàm so sánh hai phần tử.

```python
def by_length(a: str, b: str) -> int:
    return len(a) - len(b)


sorted(["ccc", "a", "bb"], key=cmp_to_key(by_length))  # ["a", "bb", "ccc"]
```

Ví dụ 3, tự viết adapter cho kiểu của thư viện chuẩn: [`LineCallbackWriter`](line_callback_writer.py) kế thừa `io.TextIOBase` và đẩy từng dòng vào một hàm. Nhờ đó đưa được output của `print` vào log mà không sửa code đang gọi `print`:

```python
with LineCallbackWriter(logger.info) as writer, redirect_stdout(writer):
    old_code_that_prints()
```

Test cho cả ba ví dụ: [`test_stdlib.py`](../../../tests/adapter/test_stdlib.py)
