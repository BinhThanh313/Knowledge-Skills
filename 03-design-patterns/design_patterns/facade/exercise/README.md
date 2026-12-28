# Facade: bài tập nâng cao

Viết `EnrollmentFacade.enroll(student_id, course_id)` phối hợp `StudentService`, `CourseService`, `PaymentService`, `EnrollmentRepository`, `NotificationService`:
- Thứ tự: kiểm tra học viên → khóa học → thanh toán → lưu → thông báo; bước nào lỗi thì dừng.
- Lưu lỗi sau khi đã thanh toán thì gọi `refund`; gửi thông báo lỗi vẫn trả thành công và ghi log.
- Viết unit test (mock) cho từng nhánh lỗi và hoàn tiền.

<details>
<summary>Lời giải</summary>

- Code: [`enrollments.py`](enrollments.py)
- Test: [`test_enrollments.py`](../../../tests/facade/test_enrollments.py)

```python
def enroll(self, student_id: int, course_id: int) -> EnrollmentResult:
    if not self._students.exists(student_id):
        return EnrollmentResult.fail("Học viên không tồn tại")
    fee = self._courses.get_fee(course_id)
    if fee is None:
        return EnrollmentResult.fail("Khóa học không tồn tại")

    payment = self._payments.charge(student_id, fee)
    if not payment.success:
        return EnrollmentResult.fail("Thanh toán lỗi")

    if not self._try_save(student_id, course_id):
        self._payments.refund(payment.transaction_id)
        return EnrollmentResult.fail("Không lưu được, đã hoàn tiền")

    self._notify_ignoring_failure(student_id, course_id)
    return EnrollmentResult.ok()
```

Điểm cần chú ý:
- `enroll` đọc như danh sách các bước; phần `try/except` tách ra `_try_save` và `_notify_ignoring_failure`.
- So sánh `fee is None` chứ không viết `if not fee`, vì khóa miễn phí có `fee` bằng 0.
- `except Exception` ở đây là có chủ ý: khách đã trả tiền, nên lưu hỏng vì lý do gì cũng phải hoàn tiền. Lỗi luôn được ghi log.
- `refund` cũng có thể lỗi. Lời giải để lỗi đó ném ra ngoài; dự án thật nên đưa vào hàng đợi để thử lại.
- Test dùng fake tự viết thay cho `unittest.mock`, vì fake kế thừa interface nên thiếu hàm là báo lỗi ngay.

</details>
