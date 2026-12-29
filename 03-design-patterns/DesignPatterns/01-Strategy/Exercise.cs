namespace DesignPatterns.Strategy;

public class CappedShipping : IShipping
{
    public int Fee(int kilograms)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kilograms);
        return (int)Math.Min(kilograms * 12_000L, 40_000);
    }
}
