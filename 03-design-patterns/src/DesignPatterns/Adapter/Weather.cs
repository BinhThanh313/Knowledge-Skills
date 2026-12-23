namespace DesignPatterns.Adapter;

public sealed record Weather(string City, decimal TemperatureCelsius, string Condition);

/// <summary>Target: interface thống nhất cho mọi nguồn thời tiết.</summary>
public interface IWeatherProvider
{
    Task<Weather> GetAsync(string city);
}

public sealed class CityNotSupportedException(string city)
    : Exception($"Không hỗ trợ thành phố '{city}'.")
{
    public string City { get; } = city;
}

// ----- Adaptee 1: bất đồng bộ, độ Kelvin, điều kiện tiếng Anh, null khi không có thành phố -----

public sealed record OpenWeatherResponse(decimal TempKelvin, string Condition);

public interface IOpenWeatherClient
{
    Task<OpenWeatherResponse?> Fetch(string q);
}

// ----- Adaptee 2: đồng bộ, tra theo mã thành phố, độ Fahrenheit, điều kiện là mã số -----

public sealed record LocalWeatherReport(decimal TempFahrenheit, int ConditionCode);

public interface ILocalWeatherService
{
    LocalWeatherReport GetByCityCode(string code);
}

// ----- Adapter -----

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

    private static string ToVietnamese(string condition) => condition.ToLowerInvariant() switch
    {
        "clear" => WeatherConditions.Sunny,
        "clouds" => WeatherConditions.Cloudy,
        "rain" => WeatherConditions.Rainy,
        "thunderstorm" => WeatherConditions.Stormy,
        _ => WeatherConditions.Unknown,
    };
}

public sealed class LocalWeatherAdapter(ILocalWeatherService service) : IWeatherProvider
{
    private const int SunnyCode = 1;
    private const int CloudyCode = 2;
    private const int RainyCode = 3;
    private const int StormyCode = 4;

    private static readonly Dictionary<string, string> CityCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Hanoi"] = "HAN",
        ["Da Nang"] = "DAD",
        ["Ho Chi Minh City"] = "SGN",
    };

    public Task<Weather> GetAsync(string city)
    {
        try
        {
            return Task.FromResult(Get(city));
        }
        catch (Exception ex)
        {
            // Trả lỗi qua Task để client xử lý giống hệt các provider bất đồng bộ.
            return Task.FromException<Weather>(ex);
        }
    }

    private Weather Get(string city)
    {
        if (!CityCodes.TryGetValue(city, out var code)) throw new CityNotSupportedException(city);

        var report = service.GetByCityCode(code);
        return new Weather(
            city,
            Temperature.FromFahrenheit(report.TempFahrenheit),
            ToVietnamese(report.ConditionCode));
    }

    private static string ToVietnamese(int code) => code switch
    {
        SunnyCode => WeatherConditions.Sunny,
        CloudyCode => WeatherConditions.Cloudy,
        RainyCode => WeatherConditions.Rainy,
        StormyCode => WeatherConditions.Stormy,
        _ => WeatherConditions.Unknown,
    };
}

/// <summary>
/// Không phải adapter: nhận và trả cùng một interface. Làm được vì hai nguồn đã được adapter
/// đưa về <see cref="IWeatherProvider"/>. Nguồn 2 cũng lỗi thì ném lỗi của nguồn 2.
/// </summary>
/// <param name="onPrimaryFailed">Nhận lỗi của nguồn 1 (thường để ghi log), tránh nuốt lỗi.</param>
public sealed class FallbackWeatherProvider(
    IWeatherProvider primary,
    IWeatherProvider secondary,
    Action<Exception> onPrimaryFailed) : IWeatherProvider
{
    public async Task<Weather> GetAsync(string city)
    {
        try
        {
            return await primary.GetAsync(city);
        }
        catch (Exception ex) when (IsSourceFailure(ex))
        {
            onPrimaryFailed(ex);
            return await secondary.GetAsync(city);
        }
    }

    // HttpClient báo timeout bằng TaskCanceledException. Lỗi khác là bug nên không che.
    private static bool IsSourceFailure(Exception ex) =>
        ex is HttpRequestException or TaskCanceledException or CityNotSupportedException;
}

internal static class WeatherConditions
{
    public const string Sunny = "Nắng";
    public const string Cloudy = "Nhiều mây";
    public const string Rainy = "Mưa";
    public const string Stormy = "Dông";
    public const string Unknown = "Không xác định";
}

internal static class Temperature
{
    private const decimal AbsoluteZeroCelsius = -273.15m;
    private const decimal FreezingPointFahrenheit = 32m;
    private const decimal FahrenheitDegreesPerCelsius = 1.8m;

    public static decimal FromKelvin(decimal kelvin) => Round(kelvin + AbsoluteZeroCelsius);

    public static decimal FromFahrenheit(decimal fahrenheit) =>
        Round((fahrenheit - FreezingPointFahrenheit) / FahrenheitDegreesPerCelsius);

    private static decimal Round(decimal celsius) => Math.Round(celsius, 1, MidpointRounding.AwayFromZero);
}
