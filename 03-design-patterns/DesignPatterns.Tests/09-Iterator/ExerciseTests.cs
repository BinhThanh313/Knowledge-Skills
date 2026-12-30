using DesignPatterns.Iterator;

namespace DesignPatterns.Tests.Iterator;

public class ExerciseTests
{
    [Fact]
    public void Review_UsesLatestSpellingAndLimit()
    {
        var cards = new CardList();
        cards.Add("C");
        cards.Add("B");
        cards.Add("a");
        cards.Add("A");

        Assert.Equal(new[] { "A", "B" }, Review.GetCardsWithoutRepeats(cards, 2));
    }

    [Fact]
    public void ZeroLimit_NoCards()
    {
        var cards = new CardList();
        cards.Add("A");

        Assert.Empty(Review.GetCardsWithoutRepeats(cards, 0));
    }

    [Fact]
    public void NegativeLimit_ThrowsWhenReadingCards()
    {
        var result = Review.GetCardsWithoutRepeats(new CardList(), -1);

        Assert.Throws<ArgumentOutOfRangeException>(() => result.ToArray());
    }
}
