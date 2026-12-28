from abc import ABC, abstractmethod
from collections.abc import Callable
from dataclasses import dataclass
from decimal import ROUND_HALF_UP, Decimal


@dataclass(frozen=True)
class Weather:
    city: str
    temperature_celsius: Decimal
    condition: str


class WeatherProvider(ABC):
    """Target: interface thống nhất cho mọi nguồn thời tiết."""

    @abstractmethod
    async def get_weather(self, city: str) -> Weather: ...


class CityNotSupportedError(Exception):
    def __init__(self, city: str) -> None:
        super().__init__(f"Không hỗ trợ thành phố '{city}'.")
        self.city = city


# ----- Adaptee 1: bất đồng bộ, độ Kelvin, điều kiện tiếng Anh, None khi không có thành phố -----


@dataclass(frozen=True)
class OpenWeatherResponse:
    temp_kelvin: Decimal
    condition: str


class OpenWeatherClient(ABC):
    @abstractmethod
    async def fetch(self, q: str) -> OpenWeatherResponse | None: ...


# ----- Adaptee 2: đồng bộ, tra theo mã thành phố, độ Fahrenheit, điều kiện là mã số -----


@dataclass(frozen=True)
class LocalWeatherReport:
    temp_fahrenheit: Decimal
    condition_code: int


class LocalWeatherService(ABC):
    @abstractmethod
    def get_by_city_code(self, code: str) -> LocalWeatherReport: ...


# ----- Phần dùng chung của hai adapter -----

_SUNNY = "Nắng"
_CLOUDY = "Nhiều mây"
_RAINY = "Mưa"
_STORMY = "Dông"
_UNKNOWN = "Không xác định"

_ABSOLUTE_ZERO_CELSIUS = Decimal("-273.15")
_FREEZING_POINT_FAHRENHEIT = Decimal(32)
_FAHRENHEIT_DEGREES_PER_CELSIUS = Decimal("1.8")


def _from_kelvin(kelvin: Decimal) -> Decimal:
    return _round(kelvin + _ABSOLUTE_ZERO_CELSIUS)


def _from_fahrenheit(fahrenheit: Decimal) -> Decimal:
    return _round((fahrenheit - _FREEZING_POINT_FAHRENHEIT) / _FAHRENHEIT_DEGREES_PER_CELSIUS)


def _round(celsius: Decimal) -> Decimal:
    return celsius.quantize(Decimal("0.1"), rounding=ROUND_HALF_UP)


# ----- Adapter -----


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


class LocalWeatherAdapter(WeatherProvider):
    _CONDITIONS = {1: _SUNNY, 2: _CLOUDY, 3: _RAINY, 4: _STORMY}
    _CITY_CODES = {"hanoi": "HAN", "da nang": "DAD", "ho chi minh city": "SGN"}

    def __init__(self, service: LocalWeatherService) -> None:
        self._service = service

    async def get_weather(self, city: str) -> Weather:
        code = self._CITY_CODES.get(city.lower())
        if code is None:
            raise CityNotSupportedError(city)

        report = self._service.get_by_city_code(code)
        return Weather(
            city,
            _from_fahrenheit(report.temp_fahrenheit),
            self._CONDITIONS.get(report.condition_code, _UNKNOWN),
        )


class FallbackWeatherProvider(WeatherProvider):
    """Thử nguồn 1, lỗi thì dùng nguồn 2. Nguồn 2 cũng lỗi thì ném lỗi của nguồn 2.

    Không phải adapter: nhận và trả cùng một interface. Làm được vì hai nguồn đã được adapter
    đưa về WeatherProvider. on_primary_failed nhận lỗi của nguồn 1 (thường để ghi log).
    """

    # Lỗi khác là bug nên không che.
    _SOURCE_FAILURES = (ConnectionError, TimeoutError, CityNotSupportedError)

    def __init__(
        self,
        primary: WeatherProvider,
        secondary: WeatherProvider,
        on_primary_failed: Callable[[Exception], object],
    ) -> None:
        self._primary = primary
        self._secondary = secondary
        self._on_primary_failed = on_primary_failed

    async def get_weather(self, city: str) -> Weather:
        try:
            return await self._primary.get_weather(city)
        except self._SOURCE_FAILURES as error:
            self._on_primary_failed(error)
        return await self._secondary.get_weather(city)
