# Template Method: bài tập nâng cao

Xây `DataImporter[T]` với template method `import_data(source)`: `_read` → `_parse` → `_validate` → `_save` → `_on_completed` (hook).
- Viết `CsvCustomerImporter`, `JsonProductImporter`; `_validate` mặc định bỏ bản ghi `None`.
- Không còn bản ghi hợp lệ thì không gọi `_save`; trả `ImportResult` (đọc / hợp lệ / lỗi).
- Viết unit test kiểm tra thứ tự gọi các bước (dùng spy), trường hợp rỗng và từng importer.

<details>
<summary>Lời giải</summary>

- Code: [`importers.py`](importers.py)
- Test: [`test_importers.py`](../../../tests/template_method/test_importers.py)

```python
@final
def import_data(self, source: str) -> ImportResult:
    """Template method: _read → _parse → _validate → _save → _on_completed."""
    raw_records = self._read(source)
    records = [self._parse(raw_record) for raw_record in raw_records]
    valid_records = [record for record in records if self._validate(record)]

    if valid_records:
        self._save(valid_records)

    result = ImportResult(
        read=len(raw_records),
        valid=len(valid_records),
        failed=len(raw_records) - len(valid_records),
    )
    self._on_completed(result)
    return result
```

Điểm cần chú ý:
- `import_data` gắn `@final`, nên mypy/pyright báo lỗi nếu lớp con override để bỏ bước `_validate` hay đổi thứ tự.
- Importer nhận hàm đọc file (`Callable[[str], str]`) và `RecordStore[T]` qua `__init__`, nhờ vậy test không cần file hay database.
- Một bản ghi hỏng được tính vào `failed`, không làm dừng cả lần import.
- Override `_validate` gọi lại `super()._validate` để giữ quy tắc bỏ `None` của lớp cha (LSP).
- `class DataImporter[T]` là cú pháp generic của Python 3.12. Bản cũ hơn viết `Generic[T]` với `TypeVar`.

</details>
