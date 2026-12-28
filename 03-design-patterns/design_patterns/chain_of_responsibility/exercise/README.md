# Chain of Responsibility: bài tập nâng cao

Xây pipeline kiểm tra đăng ký tài khoản với `ValidationHandler`:
- Các handler: `NotEmptyHandler`, `EmailFormatHandler`, `PasswordStrengthHandler` (≥ 8 ký tự, có số), `EmailNotTakenHandler` (dùng `UserRepository`).
- Hỗ trợ dừng ở lỗi đầu tiên và chế độ gom tất cả lỗi mà không phải viết lại handler.
- Viết unit test từng handler, cả chuỗi và `EmailNotTakenHandler` bằng fake repo.

<details>
<summary>Lời giải</summary>

- Code: [`registration_validation.py`](registration_validation.py)
- Test: [`test_registration_validation.py`](../../../tests/chain_of_responsibility/test_registration_validation.py)

```python
class ValidationHandler(ABC):
    """Trả danh sách lỗi, rỗng nghĩa là hợp lệ. Handler không biết mình nằm ở đâu trong chuỗi."""

    @abstractmethod
    def validate(self, registration: Registration) -> list[str]: ...


class RegistrationValidator:
    """Quyết định cách chạy chuỗi, nhờ vậy handler không cần biết chế độ nào đang dùng."""

    def __init__(self, handlers: Sequence[ValidationHandler]) -> None:
        self._handlers = handlers

    def validate_until_first_failure(self, registration: Registration) -> list[str]:
        """Dừng ở handler đầu tiên có lỗi; các handler sau không chạy."""
        for handler in self._handlers:
            if errors := handler.validate(registration):
                return errors
        return []

    def validate_all(self, registration: Registration) -> list[str]:
        """Chạy hết chuỗi và gom mọi lỗi."""
        return [error for handler in self._handlers for error in handler.validate(registration)]
```

Điểm cần chú ý:
- Lời giải giữ chuỗi trong một danh sách thay vì `set_next`. Handler chỉ kiểm tra, còn việc dừng hay chạy tiếp do `RegistrationValidator` quyết định, nên có hai chế độ mà không viết lại handler nào.
- Hai phương thức riêng thay cho tham số `stop_at_first: bool` (tránh flag argument).
- Handler trả danh sách rỗng khi hợp lệ, không trả `None`.
- Ô trống chỉ do `NotEmptyHandler` báo, các handler khác bỏ qua để người dùng không thấy hai lỗi cho một ô.

</details>
