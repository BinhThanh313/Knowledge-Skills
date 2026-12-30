namespace DesignPatterns.TemplateMethod;

public abstract class AnswerChecker
{
    public int GetScore(string answer, string rightAnswer)
    {
        string cleanAnswer = answer.Trim();
        string cleanRightAnswer = rightAnswer.Trim();
        bool correct = IsCorrect(cleanAnswer, cleanRightAnswer);
        return correct ? 10 : 0;
    }

    protected abstract bool IsCorrect(string answer, string rightAnswer);
}

public class ChoiceChecker : AnswerChecker
{
    protected override bool IsCorrect(string answer, string rightAnswer)
    {
        return answer.Length > 0 && answer.Equals(rightAnswer, StringComparison.OrdinalIgnoreCase);
    }
}

public static class Example
{
    public static string Run()
    {
        var checker = new ChoiceChecker();
        int score = checker.GetScore("  b  ", "B");
        return $"Điểm trắc nghiệm {score}/10";
    }
}
