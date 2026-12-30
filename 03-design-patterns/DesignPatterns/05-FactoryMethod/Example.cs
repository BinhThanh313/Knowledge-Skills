namespace DesignPatterns.FactoryMethod;

public interface IMessageSender
{
    string Send(string message);
}

public class EmailSender : IMessageSender
{
    public string Send(string message) => $"Email | {message}";
}

public class SmsSender : IMessageSender
{
    public string Send(string message) => $"SMS | {message}";
}

public abstract class SchoolNotice
{
    protected abstract IMessageSender CreateSender();

    public string Send(string message)
    {
        IMessageSender sender = CreateSender();
        return sender.Send("[Trường A] " + message);
    }
}

public class EmailNotice : SchoolNotice
{
    protected override IMessageSender CreateSender() => new EmailSender();
}

public class SmsNotice : SchoolNotice
{
    protected override IMessageSender CreateSender() => new SmsSender();
}

public static class Example
{
    public static string Run()
    {
        SchoolNotice notice = new EmailNotice();
        return notice.Send("Có lịch học mới");
    }
}
