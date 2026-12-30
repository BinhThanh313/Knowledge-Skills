namespace DesignPatterns.Observer;

public class Course
{
    public event Action<string>? NewLesson;

    public void PostLesson(string title)
    {
        NewLesson?.Invoke(title);
    }
}

public static class Example
{
    public static string Run()
    {
        var course = new Course();
        var messages = new List<string>();
        course.NewLesson += title => messages.Add($"An nhận {title}");
        course.NewLesson += title => messages.Add($"Bình nhận {title}");

        course.PostLesson("Strategy");
        return string.Join(" | ", messages);
    }
}
