using DesignPatterns.Observer;

namespace DesignPatterns.Tests.Observer;

public class OrderServiceTests
{
    private static readonly Order Order = new(Id: 1, Product: "Bút", Quantity: 2);

    /// <summary>Spy: chỉ ghi lại những gì nhận được.</summary>
    private sealed class SpyObserver : IOrderObserver
    {
        public List<Order> Received { get; } = [];
        public void OnOrderPlaced(Order order) => Received.Add(order);
    }

    private sealed class OneTimeObserver(OrderService service) : IOrderObserver
    {
        public void OnOrderPlaced(Order order) => service.Unsubscribe(this);
    }

    [Fact]
    public void PlaceOrder_TwoSubscribers_NotifiesBoth()
    {
        var service = new OrderService();
        var first = new SpyObserver();
        var second = new SpyObserver();
        service.Subscribe(first);
        service.Subscribe(second);

        service.PlaceOrder(Order);

        Assert.Equal([Order], first.Received);
        Assert.Equal([Order], second.Received);
    }

    [Fact]
    public void PlaceOrder_AfterUnsubscribe_DoesNotNotify()
    {
        var service = new OrderService();
        var spy = new SpyObserver();
        service.Subscribe(spy);
        service.Unsubscribe(spy);

        service.PlaceOrder(Order);

        Assert.Empty(spy.Received);
    }

    [Fact]
    public void PlaceOrder_ObserverUnsubscribesItself_StillNotifiesNext()
    {
        var service = new OrderService();
        var spy = new SpyObserver();
        service.Subscribe(new OneTimeObserver(service));
        service.Subscribe(spy);

        service.PlaceOrder(Order);

        Assert.Single(spy.Received);
    }
}

public class OrderObserverTests
{
    private static readonly Order Order = new(Id: 1, Product: "Bút", Quantity: 2);

    [Fact]
    public void OnOrderPlaced_EmailNotifier_SendsOrderId()
    {
        var sent = new List<string>();
        new EmailNotifier(sent.Add).OnOrderPlaced(Order);
        Assert.Equal(["Đã nhận đơn hàng #1"], sent);
    }

    [Fact]
    public void OnOrderPlaced_InventoryUpdater_ReducesStock()
    {
        var stock = new Dictionary<string, int> { ["Bút"] = 10 };
        new InventoryUpdater(stock).OnOrderPlaced(Order);
        Assert.Equal(8, stock["Bút"]);
    }
}
