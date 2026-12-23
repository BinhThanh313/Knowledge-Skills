using DesignPatterns.Facade.Enrollments;

namespace DesignPatterns.Tests.Facade;

public class EnrollmentFacadeTests
{
    private const int StudentId = 1;
    private const int CourseId = 2;

    private sealed class FakeSchool :
        IStudentService, ICourseService, IPaymentService, IEnrollmentRepository, INotificationService
    {
        public bool StudentExists { get; init; } = true;
        public bool CourseExists { get; init; } = true;
        public bool PaymentSucceeds { get; init; } = true;
        public Exception? SaveError { get; init; }
        public Exception? NotifyError { get; init; }
        public List<string> Calls { get; } = [];
        public List<Exception> LoggedErrors { get; } = [];

        public EnrollmentResult Enroll() =>
            new EnrollmentFacade(this, this, this, this, this, LoggedErrors.Add).Enroll(StudentId, CourseId);

        public bool Exists(int studentId) => StudentExists;

        public bool TryGetFee(int courseId, out decimal fee)
        {
            fee = 500;
            return CourseExists;
        }

        public PaymentResult Charge(int studentId, decimal amount)
        {
            Calls.Add($"Charge {amount}");
            return new PaymentResult(PaymentSucceeds, "T1");
        }

        public void Refund(string transactionId) => Calls.Add($"Refund {transactionId}");

        public void Save(int studentId, int courseId)
        {
            Calls.Add("Save");
            if (SaveError is not null) throw SaveError;
        }

        public void NotifyEnrolled(int studentId, int courseId)
        {
            Calls.Add("Notify");
            if (NotifyError is not null) throw NotifyError;
        }
    }

    [Fact]
    public void Enroll_AllStepsSucceed_ChargesSavesThenNotifies()
    {
        var school = new FakeSchool();
        Assert.True(school.Enroll().Success);
        Assert.Equal(["Charge 500", "Save", "Notify"], school.Calls);
    }

    [Theory]
    [InlineData(false, true, "Học viên không tồn tại")]
    [InlineData(true, false, "Khóa học không tồn tại")]
    public void Enroll_StudentOrCourseMissing_DoesNotCharge(bool studentExists, bool courseExists, string message)
    {
        var school = new FakeSchool { StudentExists = studentExists, CourseExists = courseExists };
        Assert.Equal(EnrollmentResult.Fail(message), school.Enroll());
        Assert.Empty(school.Calls);
    }

    [Fact]
    public void Enroll_PaymentFails_DoesNotSaveOrRefund()
    {
        var school = new FakeSchool { PaymentSucceeds = false };
        Assert.False(school.Enroll().Success);
        Assert.Equal(["Charge 500"], school.Calls);
    }

    [Fact]
    public void Enroll_SaveFails_RefundsLogsAndDoesNotNotify()
    {
        var error = new IOException("mất kết nối");
        var school = new FakeSchool { SaveError = error };

        Assert.False(school.Enroll().Success);

        Assert.Equal(["Charge 500", "Save", "Refund T1"], school.Calls);
        Assert.Same(error, Assert.Single(school.LoggedErrors));
    }

    [Fact]
    public void Enroll_NotificationFails_StillSucceedsAndLogs()
    {
        var error = new IOException("mail server hỏng");
        var school = new FakeSchool { NotifyError = error };

        Assert.True(school.Enroll().Success);

        Assert.DoesNotContain(school.Calls, call => call.StartsWith("Refund"));
        Assert.Same(error, Assert.Single(school.LoggedErrors));
    }
}
