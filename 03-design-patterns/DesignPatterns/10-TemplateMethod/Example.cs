namespace DesignPatterns.TemplateMethod;

public abstract class Grader
{
    public int Grade(string answer, string expected)
    {
        string cleanAnswer = answer.Trim();
        string cleanExpected = expected.Trim();
        bool correct = Matches(cleanAnswer, cleanExpected);
        return correct ? 10 : 0;
    }

    protected abstract bool Matches(string answer, string expected);
}

public class ChoiceGrader : Grader
{
    protected override bool Matches(string answer, string expected)
    {
        return answer.Length > 0 && answer.Equals(expected, StringComparison.OrdinalIgnoreCase);
    }
}

public static class Example
{
    public static string Run()
    {
        var grader = new ChoiceGrader();
        int points = grader.Grade("  b  ", "B");
        return $"Điểm trắc nghiệm {points}/10";
    }
}
