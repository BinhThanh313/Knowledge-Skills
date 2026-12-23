# Factory Method: bài tập nâng cao

Xây `PaymentGatewayFactory.Create(PaymentMethod method)` cho `IPaymentGateway` (`MomoGateway`, `VnPayGateway`, `CodGateway`):
- Không dùng `switch`: đăng ký dictionary `method → Func<IPaymentGateway>` để thêm mới không sửa factory.
- `CodGateway` chỉ cho phép đơn ≤ 5.000.000đ.
- Viết unit test trả đúng loại, phương thức chưa đăng ký ném lỗi và quy tắc COD.

<details>
<summary>Lời giải</summary>

- Code: [`Payments.cs`](Payments.cs)
- Test: [`PaymentTests.cs`](PaymentTests.cs)

```csharp
public sealed class PaymentGatewayFactory
{
    private readonly Dictionary<PaymentMethod, Func<IPaymentGateway>> _creators = [];

    public void Register(PaymentMethod method, Func<IPaymentGateway> create) => _creators.Add(method, create);

    public IPaymentGateway Create(PaymentMethod method) =>
        _creators.TryGetValue(method, out var create)
            ? create()
            : throw new NotSupportedException($"Chưa đăng ký phương thức thanh toán {method}.");
}
```

Điểm cần chú ý:
- Factory không nhắc tới cổng cụ thể nào. Danh sách cổng nằm ở `PaymentGatewayRegistration`, nơi duy nhất phải sửa khi thêm cổng (OCP).
- Dictionary giữ `Func<IPaymentGateway>` chứ không giữ object, nên mỗi lần `Create` ra một cổng mới.
- `CodGateway` trả `Success = false` khi vượt hạn mức thay vì ném lỗi, để client dùng mọi cổng theo cùng một cách (LSP).

</details>
