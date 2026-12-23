using DesignPatterns.ChainOfResponsibility;

namespace DesignPatterns.Tests.ChainOfResponsibility;

public class ApproverTests
{
    [Theory]
    [InlineData(1_000_000, "Trưởng nhóm")]
    [InlineData(1_000_001, "Trưởng phòng")]
    [InlineData(10_000_000, "Trưởng phòng")]
    [InlineData(50_000_000, "Giám đốc")]
    [InlineData(50_000_001, "Từ chối")]
    public void Handle_FullChain_RoutesToFirstApproverWithinLimit(decimal amount, string expected)
    {
        var chain = new TeamLead();
        chain.SetNext(new Manager()).SetNext(new Director());

        Assert.Equal(expected, chain.Handle(amount));
    }

    [Fact]
    public void Handle_NoNextApprover_IsRejected() =>
        Assert.Equal(Approver.Rejected, new TeamLead().Handle(1_000_001));

    // Mắc xích đứng riêng vẫn chạy được, và lắp sai thứ tự cho kết quả sai.
    [Fact]
    public void Handle_WrongOrder_SkipsLowerApprover()
    {
        var chain = new Director();
        chain.SetNext(new TeamLead());
        Assert.Equal("Giám đốc", chain.Handle(500_000));
    }
}
