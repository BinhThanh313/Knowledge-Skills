[← Mục lục Nền tảng](../README.md)

# 04 · Mảng & Collection

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Array | Mảng dữ liệu có kích thước cố định |
| Collection | Tập hợp dữ liệu như `List`, `Dictionary`, `Stack`, `Queue` |

## 1. Array (Mảng cố định)

Mảng lưu nhiều phần tử **cùng kiểu** với số lượng cố định ngay từ lúc tạo. Bạn truy cập phần tử bằng chỉ số bắt đầu từ `0`.

```csharp
string[] days = { "Thứ 2", "Thứ 3", "Thứ 4" };
Console.WriteLine(days[0]);      // Thứ 2
Console.WriteLine(days.Length);  // 3
```

## 2. Collection (Tập hợp linh hoạt)

Trong thực tế, ta ít biết trước có bao nhiêu phần tử nên dùng các class Collection trong `System.Collections.Generic`:

| Kiểu | Đặc điểm | Thao tác chính |
| --- | --- | --- |
| `List<T>` | Danh sách động, truy cập theo chỉ số, thêm/xóa dễ | `.Add()`, `.Remove()`, `.Count` |
| `Dictionary<TKey, TValue>` | Lưu theo cặp **khóa → giá trị**, tra cứu rất nhanh | `dict[key] = value`, `.TryGetValue()` |
| `Stack<T>` | Ngăn xếp **vào sau ra trước (LIFO)** | `.Push()`, `.Pop()` |
| `Queue<T>` | Hàng đợi **vào trước ra trước (FIFO)** | `.Enqueue()`, `.Dequeue()` |
| `HashSet<T>` | Tập hợp **không trùng lặp** | `.Add()` trả `false` nếu đã tồn tại |

```csharp
var names = new List<string> { "An" };
names.Add("Bình");

var prices = new Dictionary<string, int> { ["Cà phê"] = 20_000, ["Trà"] = 15_000 };
Console.WriteLine(prices["Cà phê"]); // 20000

var history = new Stack<string>();
history.Push("Bước 1");
history.Push("Bước 2");
Console.WriteLine(history.Pop());    // Bước 2

var queue = new Queue<string>();
queue.Enqueue("Khách 1");
queue.Enqueue("Khách 2");
Console.WriteLine(queue.Dequeue());  // Khách 1

var unique = new HashSet<string>();
unique.Add("A"); // true
unique.Add("A"); // false (đã có)
```

## Liên hệ Design Pattern

- [04-Builder/Example.cs](../../DesignPatterns/04-Builder/Example.cs) — `QuizBuilder` dùng `List<string>` để gom câu hỏi rồi chuyển sang mảng bằng `questions.ToArray()`.
- [07-Command/Exercise.cs](../../DesignPatterns/07-Command/Exercise.cs) — `CommandHistory` dùng `Stack<IEdit>` (`Push` khi chạy, `Pop` khi hoàn tác lệnh gần nhất).
- [09-Iterator/Exercise.cs](../../DesignPatterns/09-Iterator/Exercise.cs) — `Review.GetCardsWithoutRepeats` dùng `HashSet<string>` để bỏ qua thẻ trùng.

## Bài tập mini

Tạo một `Stack<int>`, đẩy lần lượt `10`, `20`, `30` vào rồi dùng `while (stack.Count > 0)` để in ra theo thứ tự lấy ra (`30`, `20`, `10`).

<details>
<summary>Đáp án</summary>

```csharp
var stack = new Stack<int>();
stack.Push(10);
stack.Push(20);
stack.Push(30);

while (stack.Count > 0)
{
    Console.WriteLine(stack.Pop());
}
```

</details>
