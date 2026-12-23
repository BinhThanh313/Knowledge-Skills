# Adapter

Nhóm: Structural. Ý định: chuyển interface của một class sang interface khác mà client cần để các class không tương thích làm việc cùng nhau.

## Vấn đề
Hệ thống gọi `ISmsSender` ở 50 chỗ, nhưng thư viện SMS mới (`SpeedSmsClient`) có API khác và không sửa được. Ví dụ đời thực: cục chuyển đổi ổ cắm khi đi nước ngoài.

![Cục chuyển đổi ổ cắm và SpeedSmsAdapter](images/adapter.svg)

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

Code chạy được: [`Adapter/Sms.cs`](../src/DesignPatterns/Adapter/Sms.cs)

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

Test đầy đủ: [`Adapter/SmsTests.cs`](../src/DesignPatterns.Tests/Adapter/SmsTests.cs). Chạy riêng phần Adapter (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Adapter"
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Dùng lại code cũ không cần sửa; tách logic chuyển đổi (SRP) | Thêm một lớp trung gian |
| Đổi nhà cung cấp chỉ viết adapter mới (OCP) | Thừa nếu sửa được code gốc |

Không dùng khi: kiểm soát được và sửa trực tiếp được class gốc. Trong Clean Architecture, tầng Infrastructure chứa các adapter (Ports & Adapters).

## Trong .NET

| Adapter | Adaptee (đang có) | Target (client cần) |
| --- | --- | --- |
| `StreamReader` | `Stream` (byte) | `TextReader` (chuỗi) |
| `Comparer<T>.Create` | Lambda `Comparison<T>` | `IComparer<T>` |
| Logging provider (Serilog, NLog) | API riêng của thư viện | `ILogger` |
| `DbDataAdapter` (ADO.NET) | Lệnh SQL và kết quả từ database | `DataSet` / `DataTable` |

Ví dụ 1, `StreamReader`: `CountLines` chỉ biết `TextReader`, nhưng đọc được file, mạng hay bộ nhớ vì mọi `Stream` đều bọc được.

```csharp
int CountLines(TextReader reader) { /* gọi reader.ReadLine() đến khi null */ }

using var bytes = new MemoryStream(Encoding.UTF8.GetBytes("Hà Nội\nĐà Nẵng"));
using var reader = new StreamReader(bytes, Encoding.UTF8);
CountLines(reader); // 2
```

Ví dụ 2, `Comparer<T>.Create`: `SortedSet` đòi `IComparer<string>`, ta chỉ có lambda.

```csharp
var set = new SortedSet<string>(Comparer<string>.Create((a, b) => a.Length.CompareTo(b.Length)));
```

Ví dụ 3, tự viết adapter cho kiểu của .NET: [`DelegateTextWriter`](../src/DesignPatterns/Adapter/DelegateTextWriter.cs) kế thừa `TextWriter` và đẩy từng dòng vào một `Action<string>`. Nhờ đó đưa được output của `Console` vào kết quả test xUnit mà không sửa code đang gọi `Console.WriteLine`:

```csharp
Console.SetOut(new DelegateTextWriter(testOutputHelper.WriteLine));
```

Test cho cả ba ví dụ: [`Adapter/DotNetAdapterTests.cs`](../src/DesignPatterns.Tests/Adapter/DotNetAdapterTests.cs)

## Bài tập nâng cao

Hợp nhất hai nguồn thời tiết vào `IWeatherProvider.GetAsync(string city)` trả về `Weather(City, TemperatureCelsius, Condition)`:

| | `IOpenWeatherClient.Fetch(q)` | `ILocalWeatherService.GetByCityCode(code)` |
| --- | --- | --- |
| Kiểu gọi | Bất đồng bộ | Đồng bộ |
| Tra theo | Tên thành phố | Mã (`HAN`, `DAD`, `SGN`) |
| Nhiệt độ | Kelvin | °F |
| Điều kiện | Tiếng Anh | Mã số (1 đến 4) |
| Thành phố sai | Trả `null` | Không có mã để gọi |

Yêu cầu:
- Viết `OpenWeatherAdapter`, `LocalWeatherAdapter`: đổi về °C làm tròn 1 chữ số, điều kiện tiếng Việt, thành phố sai ném `CityNotSupportedException`.
- Viết `FallbackWeatherProvider` thử nguồn 1, lỗi thì dùng nguồn 2; không được nuốt lỗi của nguồn 1.
- Viết unit test đổi đơn vị, ánh xạ điều kiện và fallback.

<details>
<summary>Lời giải</summary>

- Code: [`Adapter/Weather.cs`](../src/DesignPatterns/Adapter/Weather.cs)
- Test: [`Adapter/WeatherTests.cs`](../src/DesignPatterns.Tests/Adapter/WeatherTests.cs)

```csharp
public sealed class OpenWeatherAdapter(IOpenWeatherClient client) : IWeatherProvider
{
    public async Task<Weather> GetAsync(string city)
    {
        var response = await client.Fetch(city) ?? throw new CityNotSupportedException(city);
        return new Weather(
            city,
            Temperature.FromKelvin(response.TempKelvin),
            ToVietnamese(response.Condition));
    }
}
```

Điểm cần chú ý:
- `FallbackWeatherProvider` không phải adapter: nó nhận và trả cùng `IWeatherProvider`. Viết được đơn giản như vậy vì hai adapter đã xóa hết khác biệt giữa hai nguồn.
- Dùng `decimal` và `MidpointRounding.AwayFromZero`. Mặc định `Math.Round` làm tròn về số chẵn: 27,05 thành 27,0 thay vì 27,1.
- Điều kiện lạ trả "Không xác định" thay vì ném lỗi, để nhà cung cấp thêm giá trị mới không làm hỏng cả kết quả.
- Fallback chỉ bắt lỗi của nguồn (mất mạng, timeout, thành phố không hỗ trợ). Bug như `NullReferenceException` vẫn ném ra ngoài để không bị che.
- Lỗi nguồn 1 được chuyển cho `onPrimaryFailed` để ghi log. Khi cả hai nguồn lỗi, client nhận lỗi của nguồn 2.
- `LocalWeatherAdapter` bọc service đồng bộ, nên trả lỗi bằng `Task.FromException` để client xử lý giống nguồn bất đồng bộ.

</details>
