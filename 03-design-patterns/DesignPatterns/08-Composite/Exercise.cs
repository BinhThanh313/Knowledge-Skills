namespace DesignPatterns.Composite;

#region Lời giải tham khảo

public class Practice : ICourseItem
{
    private readonly int rounds;
    private readonly int minutesPerRound;

    public Practice(int rounds, int minutesPerRound)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutesPerRound);
        this.rounds = rounds;
        this.minutesPerRound = minutesPerRound;
    }

    public int Minutes() => rounds * minutesPerRound;
}

#endregion

#region Ngày 1 – Cơ bản
// Đề bài: Xây dựng thực đơn nhà hàng gồm món lẻ và set ăn chứa nhiều món lẻ, tính tổng lượng calo của cả set.

#endregion

#region Ngày 2 – Trung bình
// Đề bài: Xây dựng quản lý công việc gồm đầu việc đơn lẻ và nhóm đầu việc lồng nhau; tính tổng số giờ ước lượng và tỷ lệ hoàn thành chung.

#endregion

#region Ngày 3 – Nâng cao
// Đề bài: Xây dựng cây phân quyền gồm quyền đơn lẻ và nhóm quyền lồng nhau; kiểm tra xem một nhánh có chứa quyền cụ thể hay không và liệt kê danh sách quyền phẳng không trùng lặp.

#endregion
