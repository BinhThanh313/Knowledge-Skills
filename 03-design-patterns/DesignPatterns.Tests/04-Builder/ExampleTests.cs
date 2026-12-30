using DesignPatterns.Builder;

namespace DesignPatterns.Tests.Builder;

public class ExampleTests
{
    [Fact]
    public void Build_KeepsQuestionOrder()
    {
        Quiz quiz = new QuizBuilder("Toán").AddQuestion("1+1?").AddQuestion("2+2?").Build();

        Assert.Equal(new[] { "1+1?", "2+2?" }, quiz.Questions);
    }

    [Fact]
    public void Build_KeepsOldQuizUnchanged()
    {
        var builder = new QuizBuilder("Toán").AddQuestion("1+1?");
        Quiz firstQuiz = builder.Build();

        builder.AddQuestion("2+2?");

        Assert.Single(firstQuiz.Questions);
    }
}
