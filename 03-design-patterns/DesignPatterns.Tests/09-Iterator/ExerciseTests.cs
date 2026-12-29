using DesignPatterns.Iterator;

namespace DesignPatterns.Tests.Iterator;

public class ExerciseTests
{
    [Fact]
    public void Review_KeepsMostRecentSpellingAndLimitsResult()
    {
        var deck = new Deck();
        deck.Add("C");
        deck.Add("B");
        deck.Add("a");
        deck.Add("A");

        Assert.Equal(new[] { "A", "B" }, Review.UniqueNewestFirst(deck, 2));
    }

    [Fact]
    public void Review_ZeroLimitYieldsNothing()
    {
        var deck = new Deck();
        deck.Add("A");

        Assert.Empty(Review.UniqueNewestFirst(deck, 0));
    }

    [Fact]
    public void Review_NegativeLimitFailsWhenEnumerated()
    {
        var result = Review.UniqueNewestFirst(new Deck(), -1);

        Assert.Throws<ArgumentOutOfRangeException>(() => result.ToArray());
    }
}
