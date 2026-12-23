using DesignPatterns.Facade;

namespace DesignPatterns.Tests.Facade;

public class OrderFacadeTests
{
    private static readonly Cart Cart = new(CustomerId: 7, Items: [new("Bút", 2)], Address: "Hà Nội");

    /// <summary>Giả cả hệ thống con trong một class để ghi được thứ tự gọi giữa các service.</summary>
    private sealed class FakeShop :
        IInventoryService, IPricingService, IPaymentService, IShippingService, IEmailService
    {
        public bool InStock { get; init; } = true;
        public bool PaymentSucceeds { get; init; } = true;
        public List<string> Calls { get; } = [];

        public OrderFacade CreateFacade() => new(this, this, this, this, this);

        public bool IsAvailable(IReadOnlyList<Item> items)
        {
            Calls.Add("IsAvailable");
            return InStock;
        }

        public decimal Calculate(IReadOnlyList<Item> items, string? coupon)
        {
            Calls.Add("Calculate");
            return 10_000;
        }

        public PaymentResult Charge(int customerId, decimal amount)
        {
            Calls.Add($"Charge {customerId} {amount}");
            return new PaymentResult(PaymentSucceeds);
        }

        public void Reserve(IReadOnlyList<Item> items) => Calls.Add("Reserve");

        public Shipment CreateShipment(string address)
        {
            Calls.Add($"CreateShipment {address}");
            return new Shipment("VN123");
        }

        public void SendConfirmation(int customerId, string trackingCode) =>
            Calls.Add($"SendConfirmation {customerId} {trackingCode}");
    }

    [Fact]
    public void PlaceOrder_AllServicesSucceed_CallsThemInOrder()
    {
        var shop = new FakeShop();

        var result = shop.CreateFacade().PlaceOrder(Cart);

        Assert.Equal(OrderResult.Ok("VN123"), result);
        Assert.Equal(
            ["IsAvailable", "Calculate", "Charge 7 10000", "Reserve", "CreateShipment Hà Nội", "SendConfirmation 7 VN123"],
            shop.Calls);
    }

    [Fact]
    public void PlaceOrder_OutOfStock_DoesNotCharge()
    {
        var shop = new FakeShop { InStock = false };
        Assert.False(shop.CreateFacade().PlaceOrder(Cart).Success);
        Assert.Equal(["IsAvailable"], shop.Calls);
    }

    [Fact]
    public void PlaceOrder_PaymentFails_DoesNotReserveOrShip()
    {
        var shop = new FakeShop { PaymentSucceeds = false };
        Assert.False(shop.CreateFacade().PlaceOrder(Cart).Success);
        Assert.Equal(["IsAvailable", "Calculate", "Charge 7 10000"], shop.Calls);
    }
}
