# Decorator: bài tập nâng cao

Hệ thống tính giá đồ uống (`Beverage` gồm `description` và `cost()`):
- Gốc: `MilkTea` (30.000đ), `Coffee` (25.000đ). Topping: `Pearl` (+5.000đ), `CheeseFoam` (+10.000đ), `ExtraShot` (+8.000đ, chỉ cho Coffee, sai thì ném lỗi).
- `SizeL` tăng 20% tổng giá hiện tại; tối đa 3 topping mỗi ly.
- Viết unit test mọi quy tắc và chứng minh `SizeL(Pearl(MilkTea))` khác `Pearl(SizeL(MilkTea))`.

Được thêm thuộc tính vào `Beverage` nếu cần để kiểm tra quy tắc topping.

<details>
<summary>Lời giải</summary>

- Code: [`beverages.py`](beverages.py)
- Test: [`test_beverages.py`](../../../tests/decorator/test_beverages.py)

```python
class Topping(Beverage):
    """Decorator gốc của mọi topping: cộng tiền, cộng mô tả và giữ giới hạn số topping."""

    MAX_TOPPINGS = 3

    name: str
    price: Decimal

    def __init__(self, inner: Beverage) -> None:
        if inner.topping_count >= self.MAX_TOPPINGS:
            raise ValueError(f"Mỗi ly tối đa {self.MAX_TOPPINGS} topping.")
        self._inner = inner

    @property
    def description(self) -> str:
        return f"{self._inner.description} + {self.name}"

    @property
    def topping_count(self) -> int:
        return self._inner.topping_count + 1

    @property
    def allows_extra_shot(self) -> bool:
        return self._inner.allows_extra_shot

    def cost(self) -> Decimal:
        return self._inner.cost() + self.price


class Pearl(Topping):
    name = "trân châu"
    price = Decimal(5_000)
```

Điểm cần chú ý:
- Quy tắc chung (cộng tiền, tối đa 3 topping) nằm ở `Topping`, mỗi topping chỉ còn tên và giá.
- `Beverage` có thêm `topping_count` và `allows_extra_shot`. Nếu kiểm tra bằng `isinstance(inner, Coffee)` thì sẽ sai ngay khi ly cà phê đã được bọc một lớp khác.
- `SizeL` tăng 20% trên những gì nó bọc: `SizeL(Pearl(MilkTea))` = 42.000đ, `Pearl(SizeL(MilkTea))` = 41.000đ.

</details>
