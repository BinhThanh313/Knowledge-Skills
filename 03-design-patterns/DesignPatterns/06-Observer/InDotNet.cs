using System.ComponentModel;

namespace DesignPatterns.Observer;

public class LessonProgress : INotifyPropertyChanged
{
    private int percent;
    public event PropertyChangedEventHandler? PropertyChanged;

    public int Percent
    {
        get => percent;
        set
        {
            if (percent == value)
                return;

            percent = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Percent)));
        }
    }
}

public static class InDotNet
{
    public static string Run()
    {
        var progress = new LessonProgress();
        int notifications = 0;
        progress.PropertyChanged += (sender, args) => notifications++;
        progress.Percent = 80;
        progress.Percent = 80;
        return $"Tiến độ {progress.Percent}% | Số lần báo thay đổi {notifications}";
    }
}
