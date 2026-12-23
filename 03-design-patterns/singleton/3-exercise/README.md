# Singleton: bài tập nâng cao

So sánh bộ đếm request toàn cục theo hai cách: (A) Singleton `Lazy<T>`, (B) `IRequestCounter` đăng ký `AddSingleton`.
- `Increment()` phải thread-safe (dùng `Interlocked.Increment`).
- Test 1.000 task gọi song song ra `Count == 1000`.
- Viết test cho `ReportService` dùng cả hai cách và kết luận vì sao nên chọn cách B.

<details>
<summary>Lời giải</summary>

- Code: [`RequestCounters.cs`](RequestCounters.cs)
- Test: [`RequestCounterTests.cs`](RequestCounterTests.cs)

```csharp
// Cách A: dependency bị giấu bên trong
public sealed class GlobalReportService
{
    public string CreateReport(string title)
    {
        GlobalRequestCounter.Instance.Increment();
        return $"Báo cáo: {title}";
    }
}

// Cách B: dependency lộ rõ ở constructor
public sealed class ReportService(IRequestCounter counter)
{
    public string CreateReport(string title)
    {
        counter.Increment();
        return $"Báo cáo: {title}";
    }
}
```

Kết luận: chọn cách B.

| | A: `Lazy<T>` | B: `AddSingleton` |
| --- | --- | --- |
| Dependency | Ẩn trong thân hàm | Thấy ngay ở constructor (DIP) |
| Thay bằng fake khi test | Không được | Được (`FakeCounter`) |
| Trạng thái giữa các test | Dùng chung, phải so với số đếm trước đó | Mỗi test một bộ đếm mới |
| Đảm bảo một instance | Class tự lo | Container lo, class chỉ lo việc đếm (SRP) |

Vì trạng thái dùng chung, test của cách A không thể đòi `Count == 1000` mà phải so `before + 1000`, và mọi test đụng tới bộ đếm phải nằm chung một class để không chạy song song.

</details>
