using DesignPatterns.Iterator;

namespace DesignPatterns.Tests.Iterator;

public class ExampleTests
{
    [Fact]
    public void LastCardAdded_ComesFirst()
    {
        var cards = new CardList();
        cards.Add("A");
        cards.Add("B");
        cards.Add("C");

        Assert.Equal(new[] { "C", "B", "A" }, cards.NewestFirst());
    }

    [Fact]
    public void EmptyList_NoCards()
    {
        Assert.Empty(new CardList().NewestFirst());
    }
}
