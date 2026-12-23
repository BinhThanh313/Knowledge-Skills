# Chain of Responsibility

Nhóm: Behavioral. Ý định: chuyển request qua chuỗi handler; mỗi handler tự xử lý hoặc chuyển tiếp, người gửi không cần biết ai xử lý.

## Vấn đề
Duyệt chi tiêu theo hạn mức bằng `if-else` dồn mọi quy tắc vào một hàm, thêm cấp hoặc đổi thứ tự phải sửa hàm cũ. Ví dụ đời thực: tổng đài chuyển từ nhân viên lên trưởng nhóm rồi quản lý.

```csharp
string Approve(decimal amount) => amount <= 1_000_000 ? "Trưởng nhóm"
    : amount <= 10_000_000 ? "Trưởng phòng" : amount <= 50_000_000 ? "Giám đốc" : "Từ chối";
```

![Tổng đài chuyển cấp và chuỗi duyệt chi tiêu](images/chain-of-responsibility.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Khách gọi tới | Nơi gọi `chain.Handle(amount)` |
| Handler | "Người nghe máy" | `Approver` |
| Concrete Handler | Nhân viên, trưởng nhóm, quản lý | `TeamLead`, `Manager`, `Director` |

## Sơ đồ

```mermaid
classDiagram
    class Approver {
        <<abstract>>
        -Approver next
        +SetNext(Approver) Approver
        +Handle(decimal) string
    }
    Approver <|-- TeamLead
    Approver <|-- Manager
    Approver <|-- Director
    Approver --> Approver : next
```

## Code

```csharp
public abstract class Approver(string title, decimal limit)
{
    public const string Rejected = "Từ chối";

    private Approver? _next;

    /// <summary>Trả về <paramref name="next"/> để nối tiếp: a.SetNext(b).SetNext(c).</summary>
    public Approver SetNext(Approver next)
    {
        _next = next;
        return next;
    }

    public string Handle(decimal amount)
    {
        if (amount <= limit) return title;
        return _next?.Handle(amount) ?? Rejected;
    }
}

public sealed class TeamLead() : Approver("Trưởng nhóm", 1_000_000m);
public sealed class Manager() : Approver("Trưởng phòng", 10_000_000m);
public sealed class Director() : Approver("Giám đốc", 50_000_000m);

var chain = new TeamLead();
chain.SetNext(new Manager()).SetNext(new Director());
```

Biến thể pipeline (middleware): mỗi handler xử lý xong vẫn gọi tiếp `next()`.

Code chạy được: [`ChainOfResponsibility/Approvals.cs`](../src/DesignPatterns/ChainOfResponsibility/Approvals.cs)

## Unit test

Test các giá trị ngay tại ranh giới hạn mức, và trường hợp không ai xử lý được.

```csharp
[Theory]
[InlineData(1_000_000, "Trưởng nhóm")]
[InlineData(1_000_001, "Trưởng phòng")]
[InlineData(10_000_000, "Trưởng phòng")]
[InlineData(50_000_000, "Giám đốc")]
[InlineData(50_000_001, "Từ chối")]
public void Handle_FullChain_RoutesToFirstApproverWithinLimit(decimal amount, string expected)
{
    var chain = new TeamLead();
    chain.SetNext(new Manager()).SetNext(new Director());

    Assert.Equal(expected, chain.Handle(amount));
}
```

Test đầy đủ: [`ChainOfResponsibility/ApprovalTests.cs`](../src/DesignPatterns.Tests/ChainOfResponsibility/ApprovalTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.ChainOfResponsibility"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Tách người gửi và người xử lý; dễ thêm/đổi thứ tự | Request có thể không ai xử lý |
| Mỗi handler một trách nhiệm (SRP) | Khó debug chuỗi dài; lắp sai thứ tự cho kết quả sai |

Không dùng khi: chỉ có 1–2 nhánh xử lý cố định hoặc thứ tự luôn bất biến.

## Trong .NET
- ASP.NET Core Middleware: gọi `next()` để chuyển tiếp, không gọi là dừng chuỗi (vd. trả 401).
- `DelegatingHandler` trong `HttpClient` (thêm header, retry, log).
- MediatR `IPipelineBehavior` (validate, log, transaction).

Ví dụ: tự viết `DelegatingHandler` cho `HttpClient`. Handler này dừng chuỗi khi thiếu token, nên request không tới server.

```csharp
public sealed class RequireTokenHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken) =>
        request.Headers.Authorization is null
            ? Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized) { RequestMessage = request })
            : base.SendAsync(request, cancellationToken);
}
```

Code: [`ChainOfResponsibility/HttpHandlers.cs`](../src/DesignPatterns/ChainOfResponsibility/HttpHandlers.cs)

Test cho các ví dụ: [`ChainOfResponsibility/DotNetChainTests.cs`](../src/DesignPatterns.Tests/ChainOfResponsibility/DotNetChainTests.cs)

## Bài tập nâng cao
Xây pipeline kiểm tra đăng ký tài khoản với `IValidationHandler`:
- Các handler: `NotEmptyHandler`, `EmailFormatHandler`, `PasswordStrengthHandler` (≥ 8 ký tự, có số), `EmailNotTakenHandler` (dùng `IUserRepository`).
- Hỗ trợ dừng ở lỗi đầu tiên và chế độ gom tất cả lỗi mà không phải viết lại handler.
- Viết unit test từng handler, cả chuỗi và `EmailNotTakenHandler` bằng fake repo.

<details>
<summary>Lời giải</summary>

- Code: [`ChainOfResponsibility/RegistrationValidation.cs`](../src/DesignPatterns/ChainOfResponsibility/RegistrationValidation.cs)
- Test: [`ChainOfResponsibility/RegistrationValidationTests.cs`](../src/DesignPatterns.Tests/ChainOfResponsibility/RegistrationValidationTests.cs)

```csharp
public interface IValidationHandler
{
    IReadOnlyList<string> Validate(Registration registration);
}

public sealed class RegistrationValidator(IReadOnlyList<IValidationHandler> handlers)
{
    /// <summary>Dừng ở handler đầu tiên có lỗi; các handler sau không chạy.</summary>
    public IReadOnlyList<string> ValidateUntilFirstFailure(Registration registration)
    {
        foreach (var handler in handlers)
        {
            var errors = handler.Validate(registration);
            if (errors.Count > 0) return errors;
        }
        return [];
    }

    /// <summary>Chạy hết chuỗi và gom mọi lỗi.</summary>
    public IReadOnlyList<string> ValidateAll(Registration registration) =>
        handlers.SelectMany(handler => handler.Validate(registration)).ToList();
}
```

Điểm cần chú ý:
- Lời giải giữ chuỗi trong một danh sách thay vì `SetNext`. Handler chỉ kiểm tra, còn việc dừng hay chạy tiếp do `RegistrationValidator` quyết định, nên có hai chế độ mà không viết lại handler nào.
- Hai phương thức riêng thay cho tham số `bool stopAtFirst` (tránh flag argument).
- Handler trả danh sách rỗng khi hợp lệ, không trả `null`.
- Ô trống chỉ do `NotEmptyHandler` báo, các handler khác bỏ qua để người dùng không thấy hai lỗi cho một ô.

</details>
