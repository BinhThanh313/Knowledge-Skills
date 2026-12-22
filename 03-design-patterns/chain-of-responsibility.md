# Chain of Responsibility

**Nhóm:** Behavioral · **Ý định:** Chuyển request qua **một chuỗi handler**. Mỗi handler quyết định **tự xử lý** hoặc **chuyển cho handler kế tiếp**. Người gửi không cần biết ai sẽ xử lý.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Duyệt đơn xin nghỉ phép / chi tiêu theo hạn mức:

```csharp
public string Approve(decimal amount)
{
    if (amount <= 1_000_000)       return "Trưởng nhóm duyệt";
    else if (amount <= 10_000_000) return "Trưởng phòng duyệt";
    else if (amount <= 50_000_000) return "Giám đốc duyệt";
    else                           return "Từ chối";
}
```

Thay đổi quy trình (thêm cấp, đổi thứ tự) → sửa hàm; mọi quy tắc dồn vào một chỗ.

### Ví dụ đời thực

**Tổng đài chăm sóc khách hàng:** máy trả lời tự động → nhân viên → trưởng nhóm → quản lý. Ai giải quyết được thì dừng, không thì chuyển lên.

### Sơ đồ

```mermaid
classDiagram
    class Approver {
        <<abstract>>
        -Approver next
        +SetNext(Approver next) Approver
        +Handle(decimal amount) string
    }
    class TeamLead
    class Manager
    class Director
    Approver <|-- TeamLead
    Approver <|-- Manager
    Approver <|-- Director
    Approver --> Approver : next
```

```mermaid
flowchart LR
    R[Request 5 triệu] --> T[TeamLead<br/>≤ 1tr] -->|chuyển| M[Manager<br/>≤ 10tr] -->|xử lý| X((Duyệt))
    M -.không tới.-> D[Director]
```

### Code mẫu

```csharp
public abstract class Approver
{
    private Approver? _next;

    public Approver SetNext(Approver next)
    {
        _next = next;
        return next;            // trả về next để nối chuỗi liên tiếp
    }

    public virtual string Handle(decimal amount) =>
        _next?.Handle(amount) ?? "Từ chối";
}

public class TeamLead : Approver
{
    public override string Handle(decimal amount) =>
        amount <= 1_000_000 ? "Trưởng nhóm duyệt" : base.Handle(amount);
}

public class Manager : Approver
{
    public override string Handle(decimal amount) =>
        amount <= 10_000_000 ? "Trưởng phòng duyệt" : base.Handle(amount);
}

public class Director : Approver
{
    public override string Handle(decimal amount) =>
        amount <= 50_000_000 ? "Giám đốc duyệt" : base.Handle(amount);
}

// Lắp chuỗi
var chain = new TeamLead();
chain.SetNext(new Manager()).SetNext(new Director());

chain.Handle(5_000_000);   // "Trưởng phòng duyệt"
```

### Unit test

```csharp
private static Approver BuildChain()
{
    var chain = new TeamLead();
    chain.SetNext(new Manager()).SetNext(new Director());
    return chain;
}

[Theory]
[InlineData(500_000,     "Trưởng nhóm duyệt")]
[InlineData(1_000_000,   "Trưởng nhóm duyệt")]   // biên
[InlineData(5_000_000,   "Trưởng phòng duyệt")]
[InlineData(50_000_000,  "Giám đốc duyệt")]
[InlineData(100_000_000, "Từ chối")]            // không ai xử lý
public void Handle_RoutesToCorrectApprover(decimal amount, string expected)
{
    var chain = BuildChain();                   // Arrange
    var result = chain.Handle(amount);          // Act
    Assert.Equal(expected, result);             // Assert
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Người gửi không phụ thuộc người xử lý | Request có thể **không ai xử lý** |
| Thêm / bỏ / đổi thứ tự handler dễ dàng | Khó debug khi chuỗi dài |
| Mỗi handler một trách nhiệm (SRP) | Thứ tự lắp chuỗi sai → kết quả sai |

**Biến thể hay gặp:** mỗi handler làm việc của mình **rồi vẫn chuyển tiếp** (pipeline), ví dụ middleware: log → xác thực → xử lý.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Vai trò |
|----------|---------|
| **ASP.NET Core Middleware** | Mỗi middleware là một handler; gọi `next()` để chuyển tiếp, không gọi là **dừng chuỗi** |
| `DelegatingHandler` (HttpClient) | Chuỗi handler xử lý HTTP request đi ra (thêm header, retry, log) |
| MediatR `IPipelineBehavior` | Chuỗi xử lý trước/sau mỗi request (validate, log, transaction) |

**Middleware pipeline**

```csharp
var app = builder.Build();

app.Use(async (context, next) =>
{
    Console.WriteLine("Log: request đến");
    await next();                                   // chuyển cho middleware kế tiếp
    Console.WriteLine("Log: response đi");
});

app.Use(async (context, next) =>
{
    if (!context.Request.Headers.ContainsKey("X-Api-Key"))
    {
        context.Response.StatusCode = 401;          // DỪNG chuỗi, không gọi next()
        return;
    }
    await next();
});

app.MapGet("/", () => "Hello");
```

```mermaid
flowchart LR
    Req[Request] --> L[Logging] --> A[API Key check] --> E[Endpoint]
    A -.thiếu key: 401.-> Res[Response]
    E --> Res
```

**`DelegatingHandler`**

```csharp
public class CorrelationIdHandler : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        request.Headers.Add("X-Correlation-Id", Guid.NewGuid().ToString());
        return base.SendAsync(request, ct);      // chuyển tiếp
    }
}

builder.Services.AddTransient<CorrelationIdHandler>();
builder.Services.AddHttpClient("api").AddHttpMessageHandler<CorrelationIdHandler>();
```

---

## Output 3: Bài tập nâng cao

**Đề:** Pipeline **kiểm tra đơn đăng ký tài khoản**.

**Yêu cầu:**
- [ ] Interface `IValidationHandler` với `SetNext` và `Validate(RegisterRequest req)` trả về `ValidationResult`.
- [ ] Các handler: `NotEmptyHandler` (email, mật khẩu không rỗng), `EmailFormatHandler`, `PasswordStrengthHandler` (≥ 8 ký tự, có số), `EmailNotTakenHandler` (dùng `IUserRepository`).
- [ ] Handler đầu tiên phát hiện lỗi thì **dừng** và trả lỗi đó.
- [ ] Viết thêm chế độ **gom tất cả lỗi** (không dừng sớm). Thiết kế sao để không phải viết lại các handler?
- [ ] Unit test: từng handler riêng, chuỗi đầy đủ, `EmailNotTakenHandler` dùng fake repository.

<details><summary>Gợi ý</summary>

Tách "logic kiểm tra" (mỗi rule trả về lỗi hoặc null) khỏi "cách chạy chuỗi" (dừng sớm / gom hết). Cách chạy chuỗi là một class riêng nhận danh sách rule → đó là kết hợp Chain + Strategy.
</details>
