namespace DesignPatterns.FactoryMethod;

#region Lời giải tham khảo

public class PushSender : IMessageSender
{
    public string Send(string message)
    {
        if (message.Length > 30)
            message = message.Substring(0, 29) + "…";

        return "Push | " + message;
    }
}

public class PushNotice : SchoolNotice
{
    protected override IMessageSender CreateSender() => new PushSender();
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Hai quầy bán vé dùng chung quy trình phát hành và in mã vé: một quầy tạo vé xem phim, một quầy tạo vé ca nhạc.
public interface ITicket
{
    string Print(string code);
}

public class CinemaTicket : ITicket
{
    public string Print(string code) => $"Cinema / '{code}'"; 
}

public class ConcertTicket : ITicket 
{
    public string Print(string code) => $"Concert / '{code}'";
}

public abstract class TicketCounter
{
    protected abstract ITicket CreateTicket();

    public string Issue(string code) 
    {
        var ticket = CreateTicket();
        return $"Sale / {ticket.Print(code)}";
    }
}

public class CinemaCounter : TicketCounter
{
    protected override ITicket CreateTicket() => new CinemaTicket();
}

public class ConcertCounter : TicketCounter
{
    protected override ITicket CreateTicket() => new ConcertTicket();
}
#endregion

#region Ngày 2 – Trung bình
// Đề bài: Hệ thống xuất hóa đơn hỗ trợ PDF, Excel và HTML; mỗi trình xuất tự tạo đối tượng định dạng riêng nhưng dùng chung quy trình gắn tiêu đề và tổng kết.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Hệ thống xác thực hỗ trợ mật khẩu, OTP điện thoại và sinh trắc học; mỗi luồng tự tạo bộ kiểm tra riêng nhưng chạy chung quy trình kiểm tra khóa tài khoản, xác thực và ghi nhật ký đăng nhập.

#endregion
