namespace DesignPatterns.Builder;

public partial class QuizBuilder
{
    public Quiz BuildForExam()
    {
        var cleanQuestions = new List<string>();
        foreach (string question in questions)
        {
            if (!string.IsNullOrWhiteSpace(question))
                cleanQuestions.Add(question.Trim());
        }

        if (string.IsNullOrWhiteSpace(title) || cleanQuestions.Count < 2)
            throw new InvalidOperationException("Cần tên đề và ít nhất hai câu hỏi.");

        return new Quiz(title.Trim(), cleanQuestions.ToArray());
    }
}
