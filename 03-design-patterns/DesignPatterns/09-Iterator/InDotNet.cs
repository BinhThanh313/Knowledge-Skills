namespace DesignPatterns.Iterator;

public static class InDotNet
{
    public static string Run()
    {
        IEnumerable<string> cards = new List<string> { "A", "B", "C" };
        using var iterator = cards.GetEnumerator();
        var seen = new List<string>();
        while (iterator.MoveNext())
            seen.Add(iterator.Current);

        return string.Join(" → ", seen);
    }
}
