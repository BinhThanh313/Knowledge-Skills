# SOLID

5 nguyên lý thiết kế hướng đối tượng do Robert C. Martin tổng hợp để code dễ mở rộng, dễ bảo trì, dễ test.

Mới học hoặc cần ôn nhanh: [on-thi.md](on-thi.md) (dịch từng từ, code ngắn, tự kiểm tra).

| Chữ | Tên | Ý chính |
| --- | --- | --- |
| S | Single Responsibility Principle (SRP) | Một class chỉ có một lý do để thay đổi |
| O | Open/Closed Principle (OCP) | Mở để mở rộng, đóng để sửa đổi |
| L | Liskov Substitution Principle (LSP) | Lớp con thay được lớp cha mà không làm sai chương trình |
| I | Interface Segregation Principle (ISP) | Nhiều interface nhỏ tốt hơn một interface lớn |
| D | Dependency Inversion Principle (DIP) | Phụ thuộc abstraction, không phụ thuộc class cụ thể |

## SRP
**Single Responsibility Principle**: một class chỉ nên có một lý do để thay đổi (phục vụ một nhóm yêu cầu). Dấu hiệu vi phạm: tên chung chung (`Manager`, `Utils`), mô tả cần chữ "và", vừa xử lý nghiệp vụ vừa lưu DB vừa gửi mail.

```python
# Trước: 3 lý do thay đổi
class Employee:
    def calculate_pay(self): ...
    def save_to_db(self): ...
    def report(self): ...


# Sau
class Employee:
    def calculate_pay(self): ...


class EmployeeRepo:
    def save(self, employee: Employee): ...


class EmployeeReport:
    def print(self, employee: Employee): ...
```

## OCP
**Open/Closed Principle**: thêm hành vi mới bằng cách viết code mới, không sửa code cũ đang ổn định. Dấu hiệu vi phạm: `if-elif`/`match` theo loại, thêm loại mới phải sửa hàm cũ.

```python
# Trước: thêm "momo" phải sửa PaymentProcessor
# Sau: chỉ thêm class mới
class PaymentMethod(ABC):
    @abstractmethod
    def pay(self, amount: int) -> None: ...


class CashPayment(PaymentMethod):
    def pay(self, amount: int) -> None:
        print(f"Trả {amount} tiền mặt")


class PaymentProcessor:
    def pay(self, method: PaymentMethod, amount: int) -> None:
        method.pay(amount)
```

## LSP
**Liskov Substitution Principle**: nếu `S` kế thừa `T`, thay `T` bằng `S` ở mọi nơi mà chương trình vẫn đúng. Dấu hiệu vi phạm: override ném `NotImplementedError`, siết chặt đầu vào/nới lỏng đầu ra, phải kiểm tra `if isinstance(x, SubClass)`. Kế thừa dựa trên hành vi, không chỉ quan hệ "là một" ngoài đời (`Penguin` không bay được dù là `Bird`).

```python
# Trước: Square kế thừa Rectangle, đặt width=5, height=4 → area() = 16 thay vì 20
# Sau: dùng interface chung
class Shape(ABC):
    @abstractmethod
    def area(self) -> int: ...


@dataclass(frozen=True)
class Rectangle(Shape):
    width: int
    height: int

    def area(self) -> int:
        return self.width * self.height


@dataclass(frozen=True)
class Square(Shape):
    side: int

    def area(self) -> int:
        return self.side * self.side
```

## ISP
**Interface Segregation Principle**: không ép client implement phương thức nó không dùng. Ví dụ `Worker` có `work()`, `eat()`, `sleep()` ép `Robot` ném `NotImplementedError`. Tách thành `Workable` và `Feedable`.

Trong Python (`collections.abc`): `Iterable` → `Collection` → `Sequence` → `MutableSequence`. Hàm chỉ duyệt thì nhận `Iterable`, chỉ đọc thì nhận `Sequence`.

## DIP
**Dependency Inversion Principle**: module cấp cao không phụ thuộc module cấp thấp; cả hai phụ thuộc abstraction. Abstraction không phụ thuộc chi tiết; chi tiết phụ thuộc abstraction.

```python
# Trước: OrderService tự tạo SqlOrderRepository()
# Sau
class OrderRepository(ABC):
    @abstractmethod
    def save(self, order: Order) -> None: ...


class OrderService:
    def __init__(self, repo: OrderRepository) -> None:
        self._repo = repo

    def place(self, order: Order) -> None:
        self._repo.save(order)
```

```mermaid
flowchart LR
    subgraph Trước
        A1[OrderService] --> B1[SqlOrderRepository]
    end
    subgraph Sau
        A2[OrderService] --> I[OrderRepository]
        B2[SqlOrderRepository] -.implements.-> I
    end
```

Lợi ích lớn nhất: dễ unit test (truyền `FakeOrderRepository` thay repo thật).

| Khái niệm | Nghĩa |
| --- | --- |
| DIP (Dependency Inversion) | Nguyên lý: phụ thuộc abstraction |
| DI (Dependency Injection) | Kỹ thuật: truyền dependency từ ngoài vào (`__init__`, thuộc tính, tham số của hàm) |
| IoC Container | Công cụ tự động tạo và tiêm dependency (thư viện `dependency-injector`, `Depends` của FastAPI) |

Dễ nhầm: DIP là nguyên lý, DI là kỹ thuật, IoC Container là công cụ.

## SOLID trong design pattern

| Nguyên lý | Pattern | Vì sao |
| --- | --- | --- |
| SRP | [Decorator](../03-design-patterns/design_patterns/decorator/) | Mỗi lớp bọc chỉ thêm một việc |
| OCP | [Strategy](../03-design-patterns/design_patterns/strategy/), [Factory Method](../03-design-patterns/design_patterns/factory_method/) | Thêm class mới, không sửa code đang chạy |
| LSP | [Template Method](../03-design-patterns/design_patterns/template_method/) | Lớp con nào cũng phải chạy đúng trong khung của lớp cha |
| ISP | [Adapter](../03-design-patterns/design_patterns/adapter/) | Client chỉ thấy interface nhỏ mà nó cần |
| DIP | [Strategy](../03-design-patterns/design_patterns/strategy/), [Observer](../03-design-patterns/design_patterns/observer/) | Bên dùng chỉ biết interface hoặc event, không biết class cụ thể |

Ngược lại, [Singleton](../03-design-patterns/design_patterns/singleton/) tự viết dễ vi phạm DIP: code gọi thẳng `AppConfig()` nên khó thay bằng bản giả khi test.

## Câu hỏi hay ra
1. Trình bày 5 nguyên lý SOLID kèm ví dụ.
   - Kẻ bảng tổng quan, mỗi chữ nêu định nghĩa 1 câu và ví dụ ngắn: Employee (S), Payment (O), Rectangle/Square (L), Worker/Robot (I), OrderService/Repository (D).
2. Vì sao Square kế thừa Rectangle vi phạm LSP?
   - Hàm `resize(rectangle)` đặt width=5, height=4 kỳ vọng area=20 nhưng Square trả 16 vì phá vỡ hợp đồng của lớp cha.
   - Sửa bằng interface `Shape` chung.
3. Phân biệt DIP, DI và IoC Container.
   - Nguyên lý (DIP) vs kỹ thuật truyền từ ngoài (DI) vs công cụ tự động đăng ký và tiêm (IoC Container).
4. SOLID hỗ trợ unit test thế nào?
   - SRP: class nhỏ, test gọn; OCP: thêm class mới, không sửa test cũ.
   - ISP: fake interface nhỏ dễ hơn; DIP: thay DB/email thật bằng fake/mock.
