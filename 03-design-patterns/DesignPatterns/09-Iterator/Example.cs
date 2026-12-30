namespace DesignPatterns.Iterator;

public class CardList
{
    private readonly List<string> cards = new();

    public void Add(string word) => cards.Add(word);

    public IEnumerable<string> NewestFirst()
    {
        for (int i = cards.Count - 1; i >= 0; i--)
            yield return cards[i];
    }
}

public static class Example
{
    public static string Run()
    {
        var cards = new CardList();
        cards.Add("A");
        cards.Add("B");
        cards.Add("C");

        return string.Join(" → ", cards.NewestFirst());
    }
}
