# 02 · SOLID

> Cheatsheet ôn thi tự luận. Mỗi nguyên lý: **Định nghĩa → Dấu hiệu vi phạm → Code trước/sau → Liên hệ pattern.**

## Tổng quan

SOLID là 5 nguyên lý thiết kế hướng đối tượng do Robert C. Martin tổng hợp. Mục tiêu: code **dễ mở rộng, dễ bảo trì, dễ test**, giảm việc sửa một chỗ làm hỏng chỗ khác.

| Chữ | Tên đầy đủ | Một câu để nhớ |
|-----|-----------|----------------|
| **S** | Single Responsibility Principle | Một class chỉ có **một lý do để thay đổi** |
| **O** | Open/Closed Principle | **Mở** để mở rộng, **đóng** để sửa đổi |
| **L** | Liskov Substitution Principle | Lớp con **thay thế được** lớp cha mà không làm sai chương trình |
| **I** | Interface Segregation Principle | Nhiều interface **nhỏ, chuyên biệt** tốt hơn một interface lớn |
| **D** | Dependency Inversion Principle | Phụ thuộc vào **abstraction**, không vào class cụ thể |

---

## S: Single Responsibility Principle (SRP)

**Định nghĩa:** Một class chỉ nên có **một lý do để thay đổi**, tức là chỉ chịu trách nhiệm cho một phần chức năng (hay chỉ phục vụ một "nhóm người yêu cầu").

**Dấu hiệu vi phạm:** Tên class chung chung (`Manager`, `Helper`, `Utils`); class vừa xử lý nghiệp vụ, vừa truy cập DB, vừa gửi email; mô tả class cần chữ "và".

```csharp
// ❌ Vi phạm: 3 lý do để thay đổi (nghiệp vụ tính lương, cách lưu DB, định dạng báo cáo)
public class Employee
{
    public decimal CalculatePay() { ... }
    public void SaveToDatabase() { ... }
    public string GenerateReport() { ... }
}

// ✅ Tách theo trách nhiệm
public class Employee              { public decimal CalculatePay() { ... } }
public class EmployeeRepository    { public void Save(Employee e) { ... } }
public class EmployeeReportPrinter { public string Print(Employee e) { ... } }
```

**Lợi ích:** Sửa cách lưu DB không ảnh hưởng tới tính lương; mỗi class nhỏ, dễ test riêng.
**Lưu ý:** Không tách quá vụn (mỗi hàm một class). "Một trách nhiệm" là một *lý do thay đổi*, không phải một *hàm*.

---

## O: Open/Closed Principle (OCP)

**Định nghĩa:** Module nên **mở để mở rộng** (thêm hành vi mới) nhưng **đóng để sửa đổi** (không phải sửa code đã chạy ổn định).

**Dấu hiệu vi phạm:** `switch`/`if-else` theo loại, mỗi lần thêm loại mới phải sửa lại hàm cũ.

```csharp
// ❌ Vi phạm: thêm phương thức thanh toán mới phải sửa class này
public class PaymentProcessor
{
    public void Pay(string method, decimal amount)
    {
        if (method == "cash") { ... }
        else if (method == "card") { ... }
        else if (method == "momo") { ... }   // lại sửa
    }
}

// ✅ Mở rộng bằng cách thêm class mới, không sửa code cũ
public interface IPaymentMethod { void Pay(decimal amount); }

public class CashPayment : IPaymentMethod { public void Pay(decimal amount) { ... } }
public class CardPayment : IPaymentMethod { public void Pay(decimal amount) { ... } }
public class MomoPayment : IPaymentMethod { public void Pay(decimal amount) { ... } } // chỉ thêm

public class PaymentProcessor
{
    public void Pay(IPaymentMethod method, decimal amount) => method.Pay(amount);
}
```

**Liên hệ pattern:** Strategy, Decorator, Template Method, Observer đều là cách hiện thực OCP.

---

## L: Liskov Substitution Principle (LSP)

**Định nghĩa:** Nếu `S` là lớp con của `T`, thì mọi chỗ dùng `T` đều có thể thay bằng `S` **mà chương trình vẫn đúng**. Lớp con không được phá vỡ "hợp đồng" (hành vi mong đợi) của lớp cha.

