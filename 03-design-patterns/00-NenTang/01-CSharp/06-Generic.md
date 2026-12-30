[← Mục lục Nền tảng](../README.md)

# 06 · Generic

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Generic | Viết code dùng được với nhiều kiểu dữ liệu |

## 1. Tại sao cần Generic?

Bạn đã dùng Generic suốt qua `List<string>`, `List<int>`, `Stack<IEdit>` — chữ `T` trong `<T>` chính là **kiểu dữ liệu giữ chỗ**. Nhờ Generic, bạn chỉ viết code **1 lần** nhưng dùng an toàn với mọi kiểu dữ liệu (không mất kiểm tra kiểu lúc biên dịch).

## 2. Viết class và method Generic đơn giản

```csharp
// Class Generic: chứa được mọi kiểu dữ liệu T
public class Box<T>
{
    public T Value { get; }

    public Box(T value)
    {
        Value = value;
    }
}

// Method Generic: hoán đổi 2 biến cùng kiểu T
static void Swap<T>(ref T a, ref T b)
{
    T temp = a;
    a = b;
    b = temp;
}

var intBox = new Box<int>(42);
var textBox = new Box<string>("Xin chào");

int x = 1, y = 2;
Swap(ref x, ref y); // x = 2, y = 1
```

## Liên hệ Design Pattern

- [09-Iterator/Example.cs](../../DesignPatterns/09-Iterator/Example.cs) — `NewestFirst()` trả về `IEnumerable<string>`, một interface generic dùng để duyệt từng phần tử bằng `foreach`.
- [06-Observer/Example.cs](../../DesignPatterns/06-Observer/Example.cs) — `Action<string>` là delegate generic (nhận tham số kiểu `string`, không trả giá trị).
- [07-Command/Exercise.cs](../../DesignPatterns/07-Command/Exercise.cs) — `Stack<IEdit>` lưu ngăn xếp các lệnh `IEdit`.

## Bài tập mini

Viết một class generic `Pair<T>` có 2 property chỉ đọc `First` và `Second` (nhận qua constructor), rồi tạo thử một `Pair<string>("An", "Bình")`.

<details>
<summary>Đáp án</summary>

```csharp
public class Pair<T>
{
    public T First { get; }
    public T Second { get; }

    public Pair(T first, T second)
    {
        First = first;
        Second = second;
    }
}

var pair = new Pair<string>("An", "Bình");
Console.WriteLine($"{pair.First} & {pair.Second}");
```

</details>
