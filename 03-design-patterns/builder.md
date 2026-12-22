# Builder

Nhóm: Creational. Ý định: tách việc tạo object phức tạp thành nhiều bước để cùng quy trình tạo được nhiều cấu hình khác nhau.

## Vấn đề
Object nhiều thuộc tính tùy chọn sinh constructor dài khó đọc và dễ truyền nhầm thứ tự. Ví dụ đời thực: gọi bánh mì Subway chọn bánh, nhân, rau, sốt từng bước.

```csharp
var email = new Email("a@x.com", "b@x.com", null, null, "Báo cáo", "Nội dung", true, null);
```

## Sơ đồ

```mermaid
classDiagram
    class EmailBuilder {
        -string to
        -string subject
        -List~string~ cc
        +To(string) EmailBuilder
        +Cc(string) EmailBuilder
        +Subject(string) EmailBuilder
        +Build() Email
    }
    EmailBuilder ..> Email : tạo
```

## Code

```csharp
public class EmailBuilder {
    private string? _to;
    private readonly List<string> _cc = new();
    private string _subject = "(không tiêu đề)", _body = "";
    private bool _highPriority;
    public EmailBuilder To(string a) { _to = a; return this; }
    public EmailBuilder Cc(string a) { _cc.Add(a); return this; }
    public EmailBuilder Subject(string s) { _subject = s; return this; }
    public EmailBuilder Body(string b) { _body = b; return this; }
    public EmailBuilder HighPriority() { _highPriority = true; return this; }
    public Email Build() => string.IsNullOrWhiteSpace(_to)
        ? throw new InvalidOperationException("Thiếu người nhận")
        : new Email(_to, _cc, _subject, _body, _highPriority);
}
var email = new EmailBuilder().To("a@x.com").Subject("Báo cáo").HighPriority().Build();
```

Biến thể GoF có thêm `Director` điều khiển thứ tự gọi bước. Trong C# hiện đại, object đơn giản dùng `record` + `init` là đủ.

## Unit test

```csharp
[Fact]
public void Build_WithoutRecipient_Throws() => Assert.Throws<InvalidOperationException>(() => new EmailBuilder().Subject("Hi").Build());
[Fact]
public void Build_UsesDefaultSubject() => Assert.Equal("(không tiêu đề)", new EmailBuilder().To("a@x.com").Build().Subject);
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dễ đọc, kiểm tra hợp lệ tập trung ở `Build()` | Thêm class builder |
| Kết quả có thể bất biến (immutable) | Thừa với object ít thuộc tính |

Không dùng khi: object đơn giản không có quy tắc validate hoặc bước khởi tạo phức tạp.

## Trong .NET
- `StringBuilder` (`Append` → `ToString()`), `UriBuilder` (`.Uri`).
- `WebApplicationBuilder` (`Services`, `Configuration` → `Build()`).
- `ConfigurationBuilder` (`AddJsonFile`, `AddEnvironmentVariables` → `Build()`).
- EF Core `ModelBuilder`.

## Bài tập
Viết `QueryBuilder` sinh câu SQL đơn giản:
- Các hàm `Select(params string[])`, `From(string)`, `Where(string)`, `OrderBy(string, bool desc = false)`, `Limit(int)`.
- `Build()` trả đúng thứ tự `SELECT ... FROM ... WHERE ... ORDER BY ... LIMIT ...` bất kể thứ tự gọi; nhiều `Where` nối bằng `AND`.
- Không `Select` mặc định `SELECT *`; thiếu `From` ném exception; `Limit <= 0` ném `ArgumentOutOfRangeException`.
- Viết unit test cho từng quy tắc; mở rộng Step Builder dùng interface ép gọi `From` trước `Build`.
