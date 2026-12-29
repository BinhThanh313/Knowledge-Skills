using DesignPatterns.Composite;

namespace DesignPatterns.Tests.Composite;

public class ExerciseTests
{
    [Fact]
    public void Practice_ContributesAllRounds()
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
    public void Practice_RejectsInvalidInputs(int rounds, int minutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Practice(rounds, minutes));
    }
}
