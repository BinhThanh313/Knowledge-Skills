[← Mục lục Nền tảng](../README.md)

# 02 · Điều kiện & vòng lặp

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Condition | Xử lý điều kiện `if`, `else`, `switch` |
| Loop | Lặp lại công việc `for`, `foreach`, `while` |

## 1. Condition (`if`, `else`, `switch`)

Điều kiện giúp chương trình rẽ nhánh tùy vào dữ liệu. Dùng `if / else` cho điều kiện đúng/sai hoặc so sánh khoảng, và `switch` khi so khớp một giá trị với nhiều trường hợp cố định.

```csharp
int score = 8;

if (score >= 8)
    Console.WriteLine("Giỏi");
else if (score >= 5)
    Console.WriteLine("Đạt");
else
    Console.WriteLine("Chưa đạt");

int choice = 2;
string label = choice switch
{
    1 => "Strategy",
    2 => "Adapter",
    _ => "Chưa chọn"
};
Console.WriteLine(label);
```

## 2. Loop (`for`, `foreach`, `while`)

Vòng lặp giúp làm một việc nhiều lần mà không phải copy-paste code:

- `for`: khi cần biết chỉ số `i` (ví dụ duyệt ngược từ cuối về đầu).
- `foreach`: khi chỉ cần lấy lần lượt từng phần tử trong danh sách.
- `while`: khi lặp theo điều kiện và chưa biết trước số lần.

```csharp
string[] items = { "A", "B", "C" };

// for: duyệt ngược bằng chỉ số
for (int i = items.Length - 1; i >= 0; i--)
    Console.WriteLine(items[i]);

// foreach: lấy từng phần tử
foreach (string item in items)
    Console.WriteLine(item);

// while: lặp đến khi điều kiện sai
int count = 0;
while (count < 3)
{
    Console.WriteLine($"Lần {count + 1}");
    count++;
}
```

## 3. `yield return` / `yield break` (vòng lặp trả từng phần tử)

Thay vì gom hết kết quả vào một `List<T>` rồi mới trả về, `yield return` **nhả từng phần tử một** mỗi khi vòng `foreach` yêu cầu; `yield break` **dừng hẳn** việc duyệt.

```csharp
public IEnumerable<string> NewestFirst()
{
    for (int i = cards.Count - 1; i >= 0; i--)
        yield return cards[i]; // trả từng thẻ từ cuối về đầu
}
```

## Liên hệ Design Pattern

- [09-Iterator/Example.cs](../../DesignPatterns/09-Iterator/Example.cs) — dùng vòng `for` duyệt ngược từ `cards.Count - 1` về `0` kết hợp `yield return` để trả từng thẻ mới nhất trước.
- [09-Iterator/Exercise.cs](../../DesignPatterns/09-Iterator/Exercise.cs) — dùng `HashSet<string>` kết hợp `yield break` để dừng khi đủ số thẻ không trùng.
- [04-Builder/Exercise.cs](../../DesignPatterns/04-Builder/Exercise.cs) — dùng `foreach` duyệt danh sách câu hỏi và `if (!string.IsNullOrWhiteSpace(question))` để lọc câu rỗng.

## Bài tập mini

Cho `int[] numbers = { 1, 2, 3, 4, 5, 6 };`. Dùng `foreach` và `if` để tính tổng các số chẵn.

<details>
<summary>Đáp án</summary>

```csharp
int[] numbers = { 1, 2, 3, 4, 5, 6 };
int sum = 0;

foreach (int n in numbers)
{
    if (n % 2 == 0)
        sum += n;
}

Console.WriteLine(sum); // 12
```

</details>
