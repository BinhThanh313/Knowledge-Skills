namespace DesignPatterns.Adapter;

#region Lời giải tham khảo

public class KelvinSensor
{
    public double Kelvin { get; }

    public KelvinSensor(double kelvin)
    {
        Kelvin = kelvin;
    }
}

public class KelvinToCelsius : ITemperatureReader
{
    private readonly KelvinSensor sensor;

    public KelvinToCelsius(KelvinSensor sensor)
    {
        this.sensor = sensor;
    }

    public double ReadCelsius()
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sensor.Kelvin);
        return sensor.Kelvin - 273.15;
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Chuyển đổi dữ liệu cân điện tử cũ trả về đơn vị pound (lb) sang kilôgam (kg) cho ứng dụng quản lý kho.

public interface IWeightReader
{
    double ReadKilograms();
}

public class OldScale
{
    private readonly double pounds;

    public OldScale(double pounds)
    {
        this.pounds = pounds;
    }

    public double ReadPounds() => pounds;
}

public class PoundToKilogram : IWeightReader
{
    private readonly OldScale scale;

    public PoundToKilogram(OldScale scale)
    {
        this.scale = scale;
    }

    public double ReadKilograms()
    {
        double pounds = scale.ReadPounds();
        ArgumentOutOfRangeException.ThrowIfNegative(pounds);
        return pounds * 0.45359237;
    }
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Tích hợp cổng SMS bên thứ ba (yêu cầu số điện thoại +84... và nội dung không dấu) vào hệ thống nội bộ vốn dùng số 0... và tiếng Việt có dấu.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Tích hợp hai API thời tiết khác nhau (một bên trả Unix timestamp và tốc độ gió mph, bên kia trả ISO-8601 và m/s) về chung một giao diện chuẩn.

#endregion
