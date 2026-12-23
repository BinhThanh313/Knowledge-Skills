namespace DesignPatterns.FactoryMethod;

public enum PaymentMethod
{
    Momo,
    VnPay,
    Cod,
}

public sealed record PaymentResult(bool Success, string Message);

public interface IPaymentGateway
{
    PaymentResult Pay(decimal amount);
}

// Hai cổng dưới là bản giả lập, dự án thật sẽ gọi API của nhà cung cấp.

public sealed class MomoGateway : IPaymentGateway
{
    public PaymentResult Pay(decimal amount) => new(true, "Đã thanh toán qua MoMo");
}

public sealed class VnPayGateway : IPaymentGateway
{
    public PaymentResult Pay(decimal amount) => new(true, "Đã thanh toán qua VNPay");
}

public sealed class CodGateway : IPaymentGateway
{
    public const decimal MaxAmount = 5_000_000m;

    // Trả kết quả thất bại thay vì ném lỗi, để client dùng mọi cổng theo cùng một cách (LSP).
    public PaymentResult Pay(decimal amount) =>
        amount <= MaxAmount
            ? new(true, "Thu tiền khi giao hàng")
            : new(false, "Đơn vượt hạn mức COD");
}

/// <summary>Không biết cổng cụ thể nào: thêm cổng mới chỉ cần gọi <see cref="Register"/>.</summary>
public sealed class PaymentGatewayFactory
{
    private readonly Dictionary<PaymentMethod, Func<IPaymentGateway>> _creators = [];

    public void Register(PaymentMethod method, Func<IPaymentGateway> create) => _creators.Add(method, create);

    public IPaymentGateway Create(PaymentMethod method) =>
        _creators.TryGetValue(method, out var create)
            ? create()
            : throw new NotSupportedException($"Chưa đăng ký phương thức thanh toán {method}.");
}

/// <summary>Nơi duy nhất biết các cổng cụ thể, gọi một lần khi khởi động ứng dụng.</summary>
public static class PaymentGatewayRegistration
{
    public static PaymentGatewayFactory CreateDefaultFactory()
    {
        var factory = new PaymentGatewayFactory();
        factory.Register(PaymentMethod.Momo, () => new MomoGateway());
        factory.Register(PaymentMethod.VnPay, () => new VnPayGateway());
        factory.Register(PaymentMethod.Cod, () => new CodGateway());
        return factory;
    }
}
