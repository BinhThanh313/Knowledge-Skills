# Factory Method: ví dụ thực tế

## Vấn đề

`new` class cụ thể rải khắp nơi khiến client phụ thuộc trực tiếp vào mọi triển khai (vi phạm DIP), thêm loại mới phải sửa nhiều chỗ. Ví dụ đời thực: gọi phở bò ở nhà hàng, bếp quyết định cách nấu.

```csharp
if (channel == "email") new EmailSender().Send(msg); else if (channel == "sms") new SmsSender().Send(msg);
```

![Khách gọi món, bếp quyết định cách nấu và NotificationService gọi CreateSender](factory-method.svg)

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

Code chạy được: [`Notifications.cs`](Notifications.cs)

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

Test đầy đủ: [`NotificationTests.cs`](NotificationTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.FactoryMethod"
```
