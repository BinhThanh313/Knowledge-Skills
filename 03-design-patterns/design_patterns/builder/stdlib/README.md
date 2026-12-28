# Builder trong Python

- `io.StringIO` (`write` → `getvalue()`). Ghép ít chuỗi thì `"".join(parts)` là đủ.
- `argparse.ArgumentParser` (`add_argument` → `parse_args()`).
- `email.message.EmailMessage` (gán header, `set_content`, `add_attachment` → `as_bytes()`).
- SQLAlchemy: `select(User).where(...).order_by(...).limit(10)`.

Ví dụ: `EmailMessage` tự mã hóa ký tự có dấu trong header, việc mà tự nối chuỗi rất dễ quên.

```python
message = EmailMessage()
message["To"] = "a@x.com"
message["Subject"] = "Báo cáo"
message.as_bytes()  # ... Subject: =?utf-8?b?QsOhbyBjw6Fv?= ...
```

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/builder/test_stdlib.py)
