namespace DesignPatterns.TemplateMethod;

#region Lời giải tham khảo

public class NumberChecker : AnswerChecker
{
    protected override bool IsCorrect(string answer, string rightAnswer)
    {
        return int.TryParse(answer, out int answerNumber)
            && int.TryParse(rightAnswer, out int rightNumber)
            && answerNumber == rightNumber;
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Xây dựng quy trình gửi báo cáo hàng ngày gồm thu thập số liệu, định dạng nội dung và gửi đi — áp dụng khác nhau cho báo cáo bán hàng và báo cáo tồn kho.

public abstract class DailyReport
{
    public string Run()
    {
        string data = CollectData();
        string content = Format(data);
        return Send(content);
    }

    protected abstract string CollectData();
    protected abstract string Format(string data);
    protected virtual string Send(string content) => $"Đã gửi | {content}";
}

public class SalesReport : DailyReport
{
    protected override string CollectData() => "Doanh thu 5.000.000 đ";
    protected override string Format(string data) => $"[Bán hàng] {data}";
}

public class InventoryReport : DailyReport
{
    protected override string CollectData() => "Còn 120 sản phẩm";
    protected override string Format(string data) => $"[Tồn kho] {data}";
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Xây dựng quy trình đặt vé gồm kiểm tra chỗ trống, tính tổng tiền (có bước áp mã ưu đãi tùy chọn) và xác nhận — áp dụng cho vé máy bay và vé tàu hỏa.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng quy trình sao lưu gồm kiểm tra kết nối, trích xuất dữ liệu, nén tệp (tùy chọn bật/tắt), lưu trữ và dọn tệp tạm — áp dụng cho sao lưu SQL và sao lưu thư mục ảnh lên đám mây.

#endregion
