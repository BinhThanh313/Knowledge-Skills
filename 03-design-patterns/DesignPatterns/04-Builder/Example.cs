namespace DesignPatterns.Builder;

public record Quiz(string Title, IReadOnlyList<string> Questions);

public partial class QuizBuilder
{
    private readonly string title;
    private readonly List<string> questions = new();

    public QuizBuilder(string title)
    {
        this.title = title;
    }

    public QuizBuilder AddQuestion(string question)
    {
        questions.Add(question);
        return this;
    }

    public Quiz Build()
    {
        return new Quiz(title, questions.ToArray());
    }
}

public static class Example
{
    public static string Run()
    {
        Quiz geographyQuiz = new QuizBuilder("Địa lý")
            .AddQuestion("Thủ đô của Việt Nam là gì?")
            .AddQuestion("Việt Nam thuộc châu lục nào?")
            .Build();
        return $"{geographyQuiz.Title} • {geographyQuiz.Questions.Count} câu hỏi";
    }
}
