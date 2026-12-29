using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class ExampleTests
{
    [Fact]
    public void StandardShipping_TwoKilograms_Costs20000()
    {
        // Arrange • Chuẩn bị
        var checkout = new Checkout();
        var shipping = new StandardShipping();

        // Act • Thực hiện
        int fee = checkout.ShippingFee(2, shipping);

        // Assert • Kiểm tra
        Assert.Equal(20_000, fee);
    }

    [Fact]
    public void ExpressShipping_TwoKilograms_Costs30000()
    {
        var checkout = new Checkout();

        int fee = checkout.ShippingFee(2, new ExpressShipping());

        Assert.Equal(30_000, fee);
    }
}
