namespace DesignPatterns.Iterator;

public class Deck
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
        var deck = new Deck();
        deck.Add("A");
        deck.Add("B");
        deck.Add("C");

        return string.Join(" → ", deck.NewestFirst());
    }
}
