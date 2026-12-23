# Observer: bài tập nâng cao

Xây `StockTicker` (Subject) giữ giá nhiều mã cổ phiếu với `UpdatePrice(string symbol, decimal price)`:
- Observer chỉ đăng ký mã quan tâm: `Subscribe("VNM", observer)` trả `IDisposable` để `Dispose()` hủy đăng ký.
- `PriceAlert` (báo vượt ngưỡng), `PriceLogger` (ghi mọi thay đổi); không báo nếu giá mới bằng giá cũ.
- Một observer ném exception không được làm mất thông báo của observer khác; viết unit test đầy đủ.

<details>
<summary>Lời giải</summary>

- Code: [`StockTicker.cs`](StockTicker.cs)
- Test: [`StockTickerTests.cs`](StockTickerTests.cs)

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
