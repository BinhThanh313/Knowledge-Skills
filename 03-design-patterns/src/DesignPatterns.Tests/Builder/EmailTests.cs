using DesignPatterns.Builder;

namespace DesignPatterns.Tests.Builder;

public class EmailBuilderTests
{
    [Fact]
    public void Build_AllSteps_SetsEveryProperty()
    {
        var email = new EmailBuilder()
            .To("a@x.com").Cc("b@x.com").Cc("c@x.com")
            .Subject("Báo cáo").Body("Nội dung").HighPriority()
            .Build();

        Assert.Equal("a@x.com", email.To);
        Assert.Equal(["b@x.com", "c@x.com"], email.Cc);
        Assert.Equal("Báo cáo", email.Subject);
        Assert.Equal("Nội dung", email.Body);
        Assert.True(email.IsHighPriority);
    }

    [Fact]
    public void Build_OnlyRecipient_UsesDefaults()
    {
        var email = new EmailBuilder().To("a@x.com").Build();
        Assert.Equal(EmailBuilder.DefaultSubject, email.Subject);
        Assert.Empty(email.Cc);
        Assert.False(email.IsHighPriority);
    }

    [Fact]
    public void Build_WithoutRecipient_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new EmailBuilder().Subject("Hi").Build());

    [Fact]
    public void Build_BuilderReused_DoesNotChangeEarlierEmail()
    {
        var builder = new EmailBuilder().To("a@x.com");
        var first = builder.Build();
        builder.Cc("b@x.com");
        Assert.Empty(first.Cc);
    }
}
