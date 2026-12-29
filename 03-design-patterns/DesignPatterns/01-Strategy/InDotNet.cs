namespace DesignPatterns.Strategy;

public static class InDotNet
{
    public static string Run()
    {
        var prices = new List<int> { 20, 10, 30 };
        prices.Sort((a, b) => a.CompareTo(b));
        string ascending = string.Join(", ", prices);

        prices.Sort((a, b) => b.CompareTo(a));
        string descending = string.Join(", ", prices);
        return $"Tăng dần [{ascending}] | Giảm dần [{descending}]";
    }
}
