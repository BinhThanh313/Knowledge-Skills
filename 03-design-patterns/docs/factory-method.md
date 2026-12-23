# Factory Method

Nhóm: Creational. Ý định: định nghĩa phương thức tạo object nhưng để lớp con (hoặc hàm riêng) quyết định tạo class cụ thể nào; client chỉ dùng interface.

## Vấn đề
`new` class cụ thể rải khắp nơi khiến client phụ thuộc trực tiếp vào mọi triển khai (vi phạm DIP), thêm loại mới phải sửa nhiều chỗ. Ví dụ đời thực: gọi phở bò ở nhà hàng, bếp quyết định cách nấu.

```csharp
if (channel == "email") new EmailSender().Send(msg); else if (channel == "sms") new SmsSender().Send(msg);
```

![Khách gọi món, bếp quyết định cách nấu và NotificationService gọi CreateSender](images/factory-method.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Product | Món ăn | `INotificationSender` |
| Creator | Nhà hàng | `NotificationService` |
| Factory Method | "Nấu món" | `CreateSender()` |
| Concrete Creator | Bếp phở, bếp nướng | `EmailNotificationService`, `SmsNotificationService` |

## Sơ đồ

```mermaid
classDiagram
    class INotificationSender {
        <<interface>>
        +Send(string message)
    }
    class NotificationService {
        <<abstract>>
        #CreateSender()* INotificationSender
        +Notify(string message)
    }
    INotificationSender <|.. EmailSender
    INotificationSender <|.. SmsSender
    NotificationService <|-- EmailNotificationService
    NotificationService <|-- SmsNotificationService
    NotificationService ..> INotificationSender : tạo
```

## Code

```csharp
public abstract class NotificationService
{
    public void Notify(string message) => CreateSender().Send(message);

    /// <summary>Factory method: lớp con quyết định tạo class nào.</summary>
    protected abstract INotificationSender CreateSender();
}

public sealed class EmailNotificationService(TextWriter output) : NotificationService
{
    protected override INotificationSender CreateSender() => new EmailSender(output);
}

// Simple Factory (không thuộc GoF)
public static class SenderFactory
{
    public static INotificationSender Create(string channel, TextWriter output) => channel switch
    {
        "email" => new EmailSender(output),
        "sms" => new SmsSender(output),
        _ => throw new ArgumentException($"Kênh '{channel}' không được hỗ trợ.", nameof(channel)),
    };
}
```

Dễ nhầm: Simple Factory là hàm `switch` tạo object; Factory Method (GoF) dùng kế thừa; Abstract Factory tạo một họ object liên quan (vd. `Button` + `Checkbox` cùng theme).

Code chạy được: [`FactoryMethod/Notifications.cs`](../src/DesignPatterns/FactoryMethod/Notifications.cs)

## Unit test

Factory method cũng là chỗ để test chen object giả vào: lớp con dùng cho test trả về spy.

```csharp
private sealed class TestNotificationService(INotificationSender sender) : NotificationService
{
    protected override INotificationSender CreateSender() => sender;
}

[Fact]
public void Notify_AnySender_SendsMessageThroughCreatedSender()
{
    var spy = new SpySender();
    new TestNotificationService(spy).Notify("Xin chào");
    Assert.Equal(["Xin chào"], spy.Sent);
}

[Theory]
[InlineData("email", typeof(EmailSender))]
[InlineData("sms", typeof(SmsSender))]
public void Create_KnownChannel_ReturnsMatchingSender(string channel, Type expected) =>
    Assert.IsType(expected, SenderFactory.Create(channel, TextWriter.Null));
```

Test đầy đủ: [`FactoryMethod/NotificationTests.cs`](../src/DesignPatterns.Tests/FactoryMethod/NotificationTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.FactoryMethod"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Tách client khỏi class cụ thể (DIP); gom logic tạo (SRP) | Sinh thêm nhiều class/lớp con |
| Dễ mở rộng loại mới, dễ thay bản giả khi test | Thừa nếu chỉ có một loại object |

Không dùng khi: chỉ có đúng một implementation và không có nhu cầu thay thế.

## Trong .NET
- `ILoggerFactory.CreateLogger`, `IHttpClientFactory.CreateClient`, `IServiceProvider.GetService<T>()`.
- `DbProviderFactory` (Abstract Factory: `CreateConnection`, `CreateCommand`).

Ví dụ: `SymmetricAlgorithm.CreateEncryptor()` là factory method đúng kiểu GoF. Hàm dưới chạy được với `Aes`, `TripleDES`... mà không biết class cụ thể.

```csharp
private static byte[] EncryptThenDecrypt(SymmetricAlgorithm algorithm, byte[] data)
{
    using var encryptor = algorithm.CreateEncryptor();
    using var decryptor = algorithm.CreateDecryptor();
    var encrypted = encryptor.TransformFinalBlock(data, 0, data.Length);
    return decryptor.TransformFinalBlock(encrypted, 0, encrypted.Length);
}
```

`IEnumerable<T>.GetEnumerator()` cũng vậy: `foreach` không cần biết `List<T>` hay `LinkedList<T>` tạo enumerator nào.

Test cho các ví dụ: [`FactoryMethod/DotNetFactoryMethodTests.cs`](../src/DesignPatterns.Tests/FactoryMethod/DotNetFactoryMethodTests.cs)

## Bài tập nâng cao
Xây `PaymentGatewayFactory.Create(PaymentMethod method)` cho `IPaymentGateway` (`MomoGateway`, `VnPayGateway`, `CodGateway`):
- Không dùng `switch`: đăng ký dictionary `method → Func<IPaymentGateway>` để thêm mới không sửa factory.
- `CodGateway` chỉ cho phép đơn ≤ 5.000.000đ.
- Viết unit test trả đúng loại, phương thức chưa đăng ký ném lỗi và quy tắc COD.

<details>
<summary>Lời giải</summary>

- Code: [`FactoryMethod/Payments.cs`](../src/DesignPatterns/FactoryMethod/Payments.cs)
- Test: [`FactoryMethod/PaymentTests.cs`](../src/DesignPatterns.Tests/FactoryMethod/PaymentTests.cs)

```csharp
public sealed class PaymentGatewayFactory
{
    private readonly Dictionary<PaymentMethod, Func<IPaymentGateway>> _creators = [];

    public void Register(PaymentMethod method, Func<IPaymentGateway> create) => _creators.Add(method, create);

    public IPaymentGateway Create(PaymentMethod method) =>
        _creators.TryGetValue(method, out var create)
            ? create()
            : throw new NotSupportedException($"Chưa đăng ký phương thức thanh toán {method}.");
}
```

Điểm cần chú ý:
- Factory không nhắc tới cổng cụ thể nào. Danh sách cổng nằm ở `PaymentGatewayRegistration`, nơi duy nhất phải sửa khi thêm cổng (OCP).
- Dictionary giữ `Func<IPaymentGateway>` chứ không giữ object, nên mỗi lần `Create` ra một cổng mới.
- `CodGateway` trả `Success = false` khi vượt hạn mức thay vì ném lỗi, để client dùng mọi cổng theo cùng một cách (LSP).

</details>
