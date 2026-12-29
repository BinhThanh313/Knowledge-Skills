namespace DesignPatterns.Strategy;

public interface IShipping
{
    int Fee(int kilograms);
}

public class StandardShipping : IShipping
{
    public int Fee(int kilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kilograms);
        return kilograms * 10_000;
    }
}

public class ExpressShipping : IShipping
{
    public int Fee(int kilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kilograms);
        return kilograms * 15_000;
    }
}

public class Checkout
{
    // Người gọi chọn cách giao. Checkout chỉ dùng quy tắc đã chọn.
    public int ShippingFee(int kilograms, IShipping shipping)
    {
        return shipping.Fee(kilograms);
    }
}

public static class Example
{
    public static string Run()
    {
        var checkout = new Checkout();
        int standard = checkout.ShippingFee(2, new StandardShipping());
        int express = checkout.ShippingFee(2, new ExpressShipping());
        return $"Đơn 2 kg • Thường {standard} đ | Nhanh {express} đ";
    }
}
