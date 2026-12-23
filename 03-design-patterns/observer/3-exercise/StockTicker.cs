namespace DesignPatterns.Observer;

/// <param name="OldPrice">null khi mã có giá lần đầu.</param>
public sealed record PriceChange(string Symbol, decimal? OldPrice, decimal NewPrice);

public interface IPriceObserver
{
    void OnPriceChanged(PriceChange change);
}

/// <summary>Subject giữ giá nhiều mã. Không dùng đồng thời từ nhiều thread.</summary>
/// <param name="onObserverFailed">Nhận lỗi do observer ném ra (thường để ghi log).</param>
public sealed class StockTicker(Action<Exception> onObserverFailed)
{
    private readonly Dictionary<string, decimal> _prices = [];
    private readonly List<Subscription> _subscriptions = [];

    public IDisposable Subscribe(string symbol, IPriceObserver observer)
    {
        var subscription = new Subscription(symbol, observer, _subscriptions);
        _subscriptions.Add(subscription);
        return subscription;
    }

    public void UpdatePrice(string symbol, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        decimal? oldPrice = _prices.TryGetValue(symbol, out var current) ? current : null;
        if (oldPrice == price) return;

        _prices[symbol] = price;
        Notify(new PriceChange(symbol, oldPrice, price));
    }

    private void Notify(PriceChange change)
    {
        foreach (var subscription in _subscriptions.Where(s => s.Symbol == change.Symbol).ToArray())
        {
            try
            {
                subscription.Observer.OnPriceChanged(change);
            }
            catch (Exception ex)
            {
                // Bắt mọi lỗi: observer là code bên ngoài, một cái hỏng không được chặn cái khác.
                onObserverFailed(ex);
            }
        }
    }

    private sealed class Subscription(string symbol, IPriceObserver observer, List<Subscription> owner) : IDisposable
    {
        public string Symbol => symbol;
        public IPriceObserver Observer => observer;

        public void Dispose() => owner.Remove(this);
    }
}

/// <summary>Báo khi giá đi từ dưới (hoặc bằng) ngưỡng lên trên ngưỡng, không báo lặp khi giá vẫn ở trên.</summary>
public sealed class PriceAlert(decimal threshold, Action<PriceChange> alert) : IPriceObserver
{
    public void OnPriceChanged(PriceChange change)
    {
        var wasAbove = change.OldPrice > threshold;
        if (!wasAbove && change.NewPrice > threshold) alert(change);
    }
}

public sealed class PriceLogger : IPriceObserver
{
    private readonly List<PriceChange> _changes = [];

    public IReadOnlyList<PriceChange> Changes => _changes;

    public void OnPriceChanged(PriceChange change) => _changes.Add(change);
}
