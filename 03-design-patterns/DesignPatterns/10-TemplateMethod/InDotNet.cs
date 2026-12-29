using System.Collections.ObjectModel;

namespace DesignPatterns.TemplateMethod;

public class LessonNames : Collection<string>
{
    protected override void InsertItem(int index, string item)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(item);
        base.InsertItem(index, item.Trim());
    }
}

public static class InDotNet
{
    public static string Run()
    {
        var titles = new LessonNames();
        titles.Add("  Template Method  ");
        return $"Tên đã lưu [{titles[0]}]";
    }
}
