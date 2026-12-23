# Builder: ví dụ thực tế

## Vấn đề

Object nhiều thuộc tính tùy chọn sinh constructor dài khó đọc và dễ truyền nhầm thứ tự. Ví dụ đời thực: gọi bánh mì Subway chọn bánh, nhân, rau, sốt từng bước.

```csharp
var email = new Email("a@x.com", "b@x.com", null, null, "Báo cáo", "Nội dung", true, null);
```

![Làm bánh mì từng lớp và EmailBuilder tạo Email từng bước](builder.svg)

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

Code chạy được: [`Emails.cs`](Emails.cs)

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

Test đầy đủ: [`EmailTests.cs`](EmailTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Builder"
```
