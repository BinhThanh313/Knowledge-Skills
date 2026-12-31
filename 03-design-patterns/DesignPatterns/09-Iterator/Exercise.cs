namespace DesignPatterns.Iterator;

#region Lời giải tham khảo

public static class Review
{
    public static IEnumerable<string> GetCardsWithoutRepeats(CardList cards, int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(limit);
        if (limit == 0)
            yield break;

        var seenCards = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string card in cards.NewestFirst())
        {
            if (seenCards.Add(card))
                yield return card;

            if (seenCards.Count == limit)
                yield break;
        }
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Xây dựng hàng đợi số thứ tự tại phòng khám cho phép duyệt lần lượt từng bệnh nhân theo thứ tự đến.

public class ClinicQueue
{
    private readonly List<string> patients = new();

    public void Enqueue(string patientName) => patients.Add(patientName);

    public IEnumerable<string> NextInOrder()
    {
        foreach (string patient in patients)
            yield return patient;
    }
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Xây dựng lịch sử giao dịch cho phép duyệt chỉ các giao dịch có số tiền lớn hơn ngưỡng cho trước theo thứ tự mới nhất trước.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng bộ duyệt danh sách sản phẩm theo từng trang (N phần tử mỗi lần duyệt) và tự động bỏ qua các sản phẩm đã ngừng kinh doanh.

#endregion
