# Builder

**Nhóm:** Creational · **Ý định:** Tách việc **tạo một object phức tạp** thành **nhiều bước**, cho phép cùng một quy trình tạo ra các cấu hình khác nhau.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Object có nhiều thuộc tính, phần lớn là tùy chọn:

```csharp
// "Telescoping constructor": khó đọc, dễ truyền nhầm thứ tự
var email = new Email("a@x.com", "b@x.com", null, null, "Báo cáo", "Nội dung", true, null);
```

Tham số thứ 3, 4 là gì? `true` là gì? Thêm thuộc tính mới → thêm constructor mới.

### Ví dụ đời thực

**Gọi bánh mì Subway:** chọn loại bánh → nhân → phô mai → rau → sốt. Cùng quy trình nhưng mỗi người ra một chiếc bánh khác nhau; nhân viên kiểm tra đủ bước rồi mới đưa bánh.

### Sơ đồ

```mermaid
classDiagram
    class EmailBuilder {
        -string to
        -string subject
        -List~string~ cc
        +To(string address) EmailBuilder
        +Cc(string address) EmailBuilder
        +Subject(string s) EmailBuilder
        +Body(string b) EmailBuilder
        +Build() Email
    }
    class Email {
        +To
        +Cc
        +Subject
        +Body
    }
    EmailBuilder ..> Email : tạo
```

### Code mẫu (Fluent Builder)

```csharp
public class Email
{
    public string To { get; }
    public IReadOnlyList<string> Cc { get; }
    public string Subject { get; }
    public string Body { get; }
    public bool IsHighPriority { get; }

    internal Email(string to, List<string> cc, string subject, string body, bool highPriority)
    {
        To = to; Cc = cc; Subject = subject; Body = body; IsHighPriority = highPriority;
    }
}

public class EmailBuilder
{
    private string? _to;
    private readonly List<string> _cc = new();
    private string _subject = "(không tiêu đề)";
    private string _body = "";
    private bool _highPriority;

    public EmailBuilder To(string address)    { _to = address; return this; }   // return this → nối chuỗi
    public EmailBuilder Cc(string address)    { _cc.Add(address); return this; }
    public EmailBuilder Subject(string s)     { _subject = s; return this; }
    public EmailBuilder Body(string b)        { _body = b; return this; }
    public EmailBuilder HighPriority()        { _highPriority = true; return this; }

    public Email Build()
    {
        if (string.IsNullOrWhiteSpace(_to))
            throw new InvalidOperationException("Thiếu người nhận");   // kiểm tra trước khi tạo
        return new Email(_to, _cc, _subject, _body, _highPriority);
    }
}

// Sử dụng: đọc như câu văn
var email = new EmailBuilder()
    .To("boss@company.com")
    .Cc("team@company.com")
    .Subject("Báo cáo tuần")
    .HighPriority()
    .Build();
```

### Unit test

```csharp
[Fact]
public void Build_WithAllFields_SetsEverything()
{
    var email = new EmailBuilder()
        .To("a@x.com").Cc("b@x.com").Subject("Hi").Body("Hello").HighPriority()
        .Build();

    Assert.Equal("a@x.com", email.To);
    Assert.Equal(new[] { "b@x.com" }, email.Cc);
    Assert.True(email.IsHighPriority);
}

[Fact]
public void Build_WithoutRecipient_Throws()
{
    var builder = new EmailBuilder().Subject("Hi");
    Assert.Throws<InvalidOperationException>(() => builder.Build());
}

[Fact]
public void Build_UsesDefaultSubject()
{
    var email = new EmailBuilder().To("a@x.com").Build();
    Assert.Equal("(không tiêu đề)", email.Subject);
}
```

**Builder trong test (Test Data Builder):** pattern rất hay dùng để tạo dữ liệu test gọn:

```csharp
var order = new OrderBuilder().WithItem("Pen", 2).ForVipCustomer().Build();
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Code tạo object dễ đọc | Thêm một class builder |
| Kiểm tra hợp lệ tập trung ở `Build()` | Thừa với object đơn giản ít thuộc tính |
| Object kết quả có thể **bất biến** (immutable) | |

**Biến thể GoF:** có thêm `Director` điều khiển thứ tự gọi các bước (vd. `director.BuildSportsCar(builder)`).

**Trong C# hiện đại:** object đơn giản có thể dùng `record` + `init` + *object initializer* thay cho builder. Builder đáng dùng khi có **quy tắc kiểm tra** hoặc **các bước tạo phức tạp**.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Builder | Kết quả `Build()` |
|----------|---------|-------------------|
| `StringBuilder` | `Append`, `AppendLine` | `ToString()` → `string` |
| `WebApplicationBuilder` | `builder.Services`, `builder.Configuration` | `builder.Build()` → `WebApplication` |
| `ConfigurationBuilder` | `AddJsonFile`, `AddEnvironmentVariables` | `Build()` → `IConfiguration` |
| `UriBuilder` | `Host`, `Port`, `Path`, `Query` | `.Uri` |
| EF Core `ModelBuilder` | `Entity<T>().HasKey().Property()` | Model của DbContext |

**`WebApplicationBuilder`: builder bạn dùng mỗi ngày**

```csharp
var builder = WebApplication.CreateBuilder(args);    // tạo builder

builder.Services.AddControllers();                   // từng bước cấu hình
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Configuration.AddJsonFile("custom.json", optional: true);

var app = builder.Build();                           // tạo object cuối cùng
app.Run();
```

**`ConfigurationBuilder`**

```csharp
IConfiguration config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .AddEnvironmentVariables()
    .Build();
```

---

## Output 3: Bài tập nâng cao

**Đề:** **SQL Query Builder** đơn giản.

**Yêu cầu:**
- [ ] `QueryBuilder` với `Select(params string[] columns)`, `From(string table)`, `Where(string condition)`, `OrderBy(string column, bool desc = false)`, `Limit(int n)`.
- [ ] `Build()` trả về chuỗi SQL đúng thứ tự `SELECT … FROM … WHERE … ORDER BY … LIMIT …` dù các bước được gọi theo **thứ tự bất kỳ**.
- [ ] Gọi `Where` nhiều lần → nối bằng `AND`.
- [ ] Không có `Select` → `SELECT *`. Không có `From` → ném exception.
- [ ] `Limit` ≤ 0 → ném `ArgumentOutOfRangeException`.
- [ ] Unit test cho từng quy tắc.

**Nâng cao:** Dùng interface theo từng bước (`ISelectStage`, `IFromStage`…) để **trình biên dịch** bắt buộc gọi `From` trước khi `Build` (*Step Builder*).

**Câu hỏi:** Vì sao trong thực tế nên dùng tham số (`@id`) thay vì nối chuỗi điều kiện? (SQL injection.)
