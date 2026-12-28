# Adapter: bài tập nâng cao

Hợp nhất hai nguồn thời tiết vào `WeatherProvider.get_weather(city)` trả về `Weather(city, temperature_celsius, condition)`:

| | `OpenWeatherClient.fetch(q)` | `LocalWeatherService.get_by_city_code(code)` |
| --- | --- | --- |
| Kiểu gọi | Bất đồng bộ (`async`) | Đồng bộ |
| Tra theo | Tên thành phố | Mã (`HAN`, `DAD`, `SGN`) |
| Nhiệt độ | Kelvin | °F |
| Điều kiện | Tiếng Anh | Mã số (1 đến 4) |
| Thành phố sai | Trả `None` | Không có mã để gọi |

Yêu cầu:
- Viết `OpenWeatherAdapter`, `LocalWeatherAdapter`: đổi về °C làm tròn 1 chữ số, điều kiện tiếng Việt, thành phố sai ném `CityNotSupportedError`.
- Viết `FallbackWeatherProvider` thử nguồn 1, lỗi thì dùng nguồn 2; không được nuốt lỗi của nguồn 1.
- Viết unit test đổi đơn vị, ánh xạ điều kiện và fallback.

<details>
<summary>Lời giải</summary>

- Code: [`weather.py`](weather.py)
- Test: [`test_weather.py`](../../../tests/adapter/test_weather.py)

```python
class OpenWeatherAdapter(WeatherProvider):
    _CONDITIONS = {
        "clear": _SUNNY,
        "clouds": _CLOUDY,
        "rain": _RAINY,
        "thunderstorm": _STORMY,
    }

    def __init__(self, client: OpenWeatherClient) -> None:
        self._client = client

    async def get_weather(self, city: str) -> Weather:
        response = await self._client.fetch(city)
        if response is None:
            raise CityNotSupportedError(city)
        return Weather(
            city,
            _from_kelvin(response.temp_kelvin),
            self._CONDITIONS.get(response.condition.lower(), _UNKNOWN),
        )
```

Điểm cần chú ý:
- `FallbackWeatherProvider` không phải adapter: nó nhận và trả cùng `WeatherProvider`. Viết được đơn giản như vậy vì hai adapter đã xóa hết khác biệt giữa hai nguồn.
- Dùng `Decimal` và `ROUND_HALF_UP`. Mặc định `round()` làm tròn về số chẵn: `round(Decimal("27.05"), 1)` ra 27,0 thay vì 27,1.
- Điều kiện lạ trả "Không xác định" thay vì ném lỗi, để nhà cung cấp thêm giá trị mới không làm hỏng cả kết quả.
- Fallback chỉ bắt lỗi của nguồn (mất mạng, timeout, thành phố không hỗ trợ). Bug như `AttributeError` vẫn ném ra ngoài để không bị che.
- Lỗi nguồn 1 được chuyển cho `on_primary_failed` để ghi log. Khi cả hai nguồn lỗi, client nhận lỗi của nguồn 2.
- `LocalWeatherAdapter` bọc service đồng bộ bằng hàm `async def`, nên lỗi chỉ ném ra lúc `await`, giống nguồn bất đồng bộ. Nếu service thật gọi mạng thì bọc thêm `asyncio.to_thread` để không chặn event loop.

</details>
