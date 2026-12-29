namespace DesignPatterns.FactoryMethod;

public interface IChannel
{
    string Send(string message);
}

public class EmailChannel : IChannel
{
    public string Send(string message) => $"Email | {message}";
}

public class SmsChannel : IChannel
{
    public string Send(string message) => $"SMS | {message}";
}

public abstract class Announcer
{
    protected abstract IChannel CreateChannel();

    public string Announce(string message)
    {
        IChannel channel = CreateChannel();
        return channel.Send("[Trường A] " + message);
    }
}

public class EmailAnnouncer : Announcer
{
    protected override IChannel CreateChannel() => new EmailChannel();
}

public class SmsAnnouncer : Announcer
{
    protected override IChannel CreateChannel() => new SmsChannel();
}

public static class Example
{
    public static string Run()
    {
        Announcer announcer = new EmailAnnouncer();
        return announcer.Announce("Có lịch học mới");
    }
}
