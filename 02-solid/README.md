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

```csharp
// Trước: 3 lý do thay đổi
class Employee { void CalculatePay() {} void SaveToDb() {} string Report() => ""; }
// Sau
class Employee { void CalculatePay() {} }
class EmployeeRepo { void Save(Employee e) {} }
class EmployeeReport { string Print(Employee e) => ""; }
```

## OCP
**Open/Closed Principle**: thêm hành vi mới bằng cách viết code mới, không sửa code cũ đang ổn định. Dấu hiệu vi phạm: `if-else`/`switch` theo loại, thêm loại mới phải sửa hàm cũ.

```csharp
// Trước: thêm "momo" phải sửa PaymentProcessor
// Sau: chỉ thêm class mới
interface IPaymentMethod { void Pay(decimal amount); }
class CashPayment : IPaymentMethod { public void Pay(decimal amount) { } }
class PaymentProcessor { public void Pay(IPaymentMethod m, decimal a) => m.Pay(a); }
```

## LSP
**Liskov Substitution Principle**: nếu `S` kế thừa `T`, thay `T` bằng `S` ở mọi nơi mà chương trình vẫn đúng. Dấu hiệu vi phạm: override ném `NotImplementedException`, siết chặt đầu vào/nới lỏng đầu ra, phải kiểm tra `if (x is SubClass)`. Kế thừa dựa trên hành vi, không chỉ quan hệ "là một" ngoài đời (`Penguin` không bay được dù là `Bird`).

```csharp
// Trước: Square kế thừa Rectangle, đặt Width=5, Height=4 → Area() = 16 thay vì 20
// Sau: dùng interface chung
interface IShape { int Area(); }
record Rectangle(int Width, int Height) : IShape { public int Area() => Width * Height; }
record Square(int Side) : IShape { public int Area() => Side * Side; }
```

## ISP
**Interface Segregation Principle**: không ép client implement phương thức nó không dùng. Ví dụ `IWorker` có `Work()`, `Eat()`, `Sleep()` ép `Robot` ném `NotSupportedException`. Tách thành `IWorkable` và `IFeedable`.

Trong .NET: `IEnumerable<T>` → `ICollection<T>` → `IList<T>`, và `IReadOnlyList<T>` cho nơi chỉ đọc.

## DIP
**Dependency Inversion Principle**: module cấp cao không phụ thuộc module cấp thấp; cả hai phụ thuộc abstraction. Abstraction không phụ thuộc chi tiết; chi tiết phụ thuộc abstraction.

```csharp
// Trước: OrderService tự new SqlOrderRepository()
// Sau
interface IOrderRepository { void Save(Order order); }
class OrderService(IOrderRepository repo) { public void Place(Order o) => repo.Save(o); }
```

```mermaid
flowchart LR
    subgraph Trước
        A1[OrderService] --> B1[SqlOrderRepository]
    end
    subgraph Sau
        A2[OrderService] --> I[IOrderRepository]
        B2[SqlOrderRepository] -.implements.-> I
    end
```

Lợi ích lớn nhất: dễ unit test (truyền `FakeOrderRepository` thay repo thật).

| Khái niệm | Nghĩa |
| --- | --- |
| DIP (Dependency Inversion) | Nguyên lý: phụ thuộc abstraction |
| DI (Dependency Injection) | Kỹ thuật: truyền dependency từ ngoài vào (constructor, property, method) |
| IoC Container | Công cụ tự động tạo và tiêm dependency (`IServiceCollection`) |

Dễ nhầm: DIP là nguyên lý, DI là kỹ thuật, IoC Container là công cụ.

## SOLID trong design pattern

| Nguyên lý | Pattern | Vì sao |
| --- | --- | --- |
| SRP | [Decorator](../03-design-patterns/decorator/) | Mỗi lớp bọc chỉ thêm một việc |
| OCP | [Strategy](../03-design-patterns/strategy/), [Factory Method](../03-design-patterns/factory-method/) | Thêm class mới, không sửa code đang chạy |
| LSP | [Template Method](../03-design-patterns/template-method/) | Lớp con nào cũng phải chạy đúng trong khung của lớp cha |
| ISP | [Adapter](../03-design-patterns/adapter/) | Client chỉ thấy interface nhỏ mà nó cần |
| DIP | [Strategy](../03-design-patterns/strategy/), [Observer](../03-design-patterns/observer/) | Bên dùng chỉ biết interface hoặc event, không biết class cụ thể |

Ngược lại, [Singleton](../03-design-patterns/singleton/) tự viết dễ vi phạm DIP: code gọi thẳng `Instance` nên khó thay bằng bản giả khi test.

## Câu hỏi hay ra
1. Trình bày 5 nguyên lý SOLID kèm ví dụ.
   - Kẻ bảng tổng quan, mỗi chữ nêu định nghĩa 1 câu và ví dụ ngắn: Employee (S), Payment (O), Rectangle/Square (L), Worker/Robot (I), OrderService/Repository (D).
2. Vì sao Square kế thừa Rectangle vi phạm LSP?
   - Hàm `Resize(Rectangle r)` đặt Width=5, Height=4 kỳ vọng Area=20 nhưng Square trả 16 vì phá vỡ hợp đồng của lớp cha.
   - Sửa bằng interface `IShape` chung.
3. Phân biệt DIP, DI và IoC Container.
   - Nguyên lý (DIP) vs kỹ thuật truyền từ ngoài (DI) vs công cụ tự động đăng ký và tiêm (IoC Container).
4. SOLID hỗ trợ unit test thế nào?
   - SRP: class nhỏ, test gọn; OCP: thêm class mới, không sửa test cũ.
   - ISP: fake interface nhỏ dễ hơn; DIP: thay DB/email thật bằng fake/mock.
