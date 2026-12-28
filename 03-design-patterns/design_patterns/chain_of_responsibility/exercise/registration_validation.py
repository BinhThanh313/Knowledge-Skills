from abc import ABC, abstractmethod
from collections.abc import Sequence
from dataclasses import dataclass
from email.utils import parseaddr


@dataclass(frozen=True)
class Registration:
    email: str
    password: str


class UserRepository(ABC):
    @abstractmethod
    def email_exists(self, email: str) -> bool: ...


class ValidationHandler(ABC):
    """Trả danh sách lỗi, rỗng nghĩa là hợp lệ. Handler không biết mình nằm ở đâu trong chuỗi."""

    @abstractmethod
    def validate(self, registration: Registration) -> list[str]: ...


class NotEmptyHandler(ValidationHandler):
    EMAIL_ERROR = "Email không được trống"
    PASSWORD_ERROR = "Mật khẩu không được trống"

    def validate(self, registration: Registration) -> list[str]:
        errors = []
        if not registration.email.strip():
            errors.append(self.EMAIL_ERROR)
        if not registration.password.strip():
            errors.append(self.PASSWORD_ERROR)
        return errors


# Các handler dưới bỏ qua giá trị trống: đó là việc của NotEmptyHandler, tránh báo hai lỗi cho một ô.


class EmailFormatHandler(ValidationHandler):
    ERROR = "Email sai định dạng"

    def validate(self, registration: Registration) -> list[str]:
        email = registration.email
        return [] if not email.strip() or self._is_email(email) else [self.ERROR]

    @staticmethod
    def _is_email(value: str) -> bool:
        # So lại địa chỉ để loại dạng "Tên <a@x.com>" mà parseaddr cũng chấp nhận.
        _, address = parseaddr(value)
        name, _, domain = address.rpartition("@")
        return address == value and bool(name) and bool(domain)


class PasswordStrengthHandler(ValidationHandler):
    ERROR = "Mật khẩu cần ít nhất 8 ký tự và có số"
    _MIN_LENGTH = 8

    def validate(self, registration: Registration) -> list[str]:
        password = registration.password
        return [] if not password.strip() or self._is_strong(password) else [self.ERROR]

    @classmethod
    def _is_strong(cls, password: str) -> bool:
        return len(password) >= cls._MIN_LENGTH and any(char.isdecimal() for char in password)


class EmailNotTakenHandler(ValidationHandler):
    ERROR = "Email đã được đăng ký"

    def __init__(self, users: UserRepository) -> None:
        self._users = users

    def validate(self, registration: Registration) -> list[str]:
        email = registration.email
        return [self.ERROR] if email.strip() and self._users.email_exists(email) else []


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
