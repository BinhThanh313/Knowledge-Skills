# Adapter: ví dụ thực tế

## Vấn đề

Hệ thống gọi `ISmsSender` ở 50 chỗ, nhưng thư viện SMS mới (`SpeedSmsClient`) có API khác và không sửa được. Ví dụ đời thực: cục chuyển đổi ổ cắm khi đi nước ngoài.

![Cục chuyển đổi ổ cắm và SpeedSmsAdapter](adapter.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Client | Thiết bị có phích 2 chấu dẹt | `NotificationService` |
| Target | Kiểu ổ mà phích đó cắm vừa | `ISmsSender` |
| Adapter | Cục chuyển đổi | `SpeedSmsAdapter` |
| Adaptee | Ổ cắm Anh 3 chấu | `SpeedSmsClient` |

```csharp
public interface ISmsSender { bool Send(string phone, string message); }              // hệ thống đang dùng
public interface ISpeedSmsClient { SpeedSmsResponse SendMessage(SpeedSmsRequest request); } // thư viện mới
```

## Sơ đồ

```mermaid
classDiagram
    class ISmsSender {
        <<interface>>
        +Send(phone, message) bool
    }
    class SpeedSmsAdapter {
        -ISpeedSmsClient client
        +Send(phone, message) bool
    }
    class ISpeedSmsClient {
        <<interface>>
        +SendMessage(SpeedSmsRequest) SpeedSmsResponse
    }
    NotificationService --> ISmsSender
    ISmsSender <|.. SpeedSmsAdapter
    SpeedSmsAdapter --> ISpeedSmsClient
    ISpeedSmsClient <|.. SpeedSmsClient
```

## Code

```csharp
public sealed class SpeedSmsAdapter(ISpeedSmsClient client) : ISmsSender
{
    private const string SuccessStatus = "success";
    private const string VietnamCountryCode = "84";

    public bool Send(string phone, string message)
    {
        var response = client.SendMessage(new SpeedSmsRequest(ToInternational(phone), message));
        return response.Status == SuccessStatus;
    }

    // "0901234567" và "+84901234567" đều thành "84901234567"
    private static string ToInternational(string phone) => phone switch
    {
        ['0', .. var rest] => VietnamCountryCode + rest,
        ['+', .. var rest] => rest,
        _ => phone,
    };
}
```

Code chạy được: [`Sms.cs`](Sms.cs)

Ưu tiên Object Adapter (dùng composition) hơn Class Adapter (kế thừa Adaptee; C# không hỗ trợ đa kế thừa class).

## Unit test

Adapter chỉ làm việc chuyển đổi, nên test đúng hai chiều chuyển đổi, với Adaptee giả để không gửi SMS thật:

1. **Chiều đi**: tham số của Target thành đúng request của Adaptee (fake ghi lại request cuối).
2. **Chiều về**: kết quả của Adaptee thành đúng kết quả của Target (fake trả status định trước).

```csharp
private sealed class FakeSpeedSmsClient(string status = "success") : ISpeedSmsClient
{
    public SpeedSmsRequest? Last { get; private set; }
    public SpeedSmsResponse SendMessage(SpeedSmsRequest request) { Last = request; return new(status); }
}

[Theory]
[InlineData("0901234567")]
[InlineData("+84901234567")]
[InlineData("84901234567")]
public void Send_AnyPhoneFormat_SendsInternationalPhoneAndMessage(string phone)
{
    var fake = new FakeSpeedSmsClient();            // Arrange
    var adapter = new SpeedSmsAdapter(fake);

    adapter.Send(phone, "Hi");                      // Act

    Assert.Equal(new SpeedSmsRequest("84901234567", "Hi"), fake.Last); // Assert
}

[Theory]
[InlineData("success", true)]
[InlineData("error", false)]
public void Send_ClientReturnsStatus_ReturnsMatchingBool(string status, bool expected) =>
    Assert.Equal(expected, new SpeedSmsAdapter(new FakeSpeedSmsClient(status)).Send("0901234567", "Hi"));
```

Test đầy đủ: [`SmsTests.cs`](SmsTests.cs). Chạy riêng phần Adapter (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Adapter"
```
