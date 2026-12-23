# Adapter: bài tập nâng cao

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

- Code: [`Weather.cs`](Weather.cs)
- Test: [`WeatherTests.cs`](WeatherTests.cs)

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
