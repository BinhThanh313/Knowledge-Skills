namespace DesignPatterns.Strategy;

#region Lời giải tham khảo

public class DeliveryWithPriceLimit : IDelivery
{
    public int GetPrice(int kg)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(kg);
        return (int)Math.Min(kg * 12_000L, 40_000);
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Tính cước taxi theo quãng đường áp dụng đơn giá ban ngày hoặc ban đêm.

public interface ITaxiFare
{
    int GetPrice(int km);
}

public class DayFare : ITaxiFare
{
    public int GetPrice(int km)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(km);
        return km * 12_000;
    }
}

public class NightFare : ITaxiFare
{
    public int GetPrice(int km)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(km);
        return km * 15_000;
    }
}

public class TaxiTrip
{
    public int CalculateFare(int km, ITaxiFare fare) => fare.GetPrice(km);
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Hệ thống thanh toán cho phép chọn ví điện tử, thẻ ngân hàng hoặc chuyển khoản; mỗi phương thức có mức phí giao dịch và hạn mức tối thiểu riêng.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Hệ thống xếp hạng kết quả tìm kiếm sản phẩm cho phép đổi linh hoạt tiêu chí: giá thấp nhất, bán chạy nhất, hoặc điểm đánh giá có trọng số (kết hợp số sao và số lượt mua).

#endregion
