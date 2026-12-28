import asyncio
from decimal import Decimal

import pytest

from design_patterns.adapter.exercise.weather import (
    CityNotSupportedError,
    FallbackWeatherProvider,
    LocalWeatherAdapter,
    LocalWeatherReport,
    LocalWeatherService,
    OpenWeatherAdapter,
    OpenWeatherClient,
    OpenWeatherResponse,
    Weather,
    WeatherProvider,
)


def get(provider: WeatherProvider, city: str = "Hanoi") -> Weather:
    return asyncio.run(provider.get_weather(city))


class TestOpenWeatherAdapter:
    class FakeClient(OpenWeatherClient):
        def __init__(self, response: OpenWeatherResponse | None) -> None:
            self._response = response

        async def fetch(self, q: str) -> OpenWeatherResponse | None:
            return self._response

    def adapter(self, kelvin: str, condition: str) -> OpenWeatherAdapter:
        return OpenWeatherAdapter(self.FakeClient(OpenWeatherResponse(Decimal(kelvin), condition)))

    @pytest.mark.parametrize(
        ("kelvin", "expected"),
        [
            ("273.15", "0"),
            ("300.15", "27"),
            ("300.20", "27.1"),  # 27,05 làm tròn lên
            ("268.10", "-5.1"),  # -5,05 làm tròn xa số 0
        ],
    )
    def test_get_weather_kelvin_temperature_returns_rounded_celsius(self, kelvin, expected):
        assert get(self.adapter(kelvin, "Clear")).temperature_celsius == Decimal(expected)

    @pytest.mark.parametrize(
        ("condition", "expected"),
        [
            ("Clear", "Nắng"),
            ("clouds", "Nhiều mây"),
            ("Rain", "Mưa"),
            ("Thunderstorm", "Dông"),
            ("Tornado", "Không xác định"),
        ],
    )
    def test_get_weather_english_condition_returns_vietnamese(self, condition, expected):
        assert get(self.adapter("300", condition)).condition == expected

    def test_get_weather_unknown_city_raises_city_not_supported(self):
        with pytest.raises(CityNotSupportedError) as raised:
            get(OpenWeatherAdapter(self.FakeClient(None)), "Atlantis")
        assert raised.value.city == "Atlantis"


class TestLocalWeatherAdapter:
    class FakeService(LocalWeatherService):
        def __init__(self, fahrenheit: int = 86, condition_code: int = 1) -> None:
            self._report = LocalWeatherReport(Decimal(fahrenheit), condition_code)
            self.last_code: str | None = None

        def get_by_city_code(self, code: str) -> LocalWeatherReport:
            self.last_code = code
            return self._report

    @pytest.mark.parametrize(
        ("fahrenheit", "expected"), [(32, "0"), (86, "30"), (100, "37.8"), (-40, "-40")]
    )
    def test_get_weather_fahrenheit_temperature_returns_rounded_celsius(self, fahrenheit, expected):
        weather = get(LocalWeatherAdapter(self.FakeService(fahrenheit)))
        assert weather.temperature_celsius == Decimal(expected)

    @pytest.mark.parametrize(
        ("code", "expected"),
        [(1, "Nắng"), (2, "Nhiều mây"), (3, "Mưa"), (4, "Dông"), (99, "Không xác định")],
    )
    def test_get_weather_condition_code_returns_vietnamese(self, code, expected):
        assert get(LocalWeatherAdapter(self.FakeService(condition_code=code))).condition == expected

    @pytest.mark.parametrize(
        ("city", "expected_code"),
        [("Hanoi", "HAN"), ("da nang", "DAD"), ("Ho Chi Minh City", "SGN")],
    )
    def test_get_weather_supported_city_calls_service_with_city_code(self, city, expected_code):
        fake = self.FakeService()
        get(LocalWeatherAdapter(fake), city)
        assert fake.last_code == expected_code

    def test_get_weather_unknown_city_raises_without_calling_service(self):
        fake = self.FakeService()
        with pytest.raises(CityNotSupportedError):
            get(LocalWeatherAdapter(fake), "Atlantis")
        assert fake.last_code is None

    def test_get_weather_unknown_city_raises_only_when_awaited(self):
        coroutine = LocalWeatherAdapter(self.FakeService()).get_weather("Atlantis")  # chưa ném lỗi
        with pytest.raises(CityNotSupportedError):
            asyncio.run(coroutine)


class FakeProvider(WeatherProvider):
    """Trả nhiệt độ hoặc ném lỗi định trước, và đếm số lần bị gọi."""

    def __init__(self, result: int | Exception) -> None:
        self._result = result
        self.calls = 0

    async def get_weather(self, city: str) -> Weather:
        self.calls += 1
        await asyncio.sleep(0)
        if isinstance(self._result, Exception):
            raise self._result
        return Weather(city, Decimal(self._result), "Nắng")


class TestFallbackWeatherProvider:
    def test_get_weather_primary_succeeds_does_not_call_secondary(self):
        reported = []
        secondary = FakeProvider(20)

        result = get(FallbackWeatherProvider(FakeProvider(30), secondary, reported.append))

        assert result.temperature_celsius == 30
        assert secondary.calls == 0
        assert reported == []

    @pytest.mark.parametrize(
        "error",
        [ConnectionError("mất mạng"), TimeoutError("timeout"), CityNotSupportedError("Hanoi")],
        ids=lambda error: type(error).__name__,
    )
    def test_get_weather_primary_source_fails_uses_secondary_and_reports_error(self, error):
        reported = []

        result = get(FallbackWeatherProvider(FakeProvider(error), FakeProvider(20), reported.append))

        assert result.temperature_celsius == 20
        assert reported == [error]

    def test_get_weather_primary_has_bug_raises_without_calling_secondary(self):
        secondary = FakeProvider(20)
        provider = FallbackWeatherProvider(FakeProvider(AttributeError()), secondary, print)

        with pytest.raises(AttributeError):
            get(provider)
        assert secondary.calls == 0

    def test_get_weather_both_fail_raises_secondary_error_and_reports_primary(self):
        reported = []
        primary_error = ConnectionError()
        secondary = FakeProvider(CityNotSupportedError("Atlantis"))

        with pytest.raises(CityNotSupportedError):
            get(FallbackWeatherProvider(FakeProvider(primary_error), secondary, reported.append))
        assert reported == [primary_error]
