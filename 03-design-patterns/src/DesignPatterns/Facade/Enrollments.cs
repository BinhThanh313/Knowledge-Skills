namespace DesignPatterns.Facade.Enrollments;

public sealed record PaymentResult(bool Success, string TransactionId);

public sealed record EnrollmentResult(bool Success, string Message)
{
    public static EnrollmentResult Ok() => new(true, "Ghi danh thành công");
    public static EnrollmentResult Fail(string reason) => new(false, reason);
}

public interface IStudentService
{
    bool Exists(int studentId);
}

public interface ICourseService
{
    bool TryGetFee(int courseId, out decimal fee);
}

public interface IPaymentService
{
    PaymentResult Charge(int studentId, decimal amount);
    void Refund(string transactionId);
}

public interface IEnrollmentRepository
{
    void Save(int studentId, int courseId);
}

public interface INotificationService
{
    void NotifyEnrolled(int studentId, int courseId);
}

/// <param name="logError">Ghi lại lỗi đã được xử lý bên trong facade.</param>
public sealed class EnrollmentFacade(
    IStudentService students,
    ICourseService courses,
    IPaymentService payments,
    IEnrollmentRepository enrollments,
    INotificationService notifications,
    Action<Exception> logError)
{
    public EnrollmentResult Enroll(int studentId, int courseId)
    {
        if (!students.Exists(studentId)) return EnrollmentResult.Fail("Học viên không tồn tại");
        if (!courses.TryGetFee(courseId, out var fee)) return EnrollmentResult.Fail("Khóa học không tồn tại");

        var payment = payments.Charge(studentId, fee);
        if (!payment.Success) return EnrollmentResult.Fail("Thanh toán lỗi");

        if (!TrySave(studentId, courseId))
        {
            payments.Refund(payment.TransactionId);
            return EnrollmentResult.Fail("Không lưu được, đã hoàn tiền");
        }

        NotifyIgnoringFailure(studentId, courseId);
        return EnrollmentResult.Ok();
    }

    private bool TrySave(int studentId, int courseId)
    {
        try
        {
            enrollments.Save(studentId, courseId);
            return true;
        }
        catch (Exception ex)
        {
            // Bắt mọi lỗi: khách đã trả tiền, nên lưu hỏng vì lý do gì cũng phải hoàn tiền.
            logError(ex);
            return false;
        }
    }

    private void NotifyIgnoringFailure(int studentId, int courseId)
    {
        try
        {
            notifications.NotifyEnrolled(studentId, courseId);
        }
        catch (Exception ex)
        {
            // Ghi danh đã xong, thông báo hỏng không được đổi kết quả.
            logError(ex);
        }
    }
}
