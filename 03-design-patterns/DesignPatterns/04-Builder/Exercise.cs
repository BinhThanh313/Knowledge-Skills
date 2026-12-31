namespace DesignPatterns.Builder;

#region Lời giải tham khảo

public partial class QuizBuilder
{
    public Quiz BuildExam()
    {
        var examQuestions = new List<string>();
        foreach (string question in questions)
        {
            if (!string.IsNullOrWhiteSpace(question))
                examQuestions.Add(question.Trim());
        }

        if (string.IsNullOrWhiteSpace(title) || examQuestions.Count < 2)
            throw new InvalidOperationException("Cần tên đề và ít nhất hai câu hỏi.");

        return new Quiz(title.Trim(), examQuestions.ToArray());
    }
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Tạo hồ sơ người dùng với các trường tùy chọn: tên hiển thị, tuổi, số điện thoại và địa chỉ.

public record UserProfile(string? DisplayName, int? Age, string? Phone, string? Address);

public class UserProfileBuilder
{
    private string? displayName;
    private int? age;
    private string? phone;
    private string? address;

    public UserProfileBuilder WithDisplayName(string displayName)
    {
        this.displayName = displayName;
        return this;
    }

    public UserProfileBuilder WithAge(int age)
    {
        this.age = age;
        return this;
    }

    public UserProfileBuilder WithPhone(string phone)
    {
        this.phone = phone;
        return this;
    }

    public UserProfileBuilder WithAddress(string address)
    {
        this.address = address;
        return this;
    }

    public UserProfile Build() => new(displayName, age, phone, address);
}

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Xây dựng bộ tạo truy vấn tìm kiếm sản phẩm cho phép ghép tùy chọn từ khóa, danh mục, khoảng giá, sắp xếp và phân trang.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng bộ tạo báo cáo tài chính gồm tiêu đề, kỳ báo cáo, danh sách bảng số liệu, biểu đồ và chữ ký; kiểm tra hợp lệ (ngày bắt đầu ≤ ngày kết thúc, có ít nhất 1 bảng số liệu) trước khi xuất.

#endregion
