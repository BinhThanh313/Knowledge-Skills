namespace DesignPatterns.TemplateMethod;

public class NumberGrader : Grader
{
    protected override bool Matches(string answer, string expected)
    {
        return int.TryParse(answer, out int actualNumber)
            && int.TryParse(expected, out int expectedNumber)
            && actualNumber == expectedNumber;
    }
}
