using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class StockTickerTests
{
    private readonly List<Exception> _errors = [];
    private readonly StockTicker _ticker;
    private readonly PriceLogger _logger = new();

    public StockTickerTests() => _ticker = new StockTicker(_errors.Add);

    private sealed class ThrowingObserver(Exception error) : IPriceObserver
    {
        public void OnPriceChanged(PriceChange change) => throw error;
    }

    [Fact]
    public void UpdatePrice_NewPrice_NotifiesWithOldAndNewPrice()
    {
        _ticker.Subscribe("VNM", _logger);

        _ticker.UpdatePrice("VNM", 60);
        _ticker.UpdatePrice("VNM", 65);

        Assert.Equal([new("VNM", null, 60), new("VNM", 60, 65)], _logger.Changes);
    }

    [Fact]
    public void UpdatePrice_SamePrice_DoesNotNotify()
    {
        _ticker.UpdatePrice("VNM", 60);
        _ticker.Subscribe("VNM", _logger);

        _ticker.UpdatePrice("VNM", 60);

        Assert.Empty(_logger.Changes);
    }

    [Fact]
    public void UpdatePrice_OtherSymbol_DoesNotNotify()
    {
        _ticker.Subscribe("VNM", _logger);
        _ticker.UpdatePrice("FPT", 100);
        Assert.Empty(_logger.Changes);
    }

    [Fact]
    public void UpdatePrice_ObserverThrows_NotifiesOthersAndReportsError()
    {
        var error = new InvalidOperationException();
        _ticker.Subscribe("VNM", new ThrowingObserver(error));
        _ticker.Subscribe("VNM", _logger);

        _ticker.UpdatePrice("VNM", 60);

        Assert.Single(_logger.Changes);
        Assert.Same(error, Assert.Single(_errors));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UpdatePrice_NotPositive_Throws(decimal price) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => _ticker.UpdatePrice("VNM", price));

    [Fact]
    public void Dispose_CalledTwice_RemovesOnlyItsOwnSubscription()
    {
        var first = _ticker.Subscribe("VNM", _logger);
        _ticker.Subscribe("VNM", _logger);

        first.Dispose();
        first.Dispose();
        _ticker.UpdatePrice("VNM", 60);

        Assert.Single(_logger.Changes);
    }
}

public class PriceAlertTests
{
    [Theory]
    [InlineData(90, 101, true)]     // vượt ngưỡng
    [InlineData(100, 101, true)]    // từ đúng ngưỡng đi lên
    [InlineData(90, 100, false)]    // mới chạm ngưỡng
    [InlineData(101, 105, false)]   // đã ở trên, không báo lặp
    [InlineData(105, 90, false)]    // đi xuống
    public void OnPriceChanged_Threshold100_AlertsOnlyWhenCrossingUp(decimal oldPrice, decimal newPrice, bool expected)
    {
        var alerts = new List<PriceChange>();
        new PriceAlert(100, alerts.Add).OnPriceChanged(new("VNM", oldPrice, newPrice));
        Assert.Equal(expected, alerts.Count == 1);
    }

    [Fact]
    public void OnPriceChanged_FirstPriceAboveThreshold_Alerts()
    {
        var alerts = new List<PriceChange>();
        new PriceAlert(100, alerts.Add).OnPriceChanged(new("VNM", null, 101));
        Assert.Single(alerts);
    }
}
