namespace DesignPatterns.Iterator;

public static class Review
{
    public static IEnumerable<string> UniqueNewestFirst(Deck deck, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        if (limit == 0)
            yield break;

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string card in deck.NewestFirst())
        {
            if (seen.Add(card))
                yield return card;

            if (seen.Count == limit)
                yield break;
        }
    }
}
