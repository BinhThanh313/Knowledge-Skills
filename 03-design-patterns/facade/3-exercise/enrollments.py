from abc import ABC, abstractmethod
from collections.abc import Callable
from dataclasses import dataclass
from decimal import Decimal


@dataclass(frozen=True)
class PaymentResult:
    success: bool
    transaction_id: str


@dataclass(frozen=True)
class EnrollmentResult:
    success: bool
    message: str

    @classmethod
    def ok(cls) -> "EnrollmentResult":
        return cls(True, "Ghi danh thành công")

    @classmethod
    def fail(cls, reason: str) -> "EnrollmentResult":
        return cls(False, reason)


class StudentService(ABC):
    @abstractmethod
    def exists(self, student_id: int) -> bool: ...


class CourseService(ABC):
    @abstractmethod
    def get_fee(self, course_id: int) -> Decimal | None:
        """Trả None khi không có khóa học. Khóa miễn phí trả 0."""


class PaymentService(ABC):
    @abstractmethod
    def charge(self, student_id: int, amount: Decimal) -> PaymentResult: ...

    @abstractmethod
    def refund(self, transaction_id: str) -> None: ...


class EnrollmentRepository(ABC):
    @abstractmethod
    def save(self, student_id: int, course_id: int) -> None: ...


class NotificationService(ABC):
    @abstractmethod
    def notify_enrolled(self, student_id: int, course_id: int) -> None: ...


class EnrollmentFacade:
    """log_error ghi lại lỗi đã được xử lý bên trong facade."""

    def __init__(
        self,
        students: StudentService,
        courses: CourseService,
        payments: PaymentService,
        enrollments: EnrollmentRepository,
        notifications: NotificationService,
        log_error: Callable[[Exception], object],
    ) -> None:
        self._students = students
        self._courses = courses
        self._payments = payments
        self._enrollments = enrollments
        self._notifications = notifications
        self._log_error = log_error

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

    def _try_save(self, student_id: int, course_id: int) -> bool:
        try:
            self._enrollments.save(student_id, course_id)
        except Exception as error:
            # Bắt mọi lỗi: khách đã trả tiền, nên lưu hỏng vì lý do gì cũng phải hoàn tiền.
            self._log_error(error)
            return False
        return True

    def _notify_ignoring_failure(self, student_id: int, course_id: int) -> None:
        try:
            self._notifications.notify_enrolled(student_id, course_id)
        except Exception as error:
            # Ghi danh đã xong, thông báo hỏng không được đổi kết quả.
            self._log_error(error)
