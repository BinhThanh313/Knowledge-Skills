# Adapter

Nhóm: Structural. Ý định: chuyển interface của một class sang interface khác mà client cần để các class không tương thích làm việc cùng nhau.

## Vấn đề
Hệ thống gọi `ISmsSender` ở 50 chỗ, nhưng thư viện SMS mới (`SpeedSmsClient`) có API khác và không sửa được. Ví dụ đời thực: cục chuyển đổi ổ cắm khi đi nước ngoài.

```csharp
public interface ISmsSender { bool Send(string phone, string message); }
public class SpeedSmsClient { public SpeedSmsResponse SendMessage(SpeedSmsRequest req) => new(); }
```

## Sơ đồ

```mermaid
classDiagram
    class ISmsSender {
        <<interface>>
        +Send(phone, message) bool
    }
    class SpeedSmsAdapter {
        -SpeedSmsClient client
        +Send(phone, message) bool
    }
    class SpeedSmsClient {
        +SendMessage(SpeedSmsRequest) SpeedSmsResponse
    }
    NotificationService --> ISmsSender
    ISmsSender <|.. SpeedSmsAdapter
    SpeedSmsAdapter --> SpeedSmsClient
```

## Code

```csharp
public class SpeedSmsAdapter(ISpeedSmsClient client) : ISmsSender {
    public bool Send(string phone, string message) {
        var req = new SpeedSmsRequest { To = phone.StartsWith("0") ? "84" + phone[1..] : phone, Content = message };
        return client.SendMessage(req).Status == "success";
    }
}
```

Ưu tiên Object Adapter (dùng composition) hơn Class Adapter (kế thừa Adaptee; C# không hỗ trợ đa kế thừa class).

## Unit test

```csharp
private class FakeSpeedSmsClient(string status = "success") : ISpeedSmsClient {
    public SpeedSmsRequest? Last { get; private set; }
    public SpeedSmsResponse SendMessage(SpeedSmsRequest req) { Last = req; return new() { Status = status }; }
}
[Fact]
public void Send_NormalizesPhoneAndMapsStatus() {
    var fake = new FakeSpeedSmsClient("success");
    Assert.True(new SpeedSmsAdapter(fake).Send("0901234567", "Hi"));
    Assert.Equal("84901234567", fake.Last!.To);
}
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dùng lại code cũ không cần sửa; tách logic chuyển đổi (SRP) | Thêm một lớp trung gian |
| Đổi nhà cung cấp chỉ viết adapter mới (OCP) | Thừa nếu sửa được code gốc |

Không dùng khi: kiểm soát được và sửa trực tiếp được class gốc. Trong Clean Architecture, tầng Infrastructure chứa các adapter (Ports & Adapters).

## Trong .NET
- `StreamReader` / `StreamWriter`: chuyển `Stream` (byte) thành `TextReader` / `TextWriter` (chuỗi).
- Logging provider (`UseSerilog`): chuyển API riêng về `ILogger`.
- `DbDataAdapter` (ADO.NET): chuyển lệnh SQL sang `DataSet` / `DataTable`.

## Bài tập
Hợp nhất hai nguồn thời tiết vào `IWeatherProvider.GetAsync(string city)` trả về `Weather(City, TemperatureCelsius, Condition)`:
- `OpenWeatherClient.Fetch(q)` trả nhiệt độ Kelvin và condition tiếng Anh; `LocalWeatherService.GetByCityCode(code)` trả °F và mã số.
- Viết `OpenWeatherAdapter`, `LocalWeatherAdapter` (đổi về °C làm tròn 1 chữ số, điều kiện tiếng Việt; thành phố sai ném `CityNotSupportedException`).
- Viết `FallbackWeatherProvider` thử nguồn 1, lỗi thì dùng nguồn 2.
- Viết unit test đổi đơn vị, ánh xạ điều kiện và fallback.
