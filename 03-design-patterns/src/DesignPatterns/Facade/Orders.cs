namespace DesignPatterns.Facade;

public sealed record Item(string Product, int Quantity);

public sealed record Cart(int CustomerId, IReadOnlyList<Item> Items, string Address, string? Coupon = null);

public sealed record PaymentResult(bool Success);

public sealed record Shipment(string TrackingCode);

public sealed record OrderResult(bool Success, string Message)
{
    public static OrderResult Ok(string trackingCode) => new(true, trackingCode);
    public static OrderResult Fail(string reason) => new(false, reason);
}

// ----- Hệ thống con: mỗi service một việc -----

public interface IInventoryService
{
    bool IsAvailable(IReadOnlyList<Item> items);
    void Reserve(IReadOnlyList<Item> items);
}

public interface IPricingService
{
    decimal Calculate(IReadOnlyList<Item> items, string? coupon);
}

public interface IPaymentService
{
    PaymentResult Charge(int customerId, decimal amount);
}

public interface IShippingService
{
    Shipment CreateShipment(string address);
}

public interface IEmailService
{
    void SendConfirmation(int customerId, string trackingCode);
}

// ----- Facade -----

/// <summary>Một cửa duy nhất để đặt hàng. Chỉ điều phối, không chứa logic của từng service.</summary>
public sealed class OrderFacade(
    IInventoryService inventory,
    IPricingService pricing,
    IPaymentService payment,
    IShippingService shipping,
    IEmailService email)
{
    public OrderResult PlaceOrder(Cart cart)
    {
        if (!inventory.IsAvailable(cart.Items)) return OrderResult.Fail("Hết hàng");

        var total = pricing.Calculate(cart.Items, cart.Coupon);
        if (!payment.Charge(cart.CustomerId, total).Success) return OrderResult.Fail("Thanh toán lỗi");

        inventory.Reserve(cart.Items);
        var shipment = shipping.CreateShipment(cart.Address);
        email.SendConfirmation(cart.CustomerId, shipment.TrackingCode);
        return OrderResult.Ok(shipment.TrackingCode);
    }
}
