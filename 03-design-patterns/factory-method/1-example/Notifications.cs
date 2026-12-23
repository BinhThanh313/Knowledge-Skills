namespace DesignPatterns.FactoryMethod;

public interface INotificationSender
{
    void Send(string message);
}

public sealed class EmailSender(TextWriter output) : INotificationSender
{
    public void Send(string message) => output.Write($"Email: {message}");
}

public sealed class SmsSender(TextWriter output) : INotificationSender
{
    public void Send(string message) => output.Write($"SMS: {message}");
}

/// <summary>Creator: biết khi nào cần sender, không biết sender cụ thể là gì.</summary>
public abstract class NotificationService
{
    public void Notify(string message) => CreateSender().Send(message);

    /// <summary>Factory method: lớp con quyết định tạo class nào.</summary>
    protected abstract INotificationSender CreateSender();
}

public sealed class EmailNotificationService(TextWriter output) : NotificationService
{
    protected override INotificationSender CreateSender() => new EmailSender(output);
}

public sealed class SmsNotificationService(TextWriter output) : NotificationService
{
    protected override INotificationSender CreateSender() => new SmsSender(output);
}

/// <summary>Simple Factory (không thuộc GoF): một hàm chọn class theo tham số.</summary>
public static class SenderFactory
{
    public static INotificationSender Create(string channel, TextWriter output) => channel switch
    {
        "email" => new EmailSender(output),
        "sms" => new SmsSender(output),
        _ => throw new ArgumentException($"Kênh '{channel}' không được hỗ trợ.", nameof(channel)),
    };
}
