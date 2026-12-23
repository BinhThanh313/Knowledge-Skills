# Observer: ví dụ thực tế

## Vấn đề

`PlaceOrder` gọi thẳng email, kho, loyalty khiến `OrderService` phụ thuộc chặt vào mọi bên liên quan và vi phạm OCP mỗi khi thêm tác vụ mới. Ví dụ đời thực: đăng ký kênh YouTube để nhận thông báo video mới.

```csharp
public void PlaceOrder(Order o) { Save(o); _email.Send(o); _inventory.Reduce(o); _loyalty.AddPoints(o); }
```

![Kênh YouTube báo video mới và OrderService báo đơn mới](observer.svg)

| Vai trò | Đời thực | Trong code |
| --- | --- | --- |
| Subject | Kênh YouTube | `OrderService` |
| Observer | "Người đăng ký" | `IOrderObserver` |
| Concrete Observer | An, Bình | `EmailNotifier`, `InventoryUpdater` |

## Sơ đồ

```mermaid
classDiagram
    class IOrderObserver {
        <<interface>>
        +OnOrderPlaced(Order)
    }
    class OrderService {
        -List~IOrderObserver~ observers
        +Subscribe(IOrderObserver)
        +Unsubscribe(IOrderObserver)
        +PlaceOrder(Order)
    }
    IOrderObserver <|.. EmailNotifier
    IOrderObserver <|.. InventoryUpdater
    OrderService o--> IOrderObserver
```

## Code

```csharp
public interface IOrderObserver
{
    void OnOrderPlaced(Order order);
}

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
```

Code chạy được: [`Orders.cs`](Orders.cs)

## Unit test

Dùng spy observer chỉ ghi lại những gì nhận được, rồi kiểm tra ai được báo và ai không.

```csharp
private sealed class SpyObserver : IOrderObserver
{
    public List<Order> Received { get; } = [];
    public void OnOrderPlaced(Order order) => Received.Add(order);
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
```

Test đầy đủ: [`OrderTests.cs`](OrderTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test --filter "FullyQualifiedName~Tests.Observer"
```
