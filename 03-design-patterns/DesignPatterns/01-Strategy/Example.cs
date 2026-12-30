namespace DesignPatterns.Strategy;

public interface IDelivery
{
    int GetPrice(int kg);
}

public class NormalDelivery : IDelivery
{
    public int GetPrice(int kg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kg);
        return kg * 10_000;
    }
}

public class FastDelivery : IDelivery
{
    public int GetPrice(int kg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kg);
        return kg * 15_000;
    }
}

public class Order
{
    // Đơn hàng dùng cách giao mà khách đã chọn.
    public int GetDeliveryPrice(int kg, IDelivery delivery)
    {
        return delivery.GetPrice(kg);
    }
}

public static class Example
{
    public static string Run()
    {
        var order = new Order();
        int normalPrice = order.GetDeliveryPrice(2, new NormalDelivery());
        int fastPrice = order.GetDeliveryPrice(2, new FastDelivery());
        return $"Đơn 2 kg • Thường {normalPrice} đ | Nhanh {fastPrice} đ";
    }
}
