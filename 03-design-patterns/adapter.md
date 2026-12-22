# Adapter

**Nhóm:** Structural · **Ý định:** Chuyển **interface của một class** thành **interface khác mà client mong đợi**, giúp các class không tương thích làm việc được với nhau.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Hệ thống dùng interface `ISmsSender`. Công ty chuyển sang nhà cung cấp SMS mới, thư viện của họ có API **khác hoàn toàn** và ta **không sửa được** code thư viện:

```csharp
// Interface hệ thống đang dùng ở 50 chỗ
public interface ISmsSender { bool Send(string phone, string message); }

// Thư viện bên thứ ba: tên hàm, tham số, kiểu trả về đều khác
public class SpeedSmsClient
{
    public SpeedSmsResponse SendMessage(SpeedSmsRequest request) { ... }
}
```

Sửa 50 chỗ gọi → rủi ro lớn; mai đổi nhà cung cấp lại sửa tiếp.

### Ví dụ đời thực

**Cục chuyển đổi ổ cắm** khi đi nước ngoài: phích cắm của bạn (client) không đổi, ổ điện (thư viện) không đổi, cục chuyển đổi (adapter) ở giữa làm chúng khớp nhau.

### Sơ đồ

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
    class NotificationService
    NotificationService --> ISmsSender : Client dùng Target
    ISmsSender <|.. SpeedSmsAdapter : Adapter
    SpeedSmsAdapter --> SpeedSmsClient : Adaptee
```

**Thành phần:** `Target` (interface client cần), `Adaptee` (class có sẵn, interface khác), `Adapter` (implement Target, gọi Adaptee bên trong).

### Code mẫu (Object Adapter: dùng composition)

```csharp
public class SpeedSmsAdapter(SpeedSmsClient client) : ISmsSender
{
    public bool Send(string phone, string message)
    {
        // Chuyển đổi dữ liệu vào
        var request = new SpeedSmsRequest
        {
            To = NormalizePhone(phone),     // "0901..." → "84901..."
            Content = message
        };

        var response = client.SendMessage(request);

        // Chuyển đổi dữ liệu ra
        return response.Status == "success";
    }

    private static string NormalizePhone(string phone) =>
        phone.StartsWith("0") ? "84" + phone[1..] : phone;
}

// Đăng ký: 50 chỗ gọi ISmsSender không phải sửa gì
builder.Services.AddSingleton<SpeedSmsClient>();
builder.Services.AddScoped<ISmsSender, SpeedSmsAdapter>();
```

> **Class Adapter** (kế thừa Adaptee và implement Target cùng lúc) cũng tồn tại, nhưng C# không đa kế thừa class và cách này gắn chặt hơn → ưu tiên **Object Adapter**.

### Unit test

Để test được, Adaptee nên được truy cập qua interface (hoặc dùng mock). Giả sử bọc `SpeedSmsClient` sau interface `ISpeedSmsClient`:

```csharp
private class FakeSpeedSmsClient : ISpeedSmsClient
{
    public SpeedSmsRequest? LastRequest { get; private set; }
    public string StatusToReturn { get; set; } = "success";

    public SpeedSmsResponse SendMessage(SpeedSmsRequest req)
    {
        LastRequest = req;
        return new SpeedSmsResponse { Status = StatusToReturn };
    }
}

[Fact]
public void Send_ConvertsPhoneToInternationalFormat()
{
    var fake = new FakeSpeedSmsClient();                 // Arrange
    var adapter = new SpeedSmsAdapter(fake);

    adapter.Send("0901234567", "Hi");                    // Act

    Assert.Equal("84901234567", fake.LastRequest!.To);   // Assert
}

[Theory]
[InlineData("success", true)]
[InlineData("failed",  false)]
public void Send_MapsResponseStatusToBool(string status, bool expected)
{
    var adapter = new SpeedSmsAdapter(new FakeSpeedSmsClient { StatusToReturn = status });
    Assert.Equal(expected, adapter.Send("0901234567", "Hi"));
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Dùng lại code có sẵn mà không sửa nó | Thêm một lớp trung gian |
| Tách logic chuyển đổi khỏi nghiệp vụ (SRP) | Nếu sửa được code gốc thì sửa trực tiếp đơn giản hơn |
| Đổi nhà cung cấp chỉ cần viết adapter mới (OCP) | |

**Ứng dụng kiến trúc:** Trong Clean Architecture, tầng **Infrastructure** chứa các adapter (repository, email sender, payment gateway) implement interface do tầng **Application** định nghĩa. Kiến trúc này còn gọi là **Ports and Adapters** (Hexagonal).

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Adaptee | Target |
|----------|---------|--------|
| `StreamReader` / `StreamWriter` | `Stream` (đọc/ghi **byte**) | `TextReader` / `TextWriter` (đọc/ghi **chuỗi**) |
| Logging provider (Serilog, NLog) | API riêng của Serilog | `ILogger` của .NET |
| `DbDataAdapter` (ADO.NET) | Database (lệnh SQL) | `DataSet` / `DataTable` |

**`StreamReader`**

```csharp
using Stream stream = File.OpenRead("data.txt");     // chỉ biết byte[]
using var reader = new StreamReader(stream);         // adapter: byte → string
string? line = reader.ReadLine();                    // client dùng API dạng chuỗi
```

**Serilog adapter cho `ILogger`**

```csharp
builder.Host.UseSerilog();   // code của ta vẫn dùng ILogger<T>, Serilog ở phía sau

public class OrderService(ILogger<OrderService> logger)
{
    public void Place() => logger.LogInformation("Đặt hàng");
}
```

---

## Output 3: Bài tập nâng cao

**Đề:** Hợp nhất **dữ liệu thời tiết** từ hai nhà cung cấp.

Interface hệ thống:

```csharp
public record Weather(string City, double TemperatureCelsius, string Condition);
public interface IWeatherProvider { Task<Weather> GetAsync(string city); }
```

Hai nguồn có API khác nhau:
- `OpenWeatherClient.Fetch(string q)` trả về `{ name, main: { temp_kelvin }, weather: "Clouds" }`
- `LocalWeatherService.GetByCityCode(int code)` trả về nhiệt độ **°F** và mã điều kiện số (`1` = nắng, `2` = mưa…); thành phố tra qua bảng mã.

**Yêu cầu:**
- [ ] `OpenWeatherAdapter` và `LocalWeatherAdapter` implement `IWeatherProvider`.
- [ ] Chuẩn hóa: nhiệt độ về °C (làm tròn 1 chữ số), điều kiện về tiếng Việt (`"Nhiều mây"`, `"Nắng"`, `"Mưa"`).
- [ ] Thành phố không có trong bảng mã → ném `CityNotSupportedException`.
- [ ] `FallbackWeatherProvider`: thử nguồn 1, lỗi thì dùng nguồn 2. (Đây là pattern gì? Gợi ý: nó cũng implement `IWeatherProvider` và bọc hai provider.)
- [ ] Unit test: chuyển đổi đơn vị, ánh xạ điều kiện, fallback khi nguồn 1 ném lỗi.
