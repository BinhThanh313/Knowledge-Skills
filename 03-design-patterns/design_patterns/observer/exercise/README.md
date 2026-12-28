# Observer: bài tập nâng cao

Xây `StockTicker` (Subject) giữ giá nhiều mã cổ phiếu với `update_price(symbol, price)`:
- Observer chỉ đăng ký mã quan tâm: `subscribe("VNM", observer)` trả một object có `close()` để hủy đăng ký, dùng được với `with`.
- `PriceAlert` (báo vượt ngưỡng), `PriceLogger` (ghi mọi thay đổi); không báo nếu giá mới bằng giá cũ.
- Một observer ném exception không được làm mất thông báo của observer khác; viết unit test đầy đủ.

<details>
<summary>Lời giải</summary>

- Code: [`stock_ticker.py`](stock_ticker.py)
- Test: [`test_stock_ticker.py`](../../../tests/observer/test_stock_ticker.py)

```python
def _notify(self, change: PriceChange) -> None:
    # Danh sách mới, nên observer hủy đăng ký ngay khi đang được báo cũng không sao.
    for subscription in [s for s in self._subscriptions if s.symbol == change.symbol]:
        try:
            subscription.observer.on_price_changed(change)
        except Exception as error:
            # Bắt mọi lỗi: observer là code bên ngoài, một cái hỏng không được chặn cái khác.
            self._on_observer_failed(error)
```

Điểm cần chú ý:
- Đây là chỗ hiếm hoi nên `except Exception`: observer là code bên ngoài. Lỗi vẫn được chuyển cho `on_observer_failed` để ghi log, không bị nuốt.
- `close()` gỡ đúng lần đăng ký của nó. Gọi hai lần không gỡ nhầm lần đăng ký khác của cùng observer.
- `PriceAlert` chỉ báo lúc giá đi qua ngưỡng, không báo lặp khi giá vẫn ở trên.
- `StockTicker` không an toàn đa luồng; nếu nhiều thread cùng cập nhật giá thì cần `threading.Lock`.

</details>
