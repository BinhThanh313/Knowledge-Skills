# Builder: bài tập nâng cao

Viết `QueryBuilder` sinh câu SQL đơn giản:
- Các hàm `select(*columns)`, `from_(table)`, `where(condition)`, `order_by(column, desc=False)`, `limit(count)`. `from_` có dấu `_` vì `from` là từ khóa của Python.
- `build()` trả đúng thứ tự `SELECT ... FROM ... WHERE ... ORDER BY ... LIMIT ...` bất kể thứ tự gọi; nhiều `where` nối bằng `AND`.
- Không `select` mặc định `SELECT *`; thiếu `from_` hoặc `limit <= 0` ném `ValueError`.
- Viết unit test cho từng quy tắc; mở rộng Step Builder: mỗi bước một class để ép gọi `from_` trước `build`.

<details>
<summary>Lời giải</summary>

- Code: [`queries.py`](queries.py)
- Test: [`test_queries.py`](../../../tests/builder/test_queries.py)

```python
def build(self) -> str:
    if not self._table.strip():
        raise ValueError("Thiếu from_.")

    clauses = [f"SELECT {', '.join(self._columns) or '*'}", f"FROM {self._table}"]
    if self._conditions:
        clauses.append(f"WHERE {self._format_conditions()}")
    if self._orderings:
        clauses.append(f"ORDER BY {', '.join(self._orderings)}")
    if self._limit is not None:
        clauses.append(f"LIMIT {self._limit}")
    return " ".join(clauses)
```

Điểm cần chú ý:
- Mỗi bước chỉ lưu dữ liệu, còn thứ tự câu SQL do `build()` quyết định, nên gọi bước nào trước cũng được.
- Nhiều `where` được bọc ngoặc: `(a OR b) AND (c)`. Không bọc thì `AND` chạy trước `OR` và câu lệnh sai nghĩa.
- Hàm `select(...)` trả `FromStep` chỉ có `from_`. Python không có bước biên dịch, nhưng mypy/pyright báo ngay khi quên `from_`; không dùng chúng thì lúc chạy vẫn ném `AttributeError`.
- Builder ghép chuỗi trực tiếp, không chống SQL injection. Giá trị người dùng nhập phải dùng tham số: `where("Id = :id")`.

</details>
