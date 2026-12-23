# Observer trong .NET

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

Test cho các ví dụ: [`DotNetObserverTests.cs`](DotNetObserverTests.cs)
