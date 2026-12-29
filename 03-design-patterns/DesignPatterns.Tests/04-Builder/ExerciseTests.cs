using DesignPatterns.Builder;

namespace DesignPatterns.Tests.Builder;

public class ExerciseTests
{
    [Fact]
    public void Exam_RemovesBlankQuestionsAndTrimsText()
    {
        Quiz quiz = new QuizBuilder(" Toán ")
            .AddQuestion(" A ").AddQuestion(" ").AddQuestion("B")
            .BuildForExam();

        Assert.Equal("Toán", quiz.Title);
        Assert.Equal(new[] { "A", "B" }, quiz.Questions);
    }

    [Theory]
    [InlineData(" ", "A", "B")]
    [InlineData("Toán", "A", " ")]
    public void Exam_RejectsIncompleteDraft(string title, string first, string second)
    {
        var draft = new QuizBuilder(title).AddQuestion(first).AddQuestion(second);

        Assert.Throws<InvalidOperationException>(() => draft.BuildForExam());
    }
}
