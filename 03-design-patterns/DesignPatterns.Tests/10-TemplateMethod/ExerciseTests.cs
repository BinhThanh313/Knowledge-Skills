using DesignPatterns.TemplateMethod;

namespace DesignPatterns.Tests.TemplateMethod;

public class ExerciseTests
{
    [Theory]
    [InlineData(" 007 ", "7", 10)]
    [InlineData("-02", "-2", 10)]
    [InlineData("12", "13", 0)]
    [InlineData("abc", "abc", 0)]
    [InlineData("", "0", 0)]
    public void Numbers_MustBeWholeAndEqual(string answer, string rightAnswer, int expectedScore)
    {
        AnswerChecker checker = new NumberChecker();

        Assert.Equal(expectedScore, checker.GetScore(answer, rightAnswer));
    }
}
