# Ôn thi SOLID

Bản dễ hiểu của [README](README.md): dịch từ trước, code ngắn, rồi đọc thành lời.

**SOLID là gì?**

> SOLID là 5 nguyên lý giúp code hướng đối tượng dễ sửa, dễ mở rộng và dễ kiểm tra.

| Chữ | Nghĩa | Câu để nhớ |
| --- | --- | --- |
| S - Single Responsibility | Một trách nhiệm | Mỗi class lo **một việc** |
| O - Open/Closed | Mở và đóng | **Thêm** class mới, không **sửa** class cũ |
| L - Liskov Substitution | Thay thế được | Con **thay được** cha mà không sai |
| I - Interface Segregation | Tách interface | Không bắt làm việc **không cần** |
| D - Dependency Inversion | Đảo ngược phụ thuộc | Dựa vào **interface**, không dựa vào class cụ thể |

## S - Mỗi class một việc

**Đời thường:** trong quán ăn, đầu bếp nấu, thu ngân tính tiền. Đổi cách tính tiền thì đầu bếp không phải học lại.

| Trong code | Nghĩa |
| --- | --- |
| `Employee` | nhân viên |
| `CalculatePay` | tính lương |
| `EmployeeRepo` | nơi lưu nhân viên |
| `Save` | lưu |

```csharp
// Sai: một class vừa tính lương, vừa lưu
class Employee
{
    public int CalculatePay() => 100;
    public void Save() { }
}
```

```csharp
// Đúng: tách ra, mỗi class một việc
class Employee
{
    public int CalculatePay() => 100;
}

class EmployeeRepo
{
    public void Save(Employee e) { }
}
```

**Đọc thành lời:** nhân viên chỉ biết tính lương. Muốn lưu thì nhờ `EmployeeRepo`.

**Dấu hiệu sai:** tả class phải dùng chữ "và", ví dụ "tính lương **và** lưu".

## O - Thêm mới, không sửa cũ

**Đời thường:** ổ cắm điện. Mua thêm quạt thì cắm vào, không phải đục tường.

| Trong code | Nghĩa |
| --- | --- |
| `IPayment` | bản yêu cầu cho mọi cách trả tiền |
| `Pay` | trả tiền |
| `Cash` | tiền mặt |
| `Shop` | cửa hàng |

```csharp
// Sai: thêm cách trả tiền mới là phải sửa hàm này
class Shop
{
    public string Pay(string type)
    {
        if (type == "cash") return "Cash";
        if (type == "momo") return "Momo";
        return "Error";
    }
}
```

```csharp
// Đúng: thêm cách mới thì chỉ viết thêm class
interface IPayment
{
    string Pay();
}

class Cash : IPayment
{
    public string Pay() => "Cash";
}

class Momo : IPayment
{
    public string Pay() => "Momo";
}

class Shop
{
    public string Pay(IPayment p) => p.Pay();
}
```

**Đọc thành lời:** cửa hàng nhận bất kỳ cách trả tiền nào, miễn là trả được. Có thêm cách mới thì cửa hàng không đổi.

**Dấu hiệu sai:** `if` hoặc `switch` theo loại, cứ thêm loại là phải sửa.

## L - Con thay được cha

**Đời thường:** thuê xe có tài xế. Đổi tài xế khác thì xe vẫn phải chạy đúng.

| Trong code | Nghĩa |
| --- | --- |
| `Rectangle` | hình chữ nhật |
| `Square` | hình vuông |
| `Width`, `Height` | chiều rộng, chiều cao |
| `Area` | diện tích |
| `virtual` | cho phép class con viết lại |

```csharp
// Sai: hình vuông kế thừa hình chữ nhật
class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area() => Width * Height;
}

class Square : Rectangle
{
    public override int Width
    {
        set { base.Width = value; base.Height = value; }
    }
    public override int Height
    {
        set { base.Width = value; base.Height = value; }
    }
}
```

**Đọc thành lời:** hình vuông đặt cạnh này thì cạnh kia đổi theo. Đặt rộng 5, cao 4, ta chờ 5 x 4 = **20**. Nhưng hình vuông thành 4 x 4 = **16**. Con thay cha mà ra kết quả sai.

```csharp
// Đúng: hai hình ngang hàng, cùng biết tính diện tích
interface IShape
{
    int Area();
}

class Rectangle : IShape
{
    public int Width;
    public int Height;
    public int Area() => Width * Height;
}

class Square : IShape
{
    public int Side;
    public int Area() => Side * Side;
}
```

