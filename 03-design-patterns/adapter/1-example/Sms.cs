namespace DesignPatterns.Adapter;

/// <summary>Target: interface mà hệ thống đang dùng ở khắp nơi.</summary>
public interface ISmsSender
{
    bool Send(string phone, string message);
}

/// <summary>Client: chỉ biết <see cref="ISmsSender"/>, không biết nhà cung cấp nào đứng sau.</summary>
public sealed class NotificationService(ISmsSender sms)
{
    public bool SendOtp(string phone, string otp) => sms.Send(phone, $"Ma OTP cua ban la {otp}");
}

// ----- Thư viện bên thứ ba (giả lập): coi như không sửa được -----

public sealed record SpeedSmsRequest(string To, string Content);

public sealed record SpeedSmsResponse(string Status);

public interface ISpeedSmsClient
{
    SpeedSmsResponse SendMessage(SpeedSmsRequest request);
}

/// <summary>Adaptee: chỉ nhận số dạng 84xxxxxxxxx, trả kết quả bằng chuỗi.</summary>
public sealed class SpeedSmsClient : ISpeedSmsClient
{
    public SpeedSmsResponse SendMessage(SpeedSmsRequest request) =>
        new(request.To.StartsWith("84") ? "success" : "error");
}

// ----- Adapter -----

/// <summary>Adapter: đổi lời gọi <see cref="ISmsSender"/> thành lời gọi <see cref="ISpeedSmsClient"/>.</summary>
public sealed class SpeedSmsAdapter(ISpeedSmsClient client) : ISmsSender
{
    private const string SuccessStatus = "success";
    private const string VietnamCountryCode = "84";

    public bool Send(string phone, string message)
    {
        var response = client.SendMessage(new SpeedSmsRequest(ToInternational(phone), message));
        return response.Status == SuccessStatus;
    }

    private static string ToInternational(string phone) => phone switch
    {
        ['0', .. var rest] => VietnamCountryCode + rest,
        ['+', .. var rest] => rest,
        _ => phone,
    };
}
