namespace DesignPatterns.Decorator;

#region Lời giải tham khảo

public class WithIceCream : IDrink
{
    private readonly IDrink drink;

    public WithIceCream(IDrink drink)
    {
        this.drink = drink;
    }

    public int Price() => drink.Price() + 8_000;
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Hệ thống đặt phòng khách sạn cho phép cộng thêm bữa sáng và đưa đón sân bay vào tổng tiền phòng.

public interface IRoom
{
    int Price();
}

public class StandardRoom : IRoom
{
    public int Price() => 500_000;
}

public class WithBreakfast : IRoom
{
    private readonly IRoom room;

    public WithBreakfast(IRoom room)
    {
        this.room = room;
    }

    public int Price() => room.Price() + 100_000;
}

public class WithAirportPickup : IRoom
{
    private readonly IRoom room;

    public WithAirportPickup(IRoom room)
    {
        this.room = room;
    }

    public int Price() => room.Price() + 250_000;
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Hệ thống đóng gói quà tặng cho phép bọc thêm giấy gói cao cấp, thiệp chúc mừng và hộp chống sốc, vừa cộng thêm chi phí vừa nối thêm mô tả gói quà.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng chuỗi xử lý log cho phép bọc tùy thứ tự: gắn timestamp, ẩn dữ liệu nhạy cảm (SĐT/email), thêm mức độ cảnh báo (INFO/ERROR) và cắt gọn khi vượt độ dài tối đa.

#endregion