**Dấu hiệu vi phạm:**
- Lớp con override rồi ném `NotImplementedException` / `NotSupportedException`.
- Lớp con làm yếu kết quả hoặc đòi hỏi đầu vào chặt hơn lớp cha.
- Code phải kiểm tra `if (x is SubClass)` để xử lý riêng.

**Ví dụ kinh điển: Hình chữ nhật và Hình vuông**

```csharp
// ❌ Vi phạm
public class Rectangle
{
    public virtual int Width  { get; set; }
    public virtual int Height { get; set; }
    public int Area() => Width * Height;
}

public class Square : Rectangle
{
    public override int Width  { set { base.Width = base.Height = value; } }
    public override int Height { set { base.Width = base.Height = value; } }
}

void Resize(Rectangle r)
{
    r.Width = 5;
    r.Height = 4;
    Debug.Assert(r.Area() == 20);   // Square cho ra 16 → sai!
}
```

```csharp
// ✅ Không ép quan hệ kế thừa sai; dùng abstraction chung
public interface IShape { int Area(); }
public record Rectangle(int Width, int Height) : IShape { public int Area() => Width * Height; }
public record Square(int Side) : IShape            { public int Area() => Side * Side; }
```

**Ví dụ khác:** `Bird` có `Fly()`, `Penguin : Bird` không bay được → tách `IFlyable` riêng.
**Ý chính:** Kế thừa phải dựa trên **hành vi**, không chỉ "là một" theo nghĩa đời thường.

---

## I: Interface Segregation Principle (ISP)

**Định nghĩa:** Client không nên bị buộc phụ thuộc vào những phương thức nó **không dùng**. Chia interface lớn thành nhiều interface nhỏ, chuyên biệt.

```csharp
// ❌ Interface "béo": robot bị buộc implement Eat()
public interface IWorker
{
    void Work();
    void Eat();
    void Sleep();
}

public class Robot : IWorker
{
    public void Work()  { ... }
    public void Eat()   => throw new NotSupportedException(); // dấu hiệu vi phạm (và cả LSP)
    public void Sleep() => throw new NotSupportedException();
}

// ✅ Tách nhỏ
public interface IWorkable { void Work(); }
public interface IFeedable { void Eat(); }

public class Human : IWorkable, IFeedable { ... }
public class Robot : IWorkable            { ... }
```

**Trong .NET:** `IEnumerable<T>` (chỉ đọc tuần tự) → `ICollection<T>` (thêm/xóa) → `IList<T>` (truy cập theo chỉ số). Cũng có `IReadOnlyList<T>` cho client chỉ cần đọc.

---

## D: Dependency Inversion Principle (DIP)

**Định nghĩa:**
1. Module cấp cao **không phụ thuộc** module cấp thấp; cả hai phụ thuộc vào **abstraction**.
2. Abstraction không phụ thuộc chi tiết; chi tiết phụ thuộc abstraction.

