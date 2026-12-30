using DesignPatterns.Strategy;

namespace DesignPatterns.Tests.Strategy;

public class ExampleTests
{
    [Fact]
    public void NormalDelivery_2kg_Costs20000()
    {
        // Arrange • Chuẩn bị
        var order = new Order();
        var delivery = new NormalDelivery();

        // Act • Thực hiện
        int fee = order.GetDeliveryPrice(2, delivery);

        // Assert • Kiểm tra
        Assert.Equal(20_000, fee);
    }

    [Fact]
    public void FastDelivery_2kg_Costs30000()
    {
        var order = new Order();

        int fee = order.GetDeliveryPrice(2, new FastDelivery());

        Assert.Equal(30_000, fee);
    }
}
