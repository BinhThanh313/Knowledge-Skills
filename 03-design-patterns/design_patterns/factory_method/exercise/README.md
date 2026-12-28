# Factory Method: bài tập nâng cao

Xây `PaymentGatewayFactory.create(method: PaymentMethod)` cho `PaymentGateway` (`MomoGateway`, `VnPayGateway`, `CodGateway`):
- Không dùng `if`/`match`: đăng ký dictionary `method → hàm tạo cổng` để thêm mới không sửa factory.
- `CodGateway` chỉ cho phép đơn ≤ 5.000.000đ.
- Viết unit test trả đúng loại, phương thức chưa đăng ký ném lỗi và quy tắc COD.

<details>
<summary>Lời giải</summary>

- Code: [`payments.py`](payments.py)
- Test: [`test_payments.py`](../../../tests/factory_method/test_payments.py)

```python
class PaymentGatewayFactory:
    """Không biết cổng cụ thể nào: thêm cổng mới chỉ cần gọi register."""

    def __init__(self) -> None:
        self._creators: dict[PaymentMethod, Callable[[], PaymentGateway]] = {}

    def register(self, method: PaymentMethod, create: Callable[[], PaymentGateway]) -> None:
        if method in self._creators:
            raise ValueError(f"Phương thức thanh toán {method.name} đã được đăng ký.")
        self._creators[method] = create

    def create(self, method: PaymentMethod) -> PaymentGateway:
        if method not in self._creators:
            raise LookupError(f"Chưa đăng ký phương thức thanh toán {method.name}.")
        return self._creators[method]()
```

Điểm cần chú ý:
- Factory không nhắc tới cổng cụ thể nào. Danh sách cổng nằm ở `create_default_factory`, nơi duy nhất phải sửa khi thêm cổng (OCP).
- Dictionary giữ hàm tạo chứ không giữ object, nên mỗi lần `create` ra một cổng mới. Class gọi được như hàm, nên viết `register(PaymentMethod.MOMO, MomoGateway)` là đủ, không cần `lambda`.
- `CodGateway` trả `success=False` khi vượt hạn mức thay vì ném lỗi, để client dùng mọi cổng theo cùng một cách (LSP).

</details>
