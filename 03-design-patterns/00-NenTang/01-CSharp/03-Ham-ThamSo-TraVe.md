[← Mục lục Nền tảng](../README.md)

# 03 · Hàm, tham số và giá trị trả về

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Method | Hàm thực hiện một công việc |
| Parameter | Dữ liệu đầu vào của hàm |
| Return | Kết quả trả về của hàm |

## 1. Method, Parameter và Return

Một **method (hàm)** gói một công việc nhỏ thành khối có tên để gọi lại nhiều lần. **Parameter (tham số)** là dữ liệu bạn truyền vào trong `(...)`, còn **return** trả kết quả ra ngoài (nếu hàm không trả gì thì ghi `void`).

```csharp
// Method: Add | Parameter: a, b | Kiểu trả về: int
static int Add(int a, int b)
{
    return a + b;
}

// void: thực hiện hành động, không trả giá trị
static void SayHello(string name)
{
    Console.WriteLine($"Chào {name}");
}

int sum = Add(3, 4); // sum = 7
SayHello("An");
```

## 2. Cú pháp viết gọn `=>`

Khi thân hàm chỉ có đúng **1 biểu thức**, C# cho phép viết gọn bằng `=>`. Hai cách dưới đây giống hệt nhau — đừng nhầm `=>` với phép gán biến:

```csharp
// Cách đầy đủ
public string Print(string code)
{
    return $"Cinema / '{code}'";
}

// Cách viết gọn (expression-bodied method)
public string Print(string code) => $"Cinema / '{code}'";
```

Trong đó `Print` là **tên hàm**, `code` là **biến tham số**, còn `string` trước `Print` là **kiểu trả về**.

## Liên hệ Design Pattern

- [05-FactoryMethod/Example.cs](../../DesignPatterns/05-FactoryMethod/Example.cs) — `Send(string message)` trả `string` thay vì `void` để dễ ghép tiền tố và viết unit test (`Assert.Equal(...)`).
- [01-Strategy/Example.cs](../../DesignPatterns/01-Strategy/Example.cs) — `GetDeliveryPrice(int kg, IDelivery delivery)` nhận cả đối tượng `IDelivery` làm tham số.

## Bài tập mini

Viết một hàm `DoubleValue(int x)` bằng cú pháp gọn `=>` trả về `x * 2`, và một hàm `void PrintResult(int value)` in ra `"Kết quả: " + value`.

<details>
<summary>Đáp án</summary>

```csharp
static int DoubleValue(int x) => x * 2;

static void PrintResult(int value)
{
    Console.WriteLine($"Kết quả: {value}");
}

PrintResult(DoubleValue(5)); // Kết quả: 10
```

</details>
