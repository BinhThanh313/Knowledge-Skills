# Facade trong Python

- `Path.read_text` / `write_text` (che `FileIO`, `BufferedReader`, `TextIOWrapper`).
- `subprocess.run` (che `Popen`, pipe, chờ tiến trình kết thúc), `logging.basicConfig`.
- `requests.get` (socket, DNS, TLS, connection pool).
- `Session` của SQLAlchemy (theo dõi thay đổi, sinh SQL, kết nối, transaction).

Ví dụ: `path.read_text(encoding="utf-8")` thay cho các bước sau.

```python
def read_manually(path: Path) -> str:
    with io.FileIO(path) as raw, io.BufferedReader(raw) as buffered:
        with io.TextIOWrapper(buffered, encoding="utf-8") as reader:
            return reader.read()
```

`json.dumps` cũng là facade, che `JSONEncoder` và việc ghép từng đoạn chuỗi.

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/facade/test_stdlib.py)
