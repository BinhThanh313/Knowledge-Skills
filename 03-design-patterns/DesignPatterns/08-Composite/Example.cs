namespace DesignPatterns.Composite;

public interface ICourseItem
{
    int Minutes();
}

public class Video : ICourseItem
{
    private readonly int minutes;

    public Video(int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);
        this.minutes = minutes;
    }

    public int Minutes() => minutes;
}

public class Section : ICourseItem
{
    private readonly List<ICourseItem> items = new();

    public void Add(ICourseItem item) => items.Add(item);

    public int Minutes()
    {
        int totalMinutes = 0;
        foreach (ICourseItem item in items)
            totalMinutes += item.Minutes();

        return totalMinutes;
    }
}

public static class Example
{
    public static string Run()
    {
        var chapter = new Section();
        chapter.Add(new Video(10));

        var course = new Section();
        course.Add(new Video(5));
        course.Add(chapter);
        return $"Khóa học dài {course.Minutes()} phút";
    }
}
