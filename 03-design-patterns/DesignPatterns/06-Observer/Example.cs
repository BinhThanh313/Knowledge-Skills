namespace DesignPatterns.Observer;

public class Course
{
    public event Action<string>? LessonPublished;

    public void Publish(string title)
    {
        LessonPublished?.Invoke(title);
    }
}

public static class Example
{
    public static string Run()
    {
        var course = new Course();
        var messages = new List<string>();
        course.LessonPublished += title => messages.Add($"An nhận {title}");
        course.LessonPublished += title => messages.Add($"Bình nhận {title}");

        course.Publish("Strategy");
        return string.Join(" | ", messages);
    }
}
