from abc import ABC

REJECTED = "Từ chối"


class Approver(ABC):
    """Handler: duyệt nếu trong hạn mức, nếu không thì chuyển cho người kế tiếp."""

    title: str
    limit: int

    def __init__(self) -> None:
        self._next: Approver | None = None

    def set_next(self, approver: "Approver") -> "Approver":
        """Trả về approver vừa nhận để nối tiếp: a.set_next(b).set_next(c)."""
        self._next = approver
        return approver

    def handle(self, amount: int) -> str:
        if amount <= self.limit:
            return self.title
        if self._next is None:
            return REJECTED
        return self._next.handle(amount)


class TeamLead(Approver):
    title = "Trưởng nhóm"
    limit = 1_000_000


class Manager(Approver):
    title = "Trưởng phòng"
    limit = 10_000_000


class Director(Approver):
    title = "Giám đốc"
    limit = 50_000_000
