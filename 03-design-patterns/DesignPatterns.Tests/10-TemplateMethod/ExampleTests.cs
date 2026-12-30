using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

public class ExampleTests
{
    [Theory]
    [InlineData("  b  ", "B", 10)]
    [InlineData("A", "B", 0)]
    [InlineData(" ", " ", 0)]
    public void Choice_CheckScore(string answer, string rightAnswer, int expectedScore)
    {
        var checker = new ChoiceChecker();

        Assert.Equal(expectedScore, checker.GetScore(answer, rightAnswer));
    }
}
