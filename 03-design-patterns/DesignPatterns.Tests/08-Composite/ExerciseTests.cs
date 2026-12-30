using DesignPatterns.Composite;

namespace DesignPatterns.Tests.Composite;

public class ExerciseTests
{
    [Fact]
    public void Practice_AddsTimeForAllRounds()
    {
        var chapter = new Section();
        chapter.Add(new Video(5));
        chapter.Add(new Practice(3, 4));

        Assert.Equal(17, chapter.Minutes());
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(2, 0)]
    [InlineData(-1, 4)]
    public void Practice_NeedsPositiveRoundsAndMinutes(int rounds, int minutesPerRound)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Practice(rounds, minutesPerRound));
    }
}
