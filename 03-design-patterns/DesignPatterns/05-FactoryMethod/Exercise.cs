namespace DesignPatterns.FactoryMethod;

public class PushChannel : IChannel
{
    public string Send(string message)
    {
        if (message.Length > 30)
            message = message.Substring(0, 29) + "…";

        return "Push | " + message;
    }
}

public class PushAnnouncer : Announcer
{
    protected override IChannel CreateChannel() => new PushChannel();
}
