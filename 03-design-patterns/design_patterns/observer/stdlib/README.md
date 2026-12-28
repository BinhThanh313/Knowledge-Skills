# Observer trong Python

- `logging`: `Logger` là Subject, mỗi `Handler` là một Observer.
- `Future.add_done_callback` (`asyncio`, `concurrent.futures`), `atexit.register`.
- Signals của Django (`post_save.connect(...)`), thư viện `blinker`.

Python không có từ khóa riêng cho sự kiện; cách ngắn nhất là giữ một danh sách hàm rồi gọi lần lượt.

Ví dụ: với `Logger`, `addHandler` là subscribe và `removeHandler` là unsubscribe.

```python
def test_logger_record_logged_notifies_handler_until_removed():
    cart = logging.Logger("cart")
    handler = ListHandler()

    cart.addHandler(handler)  # Subscribe
    cart.info("Thêm bút")
    cart.removeHandler(handler)  # Unsubscribe
    cart.info("Thêm vở")

    assert handler.messages == ["Thêm bút"]
```

`asyncio.Future` cũng là Observer, và muốn hủy thì phải giữ lại đúng hàm đã đăng ký để gọi `remove_done_callback`. Bài tập bên dưới dùng cách khác: `subscribe` trả về một object có `close()` để hủy.

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/observer/test_stdlib.py)
