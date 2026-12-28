# Strategy trong Python

- `sorted(..., key=...)`, `min`, `max`: hàm `key` là strategy.
- `json.dumps(..., default=...)`: cách đổi kiểu mà JSON không biết.
- `concurrent.futures`: cùng một code chạy với `ThreadPoolExecutor` hoặc `ProcessPoolExecutor`.
- `logging.Handler.setFormatter`: đổi cách định dạng log.

Hàm trong Python truyền đi được như object, nên strategy chỉ có một việc và không giữ trạng thái thì viết bằng hàm là đủ.

Ví dụ: `sorted` giữ thuật toán sắp xếp, còn sắp theo cái gì là strategy truyền vào.

```python
def by_weight(order: Order) -> Decimal:
    return order.weight_kg


sorted(orders, key=by_weight)
```

Đổi hàm `default` thì cùng một ngày ra `2025-09-02` hoặc `02/09/2025` mà không sửa dữ liệu.

Test cho các ví dụ: [`test_stdlib.py`](../../../tests/strategy/test_stdlib.py)
