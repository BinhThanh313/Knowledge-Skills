[← Mục lục Nền tảng](../README.md)

# 2.2 · Bốn tính chất của OOP

| Tính chất | Hiểu đơn giản | Ví dụ | Pattern dùng nhiều |
| --- | --- | --- | --- |
| Encapsulation – Đóng gói | Bảo vệ dữ liệu bên trong | Chỉ thay đổi số dư thông qua nạp, rút tiền | Builder, Command, Observer |
| Inheritance – Kế thừa | Lớp con nhận đặc điểm từ lớp cha | Chó, mèo đều là động vật | Factory Method, Template Method |
| Polymorphism – Đa hình | Cùng một hành động, nhiều cách thực hiện | Chó sủa, mèo kêu | Hầu hết cả 10 pattern |
| Abstraction – Trừu tượng | Chỉ thể hiện những gì cần thiết, ẩn chi tiết thực hiện | Lái xe mà không cần biết động cơ hoạt động thế nào | Strategy, Adapter |

## 1. Encapsulation – Đóng gói

Đánh dấu field dữ liệu là `private`, chỉ cho phép thay đổi thông qua các method có kiểm tra hợp lệ — tránh bị sửa bậy từ bên ngoài (ví dụ gán số dư âm trực tiếp).

```csharp
public class BankAccount
{
    private int _balance;

    public int Balance => _balance;

    public void Deposit(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _balance += amount;
    }

    public void Withdraw(int amount)
    {
        if (amount <= 0 || amount > _balance)
            throw new InvalidOperationException("Số dư không đủ.");

        _balance -= amount;
    }
}
```

## 2. Inheritance – Kế thừa & 3. Polymorphism – Đa hình

Kế thừa giúp lớp con (`Dog`, `Cat`) dùng lại điểm chung của lớp cha (`Animal`). Đa hình giúp **cùng một biến kiểu cha `Animal`**, lúc chạy sẽ tự gọi đúng hàm `MakeSound()` của `Dog` hoặc `Cat` — nhờ đó **bỏ được `if/else`**.

```csharp
public class Animal
{
    public string Name { get; }

    public Animal(string name) => Name = name;

    public virtual string MakeSound() => "...";
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override string MakeSound() => $"{Name}: Gâu gâu";
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override string MakeSound() => $"{Name}: Meo meo";
}

// Đa hình: danh sách cùng kiểu Animal nhưng mỗi con kêu khác nhau
List<Animal> pets = new() { new Dog("Milo"), new Cat("Mimi") };
foreach (Animal pet in pets)
    Console.WriteLine(pet.MakeSound());
```

### Đa hình giúp bỏ `if/else` như thế nào?

**Trước** — mỗi lần thêm kiểu giao hàng mới phải sửa `if/else` trong `Order`:

```csharp
public int GetDeliveryPrice(int kg, string type)
{
    if (type == "normal") return kg * 10_000;
    if (type == "fast") return kg * 15_000;
    // thêm giao hỏa tốc? lại phải mở file Order ra sửa!
    throw new ArgumentException("Loại giao không hợp lệ");
}
```

**Sau** — nhờ đa hình với `IDelivery`, `Order` chỉ còn đúng 1 dòng:

```csharp
public class Order
{
    public int GetDeliveryPrice(int kg, IDelivery delivery)
    {
        return delivery.GetPrice(kg);
    }
}
```

Khi thêm `ExpressDelivery : IDelivery`, bạn **không phải đụng vào một dòng nào** trong `Order`.

## 4. Abstraction – Trừu tượng

Người gọi chỉ cần nhìn thấy **hành vi cần thiết** (`Drive()`), còn toàn bộ chi tiết bên trong (bơm xăng, đánh lửa động cơ) được giấu đi.

```csharp
public class Car
{
    public void Drive()
    {
        StartEngine();
        Console.WriteLine("Xe bắt đầu lăn bánh.");
    }

    private void StartEngine() => Console.WriteLine("Động cơ đã khởi động.");
}

// Người lái chỉ gọi Drive(), không cần biết StartEngine() chạy thế nào
var car = new Car();
car.Drive();
```

## Liên hệ Design Pattern

- [01-Strategy/Example.cs](../../DesignPatterns/01-Strategy/Example.cs) — `Order.GetDeliveryPrice(int kg, IDelivery delivery)` bỏ hoàn toàn `if/else` nhờ đa hình + trừu tượng hóa `IDelivery`.
- [05-FactoryMethod/Example.cs](../../DesignPatterns/05-FactoryMethod/Example.cs) — `EmailNotice : SchoolNotice` dùng kế thừa để tái sử dụng `Send(message)`.
- [06-Observer/Exercise.cs](../../DesignPatterns/06-Observer/Exercise.cs) — `LessonInbox` đóng gói `messages` và `isFollowing` ở `private`.

## Bài tập mini

Tạo `abstract class Shape` có `public abstract double Area();` rồi viết 2 class con `Square(double side)` và `Rectangle(double width, double height)`. Dùng 1 `List<Shape>` để in diện tích cả 2 hình bằng `foreach`.

<details>
<summary>Đáp án</summary>

```csharp
public abstract class Shape
{
    public abstract double Area();
}

public class Square : Shape
{
    private readonly double _side;
    public Square(double side) => _side = side;
    public override double Area() => _side * _side;
}

public class Rectangle : Shape
{
    private readonly double _width;
    private readonly double _height;

    public Rectangle(double width, double height)
    {
        _width = width;
        _height = height;
    }

    public override double Area() => _width * _height;
}

List<Shape> shapes = new() { new Square(4), new Rectangle(3, 5) };
foreach (Shape s in shapes)
    Console.WriteLine(s.Area()); // 16, 15
```

</details>
