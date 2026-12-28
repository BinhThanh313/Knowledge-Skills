# Chain of Responsibility: ví dụ thực tế

## Vấn đề

Duyệt chi tiêu theo hạn mức bằng `if-else` dồn mọi quy tắc vào một hàm, thêm cấp hoặc đổi thứ tự phải sửa hàm cũ. Ví dụ đời thực: tổng đài chuyển từ nhân viên lên trưởng nhóm rồi quản lý.

```python
def approve(amount: int) -> str:
    if amount <= 1_000_000:
        return "Trưởng nhóm"
    if amount <= 10_000_000:
        return "Trưởng phòng"
    if amount <= 50_000_000:
        return "Giám đốc"
    return "Từ chối"
```

![Tổng đài chuyển cấp và chuỗi duyệt chi tiêu](chain-of-responsibility.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Khách gọi tới | Nơi gọi `chain.handle(amount)` |
| Handler | "Người nghe máy" | `Approver` |
| Concrete Handler | Nhân viên, trưởng nhóm, quản lý | `TeamLead`, `Manager`, `Director` |

## Sơ đồ

```mermaid
classDiagram
    class Approver {
        <<abstract>>
        -Approver next
        +set_next(Approver) Approver
        +handle(int) str
    }
    Approver <|-- TeamLead
    Approver <|-- Manager
    Approver <|-- Director
    Approver --> Approver : next
```

## Code

```python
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


chain = TeamLead()
chain.set_next(Manager()).set_next(Director())
```

Biến thể pipeline (middleware): mỗi handler xử lý xong vẫn gọi tiếp handler kế tiếp.

Code chạy được: [`approvals.py`](approvals.py)

## Unit test

Test các giá trị ngay tại ranh giới hạn mức, và trường hợp không ai xử lý được.

```python
@pytest.mark.parametrize(
    ("amount", "expected"),
    [
        (1_000_000, "Trưởng nhóm"),
        (1_000_001, "Trưởng phòng"),
        (10_000_000, "Trưởng phòng"),
        (50_000_000, "Giám đốc"),
        (50_000_001, "Từ chối"),
    ],
)
def test_handle_full_chain_routes_to_first_approver_within_limit(amount, expected):
    chain = TeamLead()
    chain.set_next(Manager()).set_next(Director())

    assert chain.handle(amount) == expected
```

Test đầy đủ: [`test_approvals.py`](../../../tests/chain_of_responsibility/test_approvals.py). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
python -m pytest tests/chain_of_responsibility
```
