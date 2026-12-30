namespace DesignPatterns.Iterator;

public static class InDotNet
{
    public static string Run()
    {
        IEnumerable<string> cards = new List<string> { "A", "B", "C" };
        using var iterator = cards.GetEnumerator();
        var seenCards = new List<string>();
        while (iterator.MoveNext())
            seenCards.Add(iterator.Current);

        return string.Join(" → ", seenCards);
    }
}
