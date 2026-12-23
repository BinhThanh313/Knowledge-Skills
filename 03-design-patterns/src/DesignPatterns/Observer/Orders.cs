namespace DesignPatterns.Observer;

public sealed record Order(int Id, string Product, int Quantity);

public interface IOrderObserver
{
    void OnOrderPlaced(Order order);
}

/// <summary>Subject: chỉ biết <see cref="IOrderObserver"/>, không biết ai đang lắng nghe.</summary>
public sealed class OrderService
{
    private readonly List<IOrderObserver> _observers = [];

    public void Subscribe(IOrderObserver observer) => _observers.Add(observer);

    public void Unsubscribe(IOrderObserver observer) => _observers.Remove(observer);

    public void PlaceOrder(Order order)
    {
        // Duyệt trên bản sao vì observer có thể hủy đăng ký ngay khi đang được báo.
        foreach (var observer in _observers.ToArray()) observer.OnOrderPlaced(order);
    }
}

public sealed class EmailNotifier(Action<string> sendEmail) : IOrderObserver
{
    public void OnOrderPlaced(Order order) => sendEmail($"Đã nhận đơn hàng #{order.Id}");
}

public sealed class InventoryUpdater(IDictionary<string, int> stock) : IOrderObserver
{
    public void OnOrderPlaced(Order order) => stock[order.Product] -= order.Quantity;
}
