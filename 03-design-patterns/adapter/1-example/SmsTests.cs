using DesignPatterns.Adapter;

namespace DesignPatterns.Tests.Adapter;

public class SpeedSmsAdapterTests
{
    /// <summary>Adaptee giả: ghi lại request và trả status định trước, không gửi SMS thật.</summary>
    private sealed class FakeSpeedSmsClient(string status = "success") : ISpeedSmsClient
    {
        public SpeedSmsRequest? Last { get; private set; }

        public SpeedSmsResponse SendMessage(SpeedSmsRequest request)
        {
            Last = request;
            return new SpeedSmsResponse(status);
        }
    }

    // Chiều đi: tham số của Target phải thành đúng request của Adaptee.
    [Theory]
    [InlineData("0901234567")]
    [InlineData("+84901234567")]
    [InlineData("84901234567")]
    public void Send_AnyPhoneFormat_SendsInternationalPhoneAndMessage(string phone)
    {
        // Arrange
        var fake = new FakeSpeedSmsClient();
        var adapter = new SpeedSmsAdapter(fake);

        // Act
        adapter.Send(phone, "Hi");

        // Assert
        Assert.Equal(new SpeedSmsRequest("84901234567", "Hi"), fake.Last);
    }

    // Chiều về: kết quả của Adaptee phải thành đúng kết quả của Target.
    [Theory]
    [InlineData("success", true)]
    [InlineData("error", false)]
    public void Send_ClientReturnsStatus_ReturnsMatchingBool(string status, bool expected) =>
        Assert.Equal(expected, new SpeedSmsAdapter(new FakeSpeedSmsClient(status)).Send("0901234567", "Hi"));

    // Ghép thật: client cũ dùng thư viện mới mà không phải sửa.
    [Fact]
    public void SendOtp_ThroughAdapter_ReturnsTrue()
    {
        var service = new NotificationService(new SpeedSmsAdapter(new SpeedSmsClient()));
        Assert.True(service.SendOtp("0901234567", "123456"));
    }
}
