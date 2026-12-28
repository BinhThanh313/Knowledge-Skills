from dataclasses import dataclass
from typing import Self


@dataclass(frozen=True)
class Email:
    to: str
    cc: tuple[str, ...]
    subject: str
    body: str
    is_high_priority: bool


class EmailBuilder:
    DEFAULT_SUBJECT = "(không tiêu đề)"

    def __init__(self) -> None:
        self._to = ""
        self._cc: list[str] = []
        self._subject = self.DEFAULT_SUBJECT
        self._body = ""
        self._is_high_priority = False

    def to(self, address: str) -> Self:
        self._to = address
        return self

    def cc(self, address: str) -> Self:
        self._cc.append(address)
        return self

    def subject(self, subject: str) -> Self:
        self._subject = subject
        return self

    def body(self, body: str) -> Self:
        self._body = body
        return self

    def high_priority(self) -> Self:
        self._is_high_priority = True
        return self

    def build(self) -> Email:
        if not self._to.strip():
            raise ValueError("Thiếu người nhận.")

        # Chép danh sách cc để email đã tạo không đổi khi builder được dùng tiếp.
        return Email(self._to, tuple(self._cc), self._subject, self._body, self._is_high_priority)
