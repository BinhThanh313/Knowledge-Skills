# Builder: ví dụ thực tế

## Vấn đề

Object nhiều thuộc tính tùy chọn sinh `__init__` dài khó đọc và dễ truyền nhầm thứ tự. Ví dụ đời thực: gọi bánh mì Subway chọn bánh, nhân, rau, sốt từng bước.

```python
email = Email("a@x.com", ("b@x.com",), None, None, "Báo cáo", "Nội dung", True, None)
```

![Làm bánh mì từng lớp và EmailBuilder tạo Email từng bước](builder.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Builder | Người làm bánh | `EmailBuilder` |
| Các bước | Chọn bánh, nhân, rau | `to`, `cc`, `subject`... |
| Product | Ổ bánh hoàn chỉnh | `Email` |

## Sơ đồ

```mermaid
classDiagram
    class EmailBuilder {
        -str to
        -str subject
        -list~str~ cc
        +to(str) EmailBuilder
        +cc(str) EmailBuilder
        +subject(str) EmailBuilder
        +build() Email
    }
    EmailBuilder ..> Email : tạo
```

## Code

```python
class EmailBuilder:
    def __init__(self) -> None:
        self._to = ""
        self._cc: list[str] = []
        # ... các thuộc tính và bước còn lại viết tương tự

    def to(self, address: str) -> Self:
        self._to = address
        return self

    def build(self) -> Email:
        if not self._to.strip():
            raise ValueError("Thiếu người nhận.")

        # Chép danh sách cc để email đã tạo không đổi khi builder được dùng tiếp.
        return Email(self._to, tuple(self._cc), self._subject, self._body, self._is_high_priority)


email = EmailBuilder().to("a@x.com").subject("Báo cáo").high_priority().build()
```

Biến thể GoF có thêm `Director` điều khiển thứ tự gọi bước. Trong Python, object đơn giản dùng `@dataclass` và truyền tham số theo tên (`Email(to="a@x.com", subject="Báo cáo")`) là đủ.

Code chạy được: [`emails.py`](emails.py)

## Unit test

Test ba điều: giá trị mặc định, quy tắc bắt buộc ở `build()`, và object đã tạo không bị builder sửa ngược.

```python
def test_build_without_recipient_raises():
    with pytest.raises(ValueError):
        EmailBuilder().subject("Hi").build()


def test_build_builder_reused_does_not_change_earlier_email():
    builder = EmailBuilder().to("a@x.com")
    first = builder.build()
    builder.cc("b@x.com")
    assert first.cc == ()
```

Test đầy đủ: [`test_emails.py`](../../../tests/builder/test_emails.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/builder
```