`IShape` là "hình", `Side` là "cạnh".

**Dấu hiệu sai:** class con ném lỗi `NotImplementedException` vì không làm được việc của cha.

## I - Không bắt làm việc không cần

**Đời thường:** robot không ăn cơm, đừng bắt robot ký giấy đăng ký suất ăn.

| Trong code | Nghĩa |
| --- | --- |
| `IWorkable` | làm việc được |
| `IFeedable` | ăn được |
| `Human` | con người |

```csharp
// Sai: robot bị bắt phải có hàm Eat
interface IWorker
{
    void Work();
    void Eat();
}
```

```csharp
// Đúng: tách nhỏ, ai cần gì thì nhận cái đó
interface IWorkable
{
    void Work();
}

interface IFeedable
{
    void Eat();
}

class Human : IWorkable, IFeedable
{
    public void Work() { }
    public void Eat() { }
}

class Robot : IWorkable
{
    public void Work() { }
}
```

**Đọc thành lời:** người vừa làm vừa ăn nên nhận cả hai. Robot chỉ làm nên chỉ nhận một.

**Dấu hiệu sai:** có hàm phải để trống hoặc ném lỗi vì không dùng tới.

## D - Dựa vào interface

**Đời thường:** đèn dùng ổ cắm chung, không hàn thẳng vào nhà máy điện. Đổi nguồn điện thì đèn vẫn sáng.

| Trong code | Nghĩa |
| --- | --- |
| `IOrderRepo` | bản yêu cầu cho nơi lưu đơn hàng |
| `SqlOrderRepo` | nơi lưu thật, trong cơ sở dữ liệu |
| `FakeOrderRepo` | nơi lưu giả, dùng để kiểm tra |
| `OrderService` | nơi xử lý đơn hàng |
| `Place` | đặt hàng |

```csharp
// Sai: tự new, dính chặt vào SQL
class OrderService
{
    private SqlOrderRepo repo = new SqlOrderRepo();
}
```

```csharp
// Đúng: nhận từ bên ngoài, qua interface
interface IOrderRepo
{
    void Save(string order);
}

class OrderService
{
    private IOrderRepo repo;

    public OrderService(IOrderRepo r) { repo = r; }

    public void Place(string order) => repo.Save(order);
}
```

**Đọc thành lời:** nơi xử lý đơn hàng chỉ cần một chỗ lưu được. Chỗ đó là thật hay giả thì người bên ngoài đưa vào.

Nhờ vậy mà kiểm tra được, không cần cơ sở dữ liệu thật:

```csharp
class FakeOrderRepo : IOrderRepo
{
    public string Saved;
    public void Save(string order) { Saved = order; }
}

// Kiểm tra
var fake = new FakeOrderRepo();
new OrderService(fake).Place("A1");
Assert.Equal("A1", fake.Saved);
```

**Ba từ dễ nhầm:**

| Từ | Là gì |
| --- | --- |
| DIP | **Nguyên lý**: dựa vào interface |
| DI | **Cách làm**: đưa đối tượng từ ngoài vào, thường qua hàm tạo |
| IoC Container | **Công cụ**: tự tạo và tự đưa vào giúp ta |

## Tự kiểm tra

Đoán xem đoạn mô tả vi phạm chữ nào, rồi mới mở đáp án.

1. Class `User` vừa kiểm tra mật khẩu, vừa gửi email, vừa ghi file.
   <details><summary>Đáp án</summary>S: một class ôm ba việc.</details>
2. Chim cánh cụt kế thừa `Bird`, gọi `Fly()` thì báo lỗi.
   <details><summary>Đáp án</summary>L: con không thay được cha.</details>
3. Thêm loại giảm giá mới là phải thêm một `if` vào hàm tính tiền.
   <details><summary>Đáp án</summary>O: phải sửa code cũ. Dùng Strategy để sửa.</details>
4. Máy in thường phải viết hàm `Scan()` và `Fax()` để trống.
   <details><summary>Đáp án</summary>I: interface quá lớn.</details>
5. Trong `ReportService` có dòng `new SqlConnection(...)`, nên không kiểm tra được nếu thiếu cơ sở dữ liệu.
   <details><summary>Đáp án</summary>D: dính chặt vào class cụ thể.</details>

Học tiếp: [Ôn thi 10 design pattern](../03-design-patterns/on-thi.md).
