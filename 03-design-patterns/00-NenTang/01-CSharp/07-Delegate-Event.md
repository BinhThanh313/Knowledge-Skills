[← Mục lục Nền tảng](../README.md)

# 07 · Delegate & Event

| Kiến thức | Hiểu đơn giản |
| --- | --- |
| Delegate | Biến có thể tham chiếu đến hàm |
| Event | Cơ chế phát và nhận thông báo |

## 1. Delegate (`delegate`, `Action<T>`, `Func<T, TResult>`, lambda)

**Delegate** là kiểu dữ liệu giúp **lưu một hàm vào biến** hoặc truyền hàm làm tham số. Thực tế trong C# hiện đại, thay vì tự khai báo `delegate`, ta hay dùng sẵn:

- `Action<T>`: hàm nhận `T`, trả về `void`
- `Func<T, TResult>`: hàm nhận `T`, trả về `TResult`
- Lambda (`x => ...`): viết nhanh một hàm ngắn tại chỗ

```csharp
// Tự khai báo delegate
public delegate int MathOp(int a, int b);
MathOp add = (a, b) => a + b;
Console.WriteLine(add(2, 3)); // 5

// Dùng sẵn Action và Func
Action<string> notify = msg => Console.WriteLine($"Báo: {msg}");
Func<int, int> doubleIt = x => x * 2;

notify("Xin chào");
Console.WriteLine(doubleIt(4)); // 8
```

## 2. Event (`event`, `+=`, `-=`, `?.Invoke`)

**Event** xây dựng dựa trên delegate, dùng khi một đối tượng muốn **phát thông báo** cho nhiều đối tượng khác đang lắng nghe. Từ khóa `event` giúp bảo vệ: bên ngoài chỉ được **đăng ký (`+=`)** hoặc **hủy đăng ký (`-=`)**, không được tự ý gọi phát sự kiện thay cho class chủ.

```csharp
public class Alarm
{
    public event Action<string>? Rang;

    public void Trigger(string room)
    {
        Rang?.Invoke(room); // dấu ? tránh lỗi NullReferenceException khi chưa ai đăng ký
    }
}

var alarm = new Alarm();
Action<string> phone = room => Console.WriteLine($"Điện thoại báo: {room}");

alarm.Rang += phone;        // đăng ký nhận thông báo
alarm.Trigger("Phòng 101"); // Điện thoại báo: Phòng 101

alarm.Rang -= phone;        // ngừng nhận thông báo
alarm.Trigger("Phòng 102"); // không in gì
```

## Liên hệ Design Pattern

- [06-Observer/Example.cs](../../DesignPatterns/06-Observer/Example.cs) — `Course` khai báo `public event Action<string>? NewLesson;` và gọi `NewLesson?.Invoke(title);` khi đăng bài mới.
- [06-Observer/Exercise.cs](../../DesignPatterns/06-Observer/Exercise.cs) — `LessonInbox` đăng ký bằng `+= messages.Add` trong `Follow()` và hủy bằng `-= messages.Add` trong `Unfollow()`.

## Bài tập mini

Tạo class `Counter` có `public event Action<int>? ReachedLimit;` và method `Check(int value)` — nếu `value >= 10` thì gọi `ReachedLimit?.Invoke(value)`. Đăng ký 1 lambda để in `"Đạt ngưỡng: " + v`.

<details>
<summary>Đáp án</summary>

```csharp
public class Counter
{
    public event Action<int>? ReachedLimit;

    public void Check(int value)
    {
        if (value >= 10)
            ReachedLimit?.Invoke(value);
    }
}

var counter = new Counter();
counter.ReachedLimit += v => Console.WriteLine($"Đạt ngưỡng: {v}");
counter.Check(12); // Đạt ngưỡng: 12
```

</details>
