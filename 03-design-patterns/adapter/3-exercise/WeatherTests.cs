using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class OpenWeatherAdapterTests
{
    private sealed class FakeClient(OpenWeatherResponse? response) : IOpenWeatherClient
    {
        public Task<OpenWeatherResponse?> Fetch(string q) => Task.FromResult(response);
    }

    private static Task<Weather> Get(decimal kelvin, string condition) =>
        new OpenWeatherAdapter(new FakeClient(new(kelvin, condition))).GetAsync("Hanoi");

    [Theory]
    [InlineData(273.15, 0)]
    [InlineData(300.15, 27)]
    [InlineData(300.20, 27.1)]   // 27,05 làm tròn lên
    [InlineData(268.10, -5.1)]   // -5,05 làm tròn xa số 0
    public async Task GetAsync_KelvinTemperature_ReturnsRoundedCelsius(decimal kelvin, decimal expected) =>
        Assert.Equal(expected, (await Get(kelvin, "Clear")).TemperatureCelsius);

    [Theory]
    [InlineData("Clear", "Nắng")]
    [InlineData("clouds", "Nhiều mây")]
    [InlineData("Rain", "Mưa")]
    [InlineData("Thunderstorm", "Dông")]
    [InlineData("Tornado", "Không xác định")]
    public async Task GetAsync_EnglishCondition_ReturnsVietnamese(string condition, string expected) =>
        Assert.Equal(expected, (await Get(300m, condition)).Condition);

    [Fact]
    public async Task GetAsync_UnknownCity_ThrowsCityNotSupported()
    {
        var adapter = new OpenWeatherAdapter(new FakeClient(null));
        var ex = await Assert.ThrowsAsync<CityNotSupportedException>(() => adapter.GetAsync("Atlantis"));
        Assert.Equal("Atlantis", ex.City);
    }
}

public class LocalWeatherAdapterTests
{
    private sealed class FakeService(LocalWeatherReport report) : ILocalWeatherService
    {
        public string? LastCode { get; private set; }

        public LocalWeatherReport GetByCityCode(string code)
        {
            LastCode = code;
            return report;
        }
    }

    [Theory]
    [InlineData(32, 0)]
    [InlineData(86, 30)]
    [InlineData(100, 37.8)]
    [InlineData(-40, -40)]
    public async Task GetAsync_FahrenheitTemperature_ReturnsRoundedCelsius(decimal fahrenheit, decimal expected)
    {
        var adapter = new LocalWeatherAdapter(new FakeService(new(fahrenheit, 1)));
        Assert.Equal(expected, (await adapter.GetAsync("Hanoi")).TemperatureCelsius);
    }

    [Theory]
    [InlineData(1, "Nắng")]
    [InlineData(2, "Nhiều mây")]
    [InlineData(3, "Mưa")]
    [InlineData(4, "Dông")]
    [InlineData(99, "Không xác định")]
    public async Task GetAsync_ConditionCode_ReturnsVietnamese(int code, string expected)
    {
        var adapter = new LocalWeatherAdapter(new FakeService(new(86, code)));
        Assert.Equal(expected, (await adapter.GetAsync("Hanoi")).Condition);
    }

    [Theory]
    [InlineData("Hanoi", "HAN")]
    [InlineData("da nang", "DAD")]
    [InlineData("Ho Chi Minh City", "SGN")]
    public async Task GetAsync_SupportedCity_CallsServiceWithCityCode(string city, string expectedCode)
    {
        var fake = new FakeService(new(86, 1));
        await new LocalWeatherAdapter(fake).GetAsync(city);
        Assert.Equal(expectedCode, fake.LastCode);
    }

    [Fact]
    public async Task GetAsync_UnknownCity_ThrowsWithoutCallingService()
    {
        var fake = new FakeService(new(86, 1));
        await Assert.ThrowsAsync<CityNotSupportedException>(() => new LocalWeatherAdapter(fake).GetAsync("Atlantis"));
        Assert.Null(fake.LastCode);
    }

    [Fact]
    public void GetAsync_UnknownCity_ReturnsFaultedTask()
    {
        var task = new LocalWeatherAdapter(new FakeService(new(86, 1))).GetAsync("Atlantis");
        Assert.IsType<CityNotSupportedException>(task.Exception?.InnerException);
    }
}

public class FallbackWeatherProviderTests
{
    private sealed class FakeProvider(Func<string, Weather> get) : IWeatherProvider
    {
        public int Calls { get; private set; }

        public async Task<Weather> GetAsync(string city)
        {
            Calls++;
            await Task.Yield();
            return get(city);
        }
    }

    private static FakeProvider Returns(decimal celsius) => new(city => new Weather(city, celsius, "Nắng"));
    private static FakeProvider Throws(Exception ex) => new(_ => throw ex);

    private readonly List<Exception> _reported = [];

    private FallbackWeatherProvider Fallback(IWeatherProvider primary, IWeatherProvider secondary) =>
        new(primary, secondary, _reported.Add);

    [Fact]
    public async Task GetAsync_PrimarySucceeds_DoesNotCallSecondary()
    {
        var secondary = Returns(20);

        var result = await Fallback(Returns(30), secondary).GetAsync("Hanoi");

        Assert.Equal(30, result.TemperatureCelsius);
        Assert.Equal(0, secondary.Calls);
        Assert.Empty(_reported);
    }

    public static TheoryData<Exception> SourceFailures => new()
    {
        new HttpRequestException("mất mạng"),
        new TaskCanceledException("timeout"),
        new CityNotSupportedException("Hanoi"),
    };

    [Theory]
    [MemberData(nameof(SourceFailures))]
    public async Task GetAsync_PrimarySourceFails_UsesSecondaryAndReportsError(Exception error)
    {
        var result = await Fallback(Throws(error), Returns(20)).GetAsync("Hanoi");

        Assert.Equal(20, result.TemperatureCelsius);
        Assert.Same(error, Assert.Single(_reported));
    }

    [Fact]
    public async Task GetAsync_PrimaryHasBug_ThrowsWithoutCallingSecondary()
    {
        var secondary = Returns(20);
        var provider = Fallback(Throws(new NullReferenceException()), secondary);

        await Assert.ThrowsAsync<NullReferenceException>(() => provider.GetAsync("Hanoi"));
        Assert.Equal(0, secondary.Calls);
    }

    [Fact]
    public async Task GetAsync_BothFail_ThrowsSecondaryErrorAndReportsPrimary()
    {
        var primaryError = new HttpRequestException();
        var provider = Fallback(Throws(primaryError), Throws(new CityNotSupportedException("Atlantis")));

        await Assert.ThrowsAsync<CityNotSupportedException>(() => provider.GetAsync("Atlantis"));
        Assert.Same(primaryError, Assert.Single(_reported));
    }
}
