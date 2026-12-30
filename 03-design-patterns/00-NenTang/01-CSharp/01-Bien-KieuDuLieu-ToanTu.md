[← Mục lục Nền tảng](../README.md)

# 01 · Biến, kiểu dữ liệu và toán tử

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Variable | Biến lưu trữ dữ liệu |
| Data Type | Kiểu dữ liệu như `int`, `string`, `bool` |
| Operator | Toán tử tính toán, so sánh |

## 1. Variable (Biến)

Biến là một "hộp có tên" để lưu giá trị trong lúc chương trình chạy. Bạn có thể khai báo kiểu rõ ràng hoặc dùng `var` để C# tự suy luận kiểu từ giá trị bên phải.

```csharp
int quantity = 2;
var price = 15_000; // C# tự hiểu price có kiểu int
quantity = 3;       // gán lại giá trị mới cho biến
```

## 2. Data Type (Kiểu dữ liệu)

C# kiểm tra kiểu dữ liệu ngay lúc biên dịch để tránh nhầm lẫn (ví dụ không cộng số với chữ). Một vài kiểu phổ biến nhất:

- `int` (số nguyên), `double` (số thực)
- `string` (chuỗi văn bản, đặt trong `"..."`)
- `bool` (chỉ nhận `true` hoặc `false`)

```csharp
int weightKg = 2;
double temperatureC = 25.0;
string school = "Trường A";
bool isPaid = true;

Console.WriteLine($"{school} - {weightKg} kg - {temperatureC}°C - Paid: {isPaid}");
```

## 3. Operator (Toán tử)

Toán tử dùng để tính toán, so sánh và kết hợp điều kiện:

- Tính toán: `+`, `-`, `*`, `/`, `%` (chia lấy dư)
- So sánh: `==`, `!=`, `>`, `<`, `>=`, `<=` (kết quả là `bool`)
- Logic: `&&` (và), `||` (hoặc), `!` (phủ định)

```csharp
int weight = 2;
int total = weight * 10_000;          // 20000
bool isHeavy = weight > 5;            // false
bool freeShip = total >= 100_000 && !isHeavy;
Console.WriteLine($"Total: {total}, FreeShip: {freeShip}");
```

## Bài tập mini

Khai báo 3 biến: `int kg = 3;`, `int unitPrice = 12_000;`, `bool isVip = true;`. Tính `total = kg * unitPrice` và tạo biến `bool discountEligible` là `true` khi `total >= 30_000` **và** `isVip` là `true`.

<details>
<summary>Đáp án</summary>

```csharp
int kg = 3;
int unitPrice = 12_000;
bool isVip = true;

int total = kg * unitPrice;
bool discountEligible = total >= 30_000 && isVip; // true
```

</details>
