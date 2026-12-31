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

#region Ngày 1 – Cơ bản (Bài thêm)
// Đề bài: Hai chuồng thú dùng chung quy trình gọi tên thú cưng: một chuồng nuôi chó, một chuồng nuôi mèo.
public interface IPet
{
    string Speak(string name);
}
public class Dog: IPet
{
    public string Speak(string name) => $"Dog: {name}";
}
public class Cat: IPet
{
    public string Speak(string name) => $"Cat: {name}";
}
public abstract class PetHouse
{
    protected abstract IPet CreatePet();

    public string Call(string name) => CreatePet().Speak(name);
}
public class DogHouse : PetHouse
{
    protected override IPet CreatePet() => new Dog();
}
public class CatHouse : PetHouse
{
    protected override IPet CreatePet() => new Cat();
}
#endregion

#region Ngày 1 – Cơ bản (Bài thêm 2)
// Đề bài: Hai gara dùng chung quy trình xuất xe theo biển số: một gara tạo xe máy, một gara tạo ô tô.
public interface IVihicle
{
    string Plate(string code);
}
public class Bike: IVihicle {
    public string Plate(string code) => $"Bike: {code}";
}
public class Car: IVihicle {
    public string Plate(string code) => $"Car: {code}";
}
public abstract class Gara 
{
    protected abstract IVihicle CreateVehicle();

    public string Call(string code) => CreateVehicle().Plate(code);
}
public class BikeGara: Gara
{
    protected override IVihicle CreateVehicle() => new Bike();
}
public class CarGara: Gara
{
    protected override IVihicle CreateVehicle() => new Car();
}
#endregion

#region Ngày 2 – Trung bình
// Đề bài: Hệ thống xuất hóa đơn hỗ trợ PDF, Excel và HTML; mỗi trình xuất tự tạo đối tượng định dạng riêng nhưng dùng chung quy trình gắn tiêu đề và tổng kết.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Hệ thống xác thực hỗ trợ mật khẩu, OTP điện thoại và sinh trắc học; mỗi luồng tự tạo bộ kiểm tra riêng nhưng chạy chung quy trình kiểm tra khóa tài khoản, xác thực và ghi nhật ký đăng nhập.

#endregion
