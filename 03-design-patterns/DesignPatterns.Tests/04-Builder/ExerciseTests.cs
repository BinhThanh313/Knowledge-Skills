using DesignPatterns.Builder;

namespace DesignPatterns.Tests.Builder;

public class ExerciseTests
{
    [Fact]
    public void Exam_SkipsBlankQuestionsAndTrimsSpaces()
    {
        Quiz quiz = new QuizBuilder(" Toán ")
            .AddQuestion(" A ").AddQuestion(" ").AddQuestion("B")
            .BuildExam();

        Assert.Equal("Toán", quiz.Title);
        Assert.Equal(new[] { "A", "B" }, quiz.Questions);
    }

    [Theory]
    [InlineData(" ", "A", "B")]
    [InlineData("Toán", "A", " ")]
    public void Exam_NeedsTitleAndTwoQuestions(string title, string question1, string question2)
    {
        var builder = new QuizBuilder(title).AddQuestion(question1).AddQuestion(question2);

        Assert.Throws<InvalidOperationException>(() => builder.BuildExam());
    }
}
