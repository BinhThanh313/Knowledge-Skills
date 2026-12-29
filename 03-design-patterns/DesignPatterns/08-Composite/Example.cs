namespace DesignPatterns.Composite;

public interface IContent
{
    int Minutes();
}

public class Video : IContent
{
    private readonly int minutes;

    public Video(int minutes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minutes);
        this.minutes = minutes;
    }

    public int Minutes() => minutes;
}

public class Section : IContent
{
    private readonly List<IContent> items = new();

    public void Add(IContent item) => items.Add(item);

    public int Minutes()
    {
        int total = 0;
        foreach (IContent item in items)
            total += item.Minutes();

        return total;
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
