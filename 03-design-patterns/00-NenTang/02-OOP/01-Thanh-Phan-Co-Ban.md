[← Mục lục Nền tảng](../README.md)

# 2.1 · Các thành phần cơ bản của OOP

Lấy ví dụ một chiếc ô tô:

| Kiến thức | Ý nghĩa | Ví dụ |
| --- | --- | --- |
| Class | Bản thiết kế | Ô tô |
| Object | Đối tượng cụ thể | Chiếc Toyota của bạn |
| Field | Biến lưu dữ liệu bên trong đối tượng | `_speed` |
| Property | Thuộc tính cho phép đọc hoặc ghi dữ liệu | `Speed` |
| Method | Hành vi | `Run()`, `Stop()` |
| Constructor | Hàm khởi tạo đối tượng | `Car()` |
| Access Modifier | Phạm vi truy cập | `public`, `private`, `protected` |

## 1. Gom tất cả vào ví dụ `class Car`

```csharp
// Class: bản thiết kế "Ô tô"
public class Car
{
    // Field: biến nội bộ lưu tốc độ (private: bên ngoài không sửa trực tiếp được)
    private int _speed;
    private readonly string _brand;

    // Property: chỉ mở cho bên ngoài ĐỌC tốc độ và hãng xe
    public int Speed => _speed;
    public string Brand => _brand;

    // Constructor: chạy lúc tạo object bằng từ khóa new
    public Car(string brand)
    {
        _brand = brand;
        _speed = 0;
    }

    // Method: hành vi công khai của ô tô
    public void Run(int speed)
    {
        if (speed <= 0)
            throw new ArgumentOutOfRangeException(nameof(speed));

        _speed = speed;
    }

    public void Stop() => _speed = 0;

    // protected: chỉ class này và class con kế thừa mới gọi được
    protected string Describe() => $"{_brand} đang chạy {_speed} km/h";
}

// Object: chiếc Toyota cụ thể tạo từ bản thiết kế Car
Car myToyota = new Car("Toyota");
myToyota.Run(60);
Console.WriteLine(myToyota.Speed); // 60
myToyota.Stop();
Console.WriteLine(myToyota.Speed); // 0
```

## 2. Ghi nhanh về 3 Access Modifier hay gặp

| Từ khóa | Ai truy cập được? |
| --- | --- |
| `public` | Mọi nơi (bên ngoài class gọi thoải mái) |
| `private` | Chỉ bên trong chính class đó |
| `protected` | Chính class đó **và các class con kế thừa** |

> **Mẹo `readonly`:** thêm `readonly` vào field khi bạn chỉ muốn gán giá trị đúng 1 lần (lúc khai báo hoặc trong constructor), giúp tránh vô tình gán đè sau này.

## 3. `partial class` (tách 1 class ra nhiều file)

`partial` cho phép **tách một `class` ra thành nhiều file** cùng namespace. Lúc biên dịch, C# tự ghép lại thành một class duy nhất — trong bài 04, `QuizBuilder` được tách ra giữa `Example.cs` (code mẫu) và `Exercise.cs` (hàm `BuildExam`).

```csharp
// Trong Example.cs
public partial class QuizBuilder { /* field title, questions, AddQuestion, Build */ }

// Trong Exercise.cs — dùng trực tiếp title và questions của file kia
public partial class QuizBuilder
{
    public Quiz BuildExam() { ... }
}
```

## Liên hệ Design Pattern

- [03-Decorator/Exercise.cs](../../DesignPatterns/03-Decorator/Exercise.cs) — `WithIceCream` lưu `private readonly IDrink drink;`, gán trong constructor `public WithIceCream(IDrink drink)` bằng `this.drink = drink;`.
- [08-Composite/Exercise.cs](../../DesignPatterns/08-Composite/Exercise.cs) — `Practice` giữ 2 field `private readonly int rounds` và `minutesPerRound`, kiểm tra hợp lệ trong constructor.
- [06-Observer/Exercise.cs](../../DesignPatterns/06-Observer/Exercise.cs) — `LessonInbox` dùng property chỉ đọc `public IReadOnlyList<string> Messages => messages;`.
- [04-Builder/Example.cs](../../DesignPatterns/04-Builder/Example.cs) và [04-Builder/Exercise.cs](../../DesignPatterns/04-Builder/Exercise.cs) — `partial class QuizBuilder`.

## Bài tập mini

Tạo class `Lamp` có field `private bool _isOn;`, property `public bool IsOn => _isOn;`, và 2 method `TurnOn()`, `TurnOff()`. Tạo 1 object `Lamp` rồi bật và in trạng thái `IsOn`.

<details>
<summary>Đáp án</summary>

```csharp
public class Lamp
{
    private bool _isOn;

    public bool IsOn => _isOn;

    public void TurnOn() => _isOn = true;
    public void TurnOff() => _isOn = false;
}

var lamp = new Lamp();
lamp.TurnOn();
Console.WriteLine(lamp.IsOn); // True
```

</details>
