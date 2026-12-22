# Factory Method

**Nhóm:** Creational · **Ý định:** Định nghĩa một phương thức để **tạo object**, nhưng để **lớp con (hoặc phương thức riêng) quyết định** tạo class cụ thể nào. Client chỉ làm việc với interface.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

```csharp
public void Notify(string channel, string message)
{
    if (channel == "email")     new EmailSender().Send(message);
    else if (channel == "sms")  new SmsSender().Send(message);
    else if (channel == "zalo") new ZaloSender().Send(message);
}
```

`new` class cụ thể rải khắp nơi → client **phụ thuộc trực tiếp** vào mọi class cụ thể (vi phạm DIP); thêm kênh mới phải sửa nhiều chỗ.

### Ví dụ đời thực

**Gọi món ở nhà hàng:** bạn nói "một phở bò", không cần biết bếp làm thế nào. Bếp (factory) quyết định ai nấu, nấu ra sao.

### Sơ đồ

Dạng GoF kinh điển: lớp con override phương thức tạo.

```mermaid
classDiagram
    class INotificationSender {
        <<interface>>
        +Send(string message)
    }
    class EmailSender
    class SmsSender
    class NotificationService {
        <<abstract>>
        #CreateSender()* INotificationSender
        +Notify(string message)
    }
    class EmailNotificationService {
        #CreateSender() INotificationSender
    }
    class SmsNotificationService {
        #CreateSender() INotificationSender
    }
    INotificationSender <|.. EmailSender
    INotificationSender <|.. SmsSender
    NotificationService <|-- EmailNotificationService
    NotificationService <|-- SmsNotificationService
    NotificationService ..> INotificationSender : tạo
```

### Code mẫu

**Cách 1: GoF Factory Method (lớp con quyết định)**

```csharp
public interface INotificationSender { void Send(string message); }
public class EmailSender : INotificationSender { public void Send(string m) => Console.WriteLine($"Email: {m}"); }
public class SmsSender   : INotificationSender { public void Send(string m) => Console.WriteLine($"SMS: {m}"); }

public abstract class NotificationService
{
    protected abstract INotificationSender CreateSender();   // factory method

    public void Notify(string message)
    {
        var sender = CreateSender();       // không biết class cụ thể
        sender.Send(message);
    }
}

public class EmailNotificationService : NotificationService
{
    protected override INotificationSender CreateSender() => new EmailSender();
}
```

**Cách 2: Simple Factory (hay dùng trong thực tế, hay bị hỏi để phân biệt)**

```csharp
public static class SenderFactory
{
    public static INotificationSender Create(string channel) => channel switch
    {
        "email" => new EmailSender(),
        "sms"   => new SmsSender(),
        _ => throw new ArgumentException($"Kênh không hỗ trợ: {channel}")
    };
}

SenderFactory.Create("sms").Send("Mã OTP: 1234");
```

> **Phân biệt khi làm bài:** *Simple Factory* là một hàm có `switch` tạo object (không phải pattern GoF). *Factory Method* (GoF) dùng **kế thừa**: lớp con override phương thức tạo. *Abstract Factory* tạo **một họ** object liên quan (vd. `IUiFactory` tạo cả `Button` và `Checkbox` cùng theme).

### Unit test

```csharp
[Theory]
[InlineData("email", typeof(EmailSender))]
[InlineData("sms",   typeof(SmsSender))]
public void Create_ReturnsCorrectType(string channel, Type expected)
{
    var sender = SenderFactory.Create(channel);     // Act
    Assert.IsType(expected, sender);                // Assert
}

[Fact]
public void Create_UnknownChannel_Throws()
{
    Assert.Throws<ArgumentException>(() => SenderFactory.Create("fax"));
}

// Factory Method giúp test: override để trả về sender giả
private class FakeSender : INotificationSender
{
    public List<string> Sent { get; } = new();
    public void Send(string m) => Sent.Add(m);
}

private class TestNotificationService(FakeSender fake) : NotificationService
{
    protected override INotificationSender CreateSender() => fake;
}

[Fact]
public void Notify_SendsMessageThroughCreatedSender()
{
    var fake = new FakeSender();
    new TestNotificationService(fake).Notify("Hello");
    Assert.Equal(new[] { "Hello" }, fake.Sent);
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Client không phụ thuộc class cụ thể (DIP) | Thêm nhiều class / lớp con |
| Gom logic tạo object về một chỗ (SRP) | Thừa nếu chỉ có một loại object |
| Dễ thêm loại mới, dễ thay bằng bản giả khi test | |

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Factory method | Tạo ra |
|----------|----------------|--------|
| `ILoggerFactory` | `CreateLogger(string category)` | `ILogger` |
| `IHttpClientFactory` | `CreateClient(string name)` | `HttpClient` đã cấu hình sẵn |
| `DbProviderFactory` (ADO.NET) | `CreateConnection()`, `CreateCommand()` | Connection/command của SQL Server, PostgreSQL… (đây là **Abstract Factory**) |
| `IServiceProvider` | `GetService<T>()` | Object do DI container tạo |

**`IHttpClientFactory`**

```csharp
builder.Services.AddHttpClient("github", c =>
{
    c.BaseAddress = new Uri("https://api.github.com/");
    c.DefaultRequestHeaders.Add("User-Agent", "demo");
});

public class GitHubService(IHttpClientFactory factory)
{
    public Task<string> GetRepo(string name) =>
        factory.CreateClient("github").GetStringAsync($"repos/{name}");   // factory tạo client
}
```

**Đăng ký factory trong DI**

```csharp
builder.Services.AddScoped<INotificationSender>(sp =>
    sp.GetRequiredService<IConfiguration>()["Channel"] == "sms"
        ? new SmsSender()
        : new EmailSender());
```

---

## Output 3: Bài tập nâng cao

**Đề:** **Cổng thanh toán** cho shop.

**Yêu cầu:**
- [ ] `IPaymentGateway` với `Charge(decimal amount)` trả về `PaymentResult`.
- [ ] Các gateway: `MomoGateway`, `VnPayGateway`, `CodGateway` (thanh toán khi nhận hàng).
- [ ] `PaymentGatewayFactory.Create(PaymentMethod method)` dùng `enum`.
- [ ] **Không dùng `switch`**: đăng ký các gateway vào factory (dictionary `method → Func<IPaymentGateway>`) để thêm gateway mới không sửa factory (OCP).
- [ ] `CodGateway` chỉ cho phép đơn ≤ 5.000.000đ.
- [ ] Unit test: factory trả đúng loại, phương thức chưa đăng ký ném lỗi, quy tắc COD.

**Mở rộng:** Mỗi gateway cần thêm một `IRefundHandler` tương ứng. Chuyển sang **Abstract Factory** (`IPaymentProviderFactory` tạo cả gateway lẫn refund handler).
