using System.Text;

namespace DesignPatterns.Builder;

public static class InDotNet
{
    public static string Run()
    {
        var text = new StringBuilder();
        text.Append("Đề thi ").Append("Địa lý").Append(" lớp 6");
        return text.ToString();
    }
}