```csharp
// ❌ Vi phạm: OrderService tự tạo và phụ thuộc trực tiếp vào SqlOrderRepository
public class OrderService
{
    private readonly SqlOrderRepository _repo = new SqlOrderRepository();
    public void Place(Order o) => _repo.Save(o);
}

// ✅ Phụ thuộc interface, nhận qua constructor (Dependency Injection)
public interface IOrderRepository { void Save(Order order); }

public class SqlOrderRepository : IOrderRepository { public void Save(Order order) { ... } }

public class OrderService(IOrderRepository repo)
{
    public void Place(Order o) => repo.Save(o);
}

// Đăng ký trong ASP.NET Core
builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();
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

**Lợi ích lớn nhất: dễ unit test.** Thay repository thật bằng bản giả:

```csharp
[Fact]
public void Place_SavesOrder()
{
    var fakeRepo = new FakeOrderRepository();          // Arrange
    var service = new OrderService(fakeRepo);

    service.Place(new Order(Id: 1));                   // Act

    Assert.Single(fakeRepo.SavedOrders);               // Assert
}
```

**Phân biệt 3 khái niệm hay bị hỏi:**

| Khái niệm | Là gì |
|-----------|-------|
| **Dependency Inversion** (DIP) | *Nguyên lý thiết kế*: phụ thuộc vào abstraction |
| **Dependency Injection** (DI) | *Kỹ thuật*: truyền dependency từ bên ngoài vào (qua constructor, property, method) |
| **IoC Container** | *Công cụ* tự động tạo và tiêm dependency (`IServiceCollection` trong .NET) |

---

## Liên hệ SOLID với các phần khác

| Nguyên lý | Liên hệ |
|-----------|---------|
| SRP | Clean Code (hàm/class làm một việc); tách layer trong kiến trúc |
| OCP | Strategy, Decorator, Observer, Template Method |
| LSP | Thiết kế kế thừa đúng; Template Method |
| ISP | Thiết kế interface của Repository, API |
| DIP | Clean Architecture (dependency rule), DI trong ASP.NET Core |

---

## Câu hỏi tự luận thường gặp

<details><summary><b>Câu 1.</b> Trình bày 5 nguyên lý SOLID, mỗi nguyên lý cho một ví dụ.</summary>

Kẻ bảng tổng quan, rồi mỗi nguyên lý: định nghĩa 1 câu + code vi phạm ngắn + code sửa ngắn. Ưu tiên ví dụ dễ vẽ: Employee (S), Payment (O), Rectangle/Square (L), Worker/Robot (I), OrderService/Repository (D).
</details>

<details><summary><b>Câu 2.</b> Vì sao Square kế thừa Rectangle vi phạm LSP?</summary>

Viết hàm `Resize` đặt Width=5, Height=4 mong đợi Area=20; Square cho 16. Lớp con phá vỡ hợp đồng của lớp cha. Cách sửa: dùng interface `IShape` chung.
</details>

<details><summary><b>Câu 3.</b> Phân biệt Dependency Inversion, Dependency Injection, IoC Container.</summary>

Bảng ở mục D. Nhấn mạnh: DIP là *nguyên lý*, DI là *kỹ thuật* hiện thực nó, IoC container là *công cụ*.
</details>

<details><summary><b>Câu 4.</b> SOLID giúp gì cho unit test?</summary>

- SRP: class nhỏ → test nhỏ, tập trung.
- DIP: thay dependency thật (DB, email) bằng fake/mock → test nhanh, độc lập.
- ISP: mock interface nhỏ dễ hơn interface lớn.
- OCP: thêm tính năng bằng class mới → test cũ không phải sửa.
</details>

<details><summary><b>Câu 5.</b> Cho đoạn code, chỉ ra nguyên lý SOLID bị vi phạm và sửa lại.</summary>

Cách làm: (1) gọi tên nguyên lý bị vi phạm, (2) giải thích hậu quả (sửa chỗ này ảnh hưởng chỗ kia, khó test…), (3) vẽ sơ đồ class sau khi sửa, (4) viết code sửa.
</details>

---

## Bài luyện viết tay

1. Đoạn code sau vi phạm những nguyên lý nào? Viết lại.

   ```csharp
   public class ReportService
   {
       public void Export(string type, List<Sale> sales)
       {
           var conn = new SqlConnection("...");
           // ... đọc thêm dữ liệu từ DB
           if (type == "pdf")   { /* xuất PDF */ }
           if (type == "excel") { /* xuất Excel */ }
           new SmtpClient().Send("boss@company.com", "Report", "...");
       }
   }
   ```

   <details><summary>Gợi ý</summary>

   SRP (đọc DB + xuất file + gửi mail), OCP (`if type`), DIP (`new SqlConnection`, `new SmtpClient`). Tách `ISalesRepository`, `IReportExporter` (Pdf/Excel), `INotifier`; `ReportService` nhận qua constructor.
   </details>

2. Vẽ sơ đồ class trước/sau cho bài 1.
3. Viết 1 unit test cho `ReportService` sau khi sửa, dùng fake cho các interface.

Tiếp theo: [03 · Design Patterns](../03-design-patterns/)
