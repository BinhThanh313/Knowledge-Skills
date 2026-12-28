# Decorator trong Python

- File trong `io`: file nhị phân bọc bởi `GzipFile`, `BufferedWriter`.
- Middleware WSGI/ASGI: app bọc app, cùng một cách gọi.
- Cú pháp `@`: `@functools.cache`, `@functools.wraps` bọc một hàm bằng hàm khác.

Dễ nhầm: cú pháp `@decorator` của Python bọc **hàm hoặc class** lúc định nghĩa, còn pattern Decorator bọc **object** lúc chạy. Ý tưởng giống nhau (giữ cách gọi, thêm hành vi), nhưng khi thi nói tới pattern thì vẽ class có cùng interface.

Ví dụ 1: `write_text` chỉ biết file nhị phân. Bọc thêm nén và bộ đệm mà không sửa hàm này.

```python
def write_text(stream: BinaryIO) -> None:
    stream.write(TEXT.encode())


write_text(io.BytesIO())  # ghi thường
with io.BufferedWriter(gzip.GzipFile(fileobj=compressed, mode="wb")) as stream:  # đệm + nén
    write_text(stream)
```

Ví dụ 2: `@cache` thêm việc nhớ kết quả mà không sửa thân hàm.

```python
@cache
def square(number: int) -> int:
    return number * number
```

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/decorator/test_stdlib.py)
