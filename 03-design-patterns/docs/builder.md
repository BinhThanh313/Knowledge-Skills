# Builder

Nhóm: Creational. Ý định: tách việc tạo object phức tạp thành nhiều bước để cùng quy trình tạo được nhiều cấu hình khác nhau.

## Vấn đề
Object nhiều thuộc tính tùy chọn sinh constructor dài khó đọc và dễ truyền nhầm thứ tự. Ví dụ đời thực: gọi bánh mì Subway chọn bánh, nhân, rau, sốt từng bước.

```csharp
var email = new Email("a@x.com", "b@x.com", null, null, "Báo cáo", "Nội dung", true, null);
```

![Làm bánh mì từng lớp và EmailBuilder tạo Email từng bước](images/builder.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Builder | Người làm bánh | `EmailBuilder` |
| Các bước | Chọn bánh, nhân, rau | `To`, `Cc`, `Subject`... |
| Product | Ổ bánh hoàn chỉnh | `Email` |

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
public sealed class EmailBuilder
{
    private readonly List<string> _cc = [];
    private string? _to;
    // ... các field và bước còn lại viết tương tự

    public EmailBuilder To(string address)
    {
        _to = address;
        return this;
    }

    public Email Build()
    {
        if (string.IsNullOrWhiteSpace(_to)) throw new InvalidOperationException("Thiếu người nhận.");

        // Chép danh sách Cc để email đã tạo không đổi khi builder được dùng tiếp.
        return new Email(_to, [.. _cc], _subject, _body, _isHighPriority);
    }
}

var email = new EmailBuilder().To("a@x.com").Subject("Báo cáo").HighPriority().Build();
```

Biến thể GoF có thêm `Director` điều khiển thứ tự gọi bước. Trong C# hiện đại, object đơn giản dùng `record` + `init` là đủ.

Code chạy được: [`Builder/Emails.cs`](../src/DesignPatterns/Builder/Emails.cs)

## Unit test

Test ba điều: giá trị mặc định, quy tắc bắt buộc ở `Build()`, và object đã tạo không bị builder sửa ngược.

```csharp
[Fact]
public void Build_WithoutRecipient_Throws() =>
    Assert.Throws<InvalidOperationException>(() => new EmailBuilder().Subject("Hi").Build());

[Fact]
public void Build_BuilderReused_DoesNotChangeEarlierEmail()
{
    var builder = new EmailBuilder().To("a@x.com");
    var first = builder.Build();
    builder.Cc("b@x.com");
    Assert.Empty(first.Cc);
}
```

Test đầy đủ: [`Builder/EmailTests.cs`](../src/DesignPatterns.Tests/Builder/EmailTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Builder"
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

Ví dụ: `DbConnectionStringBuilder` tự bọc ngoặc kép cho ký tự đặc biệt, việc mà tự nối chuỗi rất dễ quên.

```csharp
var builder = new DbConnectionStringBuilder { ["Server"] = "db", ["Password"] = "a;b" };
builder.ConnectionString; // Server=db;Password="a;b"
```

Test cho các ví dụ: [`Builder/DotNetBuilderTests.cs`](../src/DesignPatterns.Tests/Builder/DotNetBuilderTests.cs)

## Bài tập nâng cao
Viết `QueryBuilder` sinh câu SQL đơn giản:
- Các hàm `Select(params string[])`, `From(string)`, `Where(string)`, `OrderBy(string, bool desc = false)`, `Limit(int)`.
- `Build()` trả đúng thứ tự `SELECT ... FROM ... WHERE ... ORDER BY ... LIMIT ...` bất kể thứ tự gọi; nhiều `Where` nối bằng `AND`.
- Không `Select` mặc định `SELECT *`; thiếu `From` ném exception; `Limit <= 0` ném `ArgumentOutOfRangeException`.
- Viết unit test cho từng quy tắc; mở rộng Step Builder dùng interface ép gọi `From` trước `Build`.

<details>
<summary>Lời giải</summary>

- Code: [`Builder/Queries.cs`](../src/DesignPatterns/Builder/Queries.cs)
- Test: [`Builder/QueryTests.cs`](../src/DesignPatterns.Tests/Builder/QueryTests.cs)

```csharp
public string Build()
{
    if (string.IsNullOrWhiteSpace(_table)) throw new InvalidOperationException("Thiếu From.");

    var clauses = new List<string> { $"SELECT {FormatColumns()}", $"FROM {_table}" };
    if (_conditions.Count > 0) clauses.Add($"WHERE {FormatConditions()}");
    if (_orderings.Count > 0) clauses.Add($"ORDER BY {string.Join(", ", _orderings)}");
    if (_limit is not null) clauses.Add($"LIMIT {_limit}");
    return string.Join(" ", clauses);
}
```

Điểm cần chú ý:
- Mỗi bước chỉ lưu dữ liệu, còn thứ tự câu SQL do `Build()` quyết định, nên gọi bước nào trước cũng được.
- Nhiều `Where` được bọc ngoặc: `(a OR b) AND (c)`. Không bọc thì `AND` chạy trước `OR` và câu lệnh sai nghĩa.
- `StepQueryBuilder.Select(...)` trả `IFromStep` chỉ có `From`, nên quên `From` là lỗi biên dịch thay vì lỗi lúc chạy.
- Builder ghép chuỗi trực tiếp, không chống SQL injection. Giá trị người dùng nhập phải dùng tham số: `Where("Id = @id")`.

</details>
