[← Mục lục Nền tảng](../README.md)

# 05 · Exception (Xử lý ngoại lệ)

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Exception | Xử lý ngoại lệ |

## 1. Ném lỗi (`throw`) khi dữ liệu không hợp lệ

Thay vì để chương trình chạy sai âm thầm (ví dụ cân nặng `-5 kg`), ta chủ động **ném exception** sớm với thông báo rõ ràng. .NET 10 còn có các hàm tiện lợi như `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(...)`.

```csharp
static int GetShippingFee(int kg)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kg);
    return kg * 10_000;
}

static void CheckTitle(string title)
{
    if (string.IsNullOrWhiteSpace(title))
        throw new ArgumentException("Tiêu đề không được rỗng.", nameof(title));
}
```

## 2. Bắt lỗi (`try` / `catch` / `finally`)

Khi gọi đoạn code có thể ném lỗi, bọc trong `try / catch` để xử lý nhẹ nhàng thay vì làm sập ứng dụng. Khối `finally` luôn chạy dù có lỗi hay không.

```csharp
try
{
    int fee = GetShippingFee(0);
    Console.WriteLine(fee);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Dữ liệu sai: {ex.Message}");
}
finally
{
    Console.WriteLine("Kết thúc kiểm tra.");
}
```

## Liên hệ Design Pattern

- [01-Strategy/Example.cs](../../DesignPatterns/01-Strategy/Example.cs) — `NormalDelivery` và `FastDelivery` gọi `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kg);` ngay đầu hàm `GetPrice`.
- [04-Builder/Exercise.cs](../../DesignPatterns/04-Builder/Exercise.cs) — `BuildExam()` ném `InvalidOperationException` khi thiếu tên đề hoặc chưa đủ 2 câu hỏi.

## Bài tập mini

Viết hàm `Divide(int a, int b)` trả về `a / b`, nhưng ném `ArgumentException("Không chia được cho 0")` nếu `b == 0`. Gọi thử trong `try / catch`.

<details>
<summary>Đáp án</summary>

```csharp
static int Divide(int a, int b)
{
    if (b == 0)
        throw new ArgumentException("Không chia được cho 0", nameof(b));

    return a / b;
}

try
{
    Console.WriteLine(Divide(10, 0));
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
```

</details>
