# Facade: bài tập nâng cao

Viết `EnrollmentFacade.Enroll(int studentId, int courseId)` phối hợp `IStudentService`, `ICourseService`, `IPaymentService`, `IEnrollmentRepository`, `INotificationService`:
- Thứ tự: kiểm tra học viên → khóa học → thanh toán → lưu → thông báo; bước nào lỗi thì dừng.
- Lưu lỗi sau khi đã thanh toán thì gọi `Refund`; gửi thông báo lỗi vẫn trả thành công và ghi log.
- Viết unit test (mock) cho từng nhánh lỗi và hoàn tiền.

<details>
<summary>Lời giải</summary>

- Code: [`Enrollments.cs`](Enrollments.cs)
- Test: [`EnrollmentTests.cs`](EnrollmentTests.cs)

```csharp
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
```

Điểm cần chú ý:
- `Enroll` đọc như danh sách các bước; phần `try/catch` tách ra `TrySave` và `NotifyIgnoringFailure`.
- `catch (Exception)` ở đây là có chủ ý: khách đã trả tiền, nên lưu hỏng vì lý do gì cũng phải hoàn tiền. Lỗi luôn được ghi log.
- `Refund` cũng có thể lỗi. Lời giải để lỗi đó ném ra ngoài; dự án thật nên đưa vào hàng đợi để thử lại.
- Test dùng fake tự viết thay cho thư viện mock để không thêm dependency.

</details>
