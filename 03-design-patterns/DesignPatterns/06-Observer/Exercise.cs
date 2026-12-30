namespace DesignPatterns.Observer;

#region Lời giải tham khảo

public class LessonInbox
{
    private readonly Course course;
    private readonly List<string> messages = new();
    private bool isFollowing;

    public LessonInbox(Course course)
    {
        this.course = course;
    }

    public IReadOnlyList<string> Messages => messages;

    public void Follow()
    {
        if (isFollowing)
            return;

        course.NewLesson += messages.Add;
        isFollowing = true;
    }

    public void Unfollow()
    {
        course.NewLesson -= messages.Add;
        isFollowing = false;
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Khi trạm khí tượng cập nhật nhiệt độ mới, tất cả màn hình hiển thị đang kết nối đều tự động nhận và in ra nhiệt độ đó.

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Khi trạng thái đơn hàng đổi (xác nhận, đang giao, hoàn tất), tự động báo cho gửi email, tích điểm và lịch sử đơn hàng; cho phép hủy đăng ký từng bộ phận.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Hệ thống giám sát máy chủ phát sự kiện khi CPU/RAM vượt ngưỡng; các bộ nhận (cảnh báo Slack, ghi log, tự mở rộng tài nguyên) có thể đăng ký theo từng mức (Warning/Critical) và ngừng theo dõi bất kỳ lúc nào.

#endregion
