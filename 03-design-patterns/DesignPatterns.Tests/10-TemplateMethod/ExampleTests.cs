using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

public class ExampleTests
{
    [Theory]
    [InlineData("  b  ", "B", 10)]
    [InlineData("A", "B", 0)]
    [InlineData(" ", " ", 0)]
    public void ChoiceGrader_ChecksAnswers(string answer, string expected, int score)
    {
        var grader = new ChoiceGrader();

        Assert.Equal(score, grader.Grade(answer, expected));
    }
}
