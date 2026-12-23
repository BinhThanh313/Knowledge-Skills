# Observer

Nhóm: Behavioral. Ý định: khi Subject đổi trạng thái, tự động báo cho mọi Observer đang đăng ký (quan hệ 1–nhiều).

## Vấn đề
`PlaceOrder` gọi thẳng email, kho, loyalty khiến `OrderService` phụ thuộc chặt vào mọi bên liên quan và vi phạm OCP mỗi khi thêm tác vụ mới. Ví dụ đời thực: đăng ký kênh YouTube để nhận thông báo video mới.

```csharp
public void PlaceOrder(Order o) { Save(o); _email.Send(o); _inventory.Reduce(o); _loyalty.AddPoints(o); }
```

![Kênh YouTube báo video mới và OrderService báo đơn mới](images/observer.svg)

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

Code chạy được: [`Observer/Orders.cs`](../src/DesignPatterns/Observer/Orders.cs)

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

Test đầy đủ: [`Observer/OrderTests.cs`](../src/DesignPatterns.Tests/Observer/OrderTests.cs). Chạy riêng phần này (từ thư mục `03-design-patterns`):

```bash
dotnet test src/DesignPatterns.sln --filter "FullyQualifiedName~Tests.Observer"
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

Ví dụ: `ObservableCollection<T>` là Subject, `+=` là Subscribe và `-=` là Unsubscribe.

```csharp
[Fact]
public void CollectionChanged_ItemAdded_NotifiesHandlerUntilUnsubscribed()
{
    var cart = new ObservableCollection<string>();
    var notifications = 0;
    void OnChanged(object? sender, EventArgs e) => notifications++;

    cart.CollectionChanged += OnChanged;    // Subscribe
    cart.Add("Bút");
    cart.CollectionChanged -= OnChanged;    // Unsubscribe
    cart.Add("Vở");

    Assert.Equal(1, notifications);
}
```

`CancellationToken.Register` cũng là Observer: nó trả về một object `Dispose()` được để hủy đăng ký, đúng kiểu mà bài tập bên dưới yêu cầu.

Test cho các ví dụ: [`Observer/DotNetObserverTests.cs`](../src/DesignPatterns.Tests/Observer/DotNetObserverTests.cs)

## Bài tập nâng cao
Xây `StockTicker` (Subject) giữ giá nhiều mã cổ phiếu với `UpdatePrice(string symbol, decimal price)`:
- Observer chỉ đăng ký mã quan tâm: `Subscribe("VNM", observer)` trả `IDisposable` để `Dispose()` hủy đăng ký.
- `PriceAlert` (báo vượt ngưỡng), `PriceLogger` (ghi mọi thay đổi); không báo nếu giá mới bằng giá cũ.
- Một observer ném exception không được làm mất thông báo của observer khác; viết unit test đầy đủ.

<details>
<summary>Lời giải</summary>

- Code: [`Observer/StockTicker.cs`](../src/DesignPatterns/Observer/StockTicker.cs)
- Test: [`Observer/StockTickerTests.cs`](../src/DesignPatterns.Tests/Observer/StockTickerTests.cs)

```csharp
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
```

Điểm cần chú ý:
- Đây là chỗ hiếm hoi nên `catch (Exception)`: observer là code bên ngoài. Lỗi vẫn được chuyển cho `onObserverFailed` để ghi log, không bị nuốt.
- `Dispose()` gỡ đúng lần đăng ký của nó. Gọi hai lần không gỡ nhầm lần đăng ký khác của cùng observer.
- `PriceAlert` chỉ báo lúc giá đi qua ngưỡng, không báo lặp khi giá vẫn ở trên.
- `StockTicker` không an toàn đa luồng; nếu nhiều thread cùng cập nhật giá thì cần `lock`.

</details>
