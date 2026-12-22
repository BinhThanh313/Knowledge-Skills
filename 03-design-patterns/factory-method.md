# Factory Method

Nhóm: Creational. Ý định: định nghĩa phương thức tạo object nhưng để lớp con (hoặc hàm riêng) quyết định tạo class cụ thể nào; client chỉ dùng interface.

## Vấn đề
`new` class cụ thể rải khắp nơi khiến client phụ thuộc trực tiếp vào mọi triển khai (vi phạm DIP), thêm loại mới phải sửa nhiều chỗ. Ví dụ đời thực: gọi phở bò ở nhà hàng, bếp quyết định cách nấu.

```csharp
if (channel == "email") new EmailSender().Send(msg); else if (channel == "sms") new SmsSender().Send(msg);
```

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
public interface INotificationSender { void Send(string message); }
public class EmailSender : INotificationSender { public void Send(string m) => Console.WriteLine(m); }
public class SmsSender : INotificationSender { public void Send(string m) => Console.WriteLine(m); }

public abstract class NotificationService {
    protected abstract INotificationSender CreateSender();
    public void Notify(string message) => CreateSender().Send(message);
}
public class EmailNotificationService : NotificationService { protected override INotificationSender CreateSender() => new EmailSender(); }
// Simple Factory (không thuộc GoF)
public static class SenderFactory {
    public static INotificationSender Create(string c) => c switch { "email" => new EmailSender(), "sms" => new SmsSender(), _ => throw new ArgumentException(c) };
}
```

Dễ nhầm: Simple Factory là hàm `switch` tạo object; Factory Method (GoF) dùng kế thừa; Abstract Factory tạo một họ object liên quan (vd. `Button` + `Checkbox` cùng theme).

## Unit test

```csharp
[Theory]
[InlineData("email", typeof(EmailSender))]
[InlineData("sms", typeof(SmsSender))]
public void Create_ReturnsCorrectType(string c, Type expected) => Assert.IsType(expected, SenderFactory.Create(c));
[Fact]
public void Create_UnknownChannel_Throws() => Assert.Throws<ArgumentException>(() => SenderFactory.Create("fax"));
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

## Bài tập
Xây `PaymentGatewayFactory.Create(PaymentMethod method)` cho `IPaymentGateway` (`MomoGateway`, `VnPayGateway`, `CodGateway`):
- Không dùng `switch`: đăng ký dictionary `method → Func<IPaymentGateway>` để thêm mới không sửa factory.
- `CodGateway` chỉ cho phép đơn ≤ 5.000.000đ.
- Viết unit test trả đúng loại, phương thức chưa đăng ký ném lỗi và quy tắc COD.
