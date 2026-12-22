# Observer

Nhóm: Behavioral. Ý định: khi Subject đổi trạng thái, tự động báo cho mọi Observer đang đăng ký (quan hệ 1–nhiều).

## Vấn đề
`PlaceOrder` gọi thẳng email, kho, loyalty khiến `OrderService` phụ thuộc chặt vào mọi bên liên quan và vi phạm OCP mỗi khi thêm tác vụ mới. Ví dụ đời thực: đăng ký kênh YouTube để nhận thông báo video mới.

```csharp
public void PlaceOrder(Order o) { Save(o); _email.Send(o); _inventory.Reduce(o); _loyalty.AddPoints(o); }
```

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
public interface IOrderObserver { void OnOrderPlaced(Order order); }
public class OrderService {
    private readonly List<IOrderObserver> _observers = new();
    public void Subscribe(IOrderObserver o) => _observers.Add(o);
    public void Unsubscribe(IOrderObserver o) => _observers.Remove(o);
    public void PlaceOrder(Order order) { foreach (var o in _observers) o.OnOrderPlaced(order); }
}
public class EmailNotifier : IOrderObserver { public void OnOrderPlaced(Order o) => Console.WriteLine(o.Id); }
```

## Unit test

```csharp
private class SpyObserver : IOrderObserver {
    public List<Order> Received { get; } = new();
    public void OnOrderPlaced(Order o) => Received.Add(o);
}
[Fact]
public void PlaceOrder_NotifiesSubscribers_AndSkipsUnsubscribed() {
    var svc = new OrderService();
    var spy1 = new SpyObserver(); var spy2 = new SpyObserver();
    svc.Subscribe(spy1); svc.Subscribe(spy2); svc.Unsubscribe(spy2);
    svc.PlaceOrder(new Order(1));
    Assert.Single(spy1.Received); Assert.Empty(spy2.Received);
}
```

## Ưu / nhược

| Ưu | Nhược |
| --- | --- |
| Subject và observer liên kết lỏng; thêm observer không sửa subject (OCP) | Thứ tự thông báo không đảm bảo |
| Đăng ký/hủy lúc chạy; nền tảng của event-driven/pub-sub | Quên hủy dễ memory leak; khó debug chuỗi dài |

Không dùng khi: cần thứ tự thực thi nghiêm ngặt hoặc chỉ có đúng một bên nhận cố định.

## Trong .NET
- `event` + `delegate` trong C#: `public event EventHandler<Order>? OrderPlaced;`.
- `IObservable<T>` / `IObserver<T>` (Rx.NET).
- `INotifyPropertyChanged` (WPF/MAUI) và `IOptionsMonitor<T>.OnChange`.

## Bài tập
Xây `StockTicker` (Subject) giữ giá nhiều mã cổ phiếu với `UpdatePrice(string symbol, decimal price)`:
- Observer chỉ đăng ký mã quan tâm: `Subscribe("VNM", observer)` trả `IDisposable` để `Dispose()` hủy đăng ký.
- `PriceAlert` (báo vượt ngưỡng), `PriceLogger` (ghi mọi thay đổi); không báo nếu giá mới bằng giá cũ.
- Một observer ném exception không được làm mất thông báo của observer khác; viết unit test đầy đủ.
