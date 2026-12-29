using DesignPatterns.Iterator;

namespace DesignPatterns.Tests.Iterator;

public class ExampleTests
{
    [Fact]
    public void NewestFirst_YieldsLastAddedCardFirst()
    {
        var deck = new Deck();
        deck.Add("A");
        deck.Add("B");
        deck.Add("C");

        Assert.Equal(new[] { "C", "B", "A" }, deck.NewestFirst());
    }

    [Fact]
    public void EmptyDeck_YieldsNothing()
    {
        Assert.Empty(new Deck().NewestFirst());
    }
}
