# Observer

**Nhóm:** Behavioral · **Ý định:** Khi một object (**Subject**) thay đổi trạng thái, **tự động thông báo** cho tất cả object đang theo dõi (**Observer**). Quan hệ một-nhiều.

[← Danh sách pattern](README.md)

---

## Output 1: Ví dụ thực tế, code mẫu, unit test

### Vấn đề

Khi đơn hàng được đặt, cần: gửi email, trừ kho, cộng điểm thưởng. Viết thẳng:

```csharp
public void PlaceOrder(Order order)
{
    Save(order);
    _emailService.Send(order);
    _inventory.Reduce(order);
    _loyalty.AddPoints(order);   // thêm việc mới → lại sửa hàm này
}
```

`OrderService` biết và phụ thuộc vào mọi bên liên quan (**coupling chặt**, vi phạm OCP).

### Ví dụ đời thực

**Đăng ký kênh YouTube:** kênh (subject) không cần biết bạn là ai; có video mới thì mọi người đăng ký (observer) đều nhận thông báo. Hủy đăng ký thì không nhận nữa.

### Sơ đồ

```mermaid
classDiagram
    class IOrderObserver {
        <<interface>>
        +OnOrderPlaced(Order order)
    }
    class OrderService {
        -List~IOrderObserver~ observers
        +Subscribe(IOrderObserver o)
        +Unsubscribe(IOrderObserver o)
        +PlaceOrder(Order order)
    }
    class EmailNotifier
    class InventoryUpdater
    IOrderObserver <|.. EmailNotifier
    IOrderObserver <|.. InventoryUpdater
    OrderService o--> IOrderObserver : thông báo
```

```mermaid
sequenceDiagram
    Client->>OrderService: PlaceOrder(order)
    OrderService->>EmailNotifier: OnOrderPlaced(order)
    OrderService->>InventoryUpdater: OnOrderPlaced(order)
```

### Code mẫu

```csharp
public interface IOrderObserver
{
    void OnOrderPlaced(Order order);
}

public class OrderService
{
    private readonly List<IOrderObserver> _observers = new();

    public void Subscribe(IOrderObserver o)   => _observers.Add(o);
    public void Unsubscribe(IOrderObserver o) => _observers.Remove(o);

    public void PlaceOrder(Order order)
    {
        // ... lưu đơn hàng
        foreach (var o in _observers) o.OnOrderPlaced(order);
    }
}

public class EmailNotifier : IOrderObserver
{
    public void OnOrderPlaced(Order order) => Console.WriteLine($"Email cho đơn {order.Id}");
}

public class InventoryUpdater : IOrderObserver
{
    public void OnOrderPlaced(Order order) => Console.WriteLine($"Trừ kho đơn {order.Id}");
}
```

### Unit test

```csharp
private class SpyObserver : IOrderObserver
{
    public List<Order> Received { get; } = new();
    public void OnOrderPlaced(Order order) => Received.Add(order);
}

[Fact]
public void PlaceOrder_NotifiesAllSubscribers()
{
    // Arrange
    var service = new OrderService();
    var spy1 = new SpyObserver();
    var spy2 = new SpyObserver();
    service.Subscribe(spy1);
    service.Subscribe(spy2);

    // Act
    service.PlaceOrder(new Order(Id: 1));

    // Assert
    Assert.Single(spy1.Received);
    Assert.Single(spy2.Received);
}

[Fact]
public void Unsubscribed_DoesNotReceive()
{
    var service = new OrderService();
    var spy = new SpyObserver();
    service.Subscribe(spy);
    service.Unsubscribe(spy);

    service.PlaceOrder(new Order(Id: 1));

    Assert.Empty(spy.Received);
}
```

### Ưu / nhược

| Ưu | Nhược |
|----|-------|
| Subject và observer **lỏng lẻo** (loose coupling) | Thứ tự thông báo không đảm bảo |
| Thêm observer mới không sửa subject (OCP) | Quên unsubscribe → **memory leak** |
| Đăng ký / hủy lúc chạy | Khó debug khi chuỗi thông báo dài |

**Liên hệ:** Đây là nền tảng của **event-driven**, publish/subscribe, và giao tiếp giữa các module trong Modular Monolith.

---

## Output 2: Ví dụ trong .NET

| Nơi dùng | Vai trò |
|----------|---------|
| `event` + `delegate` trong C# | Observer được tích hợp sẵn vào ngôn ngữ |
| `IObservable<T>` / `IObserver<T>` | Interface chuẩn của .NET (nền tảng của Rx.NET) |
| `INotifyPropertyChanged` | WPF/MAUI: UI tự cập nhật khi property đổi |
| `IOptionsMonitor<T>.OnChange` | Được báo khi file cấu hình thay đổi |

**C# event: cách viết Observer phổ biến nhất**

```csharp
public class OrderService
{
    public event EventHandler<Order>? OrderPlaced;   // subject

    public void PlaceOrder(Order order)
    {
        // ... lưu
        OrderPlaced?.Invoke(this, order);           // thông báo
    }
}

var service = new OrderService();
service.OrderPlaced += (sender, order) => Console.WriteLine("Gửi email");   // subscribe
service.OrderPlaced += (sender, order) => Console.WriteLine("Trừ kho");
```

**`IOptionsMonitor`: nhận thông báo khi cấu hình đổi**

```csharp
public class MyService(IOptionsMonitor<ShopSettings> monitor)
{
    public void Start() =>
        monitor.OnChange(settings => Console.WriteLine($"Cấu hình mới: {settings.Currency}"));
}
```

---

## Output 3: Bài tập nâng cao

**Đề:** Hệ thống **theo dõi giá cổ phiếu**.

**Yêu cầu:**
- [ ] `StockTicker` (subject) giữ giá của nhiều mã cổ phiếu, có `UpdatePrice(string symbol, decimal price)`.
- [ ] Observer chỉ đăng ký theo dõi **mã mình quan tâm**: `Subscribe("VNM", observer)`.
- [ ] `PriceAlert`: báo khi giá vượt ngưỡng; `PriceLogger`: ghi lại mọi thay đổi.
- [ ] Không thông báo nếu giá mới **bằng** giá cũ.
- [ ] Một observer ném exception **không được** làm các observer khác mất thông báo.
- [ ] `Subscribe` trả về `IDisposable`; `Dispose()` = hủy đăng ký.
- [ ] Unit test cho tất cả yêu cầu trên.

<details><summary>Gợi ý</summary>

- Lưu `Dictionary<string, List<IStockObserver>>`.
- Bọc lời gọi từng observer trong `try/catch`, gom lỗi lại (`AggregateException`) hoặc log.
- `Subscribe` trả về một class `Unsubscriber : IDisposable` giữ tham chiếu để gỡ observer.
</details>
