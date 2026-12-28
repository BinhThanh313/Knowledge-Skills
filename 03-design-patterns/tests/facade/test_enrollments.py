from decimal import Decimal

import pytest

from design_patterns.facade.exercise.enrollments import (
    CourseService,
    EnrollmentFacade,
    EnrollmentRepository,
    EnrollmentResult,
    NotificationService,
    PaymentResult,
    PaymentService,
    StudentService,
)


class FakeSchool(
    StudentService, CourseService, PaymentService, EnrollmentRepository, NotificationService
):
    def __init__(
        self,
        *,
        student_exists: bool = True,
        course_exists: bool = True,
        payment_succeeds: bool = True,
        save_error: Exception | None = None,
        notify_error: Exception | None = None,
    ) -> None:
        self._student_exists = student_exists
        self._course_exists = course_exists
        self._payment_succeeds = payment_succeeds
        self._save_error = save_error
        self._notify_error = notify_error
        self.calls: list[str] = []
        self.logged_errors: list[Exception] = []

    def enroll(self) -> EnrollmentResult:
        facade = EnrollmentFacade(self, self, self, self, self, self.logged_errors.append)
        return facade.enroll(student_id=1, course_id=2)

    def exists(self, student_id):
        return self._student_exists

    def get_fee(self, course_id):
        return Decimal(500) if self._course_exists else None

    def charge(self, student_id, amount):
        self.calls.append(f"charge {amount}")
        return PaymentResult(self._payment_succeeds, "T1")

    def refund(self, transaction_id):
        self.calls.append(f"refund {transaction_id}")

    def save(self, student_id, course_id):
        self.calls.append("save")
        if self._save_error:
            raise self._save_error

    def notify_enrolled(self, student_id, course_id):
        self.calls.append("notify")
        if self._notify_error:
            raise self._notify_error


def test_enroll_all_steps_succeed_charges_saves_then_notifies():
    school = FakeSchool()
    assert school.enroll().success
    assert school.calls == ["charge 500", "save", "notify"]


@pytest.mark.parametrize(
    ("student_exists", "course_exists", "message"),
    [(False, True, "Học viên không tồn tại"), (True, False, "Khóa học không tồn tại")],
)
def test_enroll_student_or_course_missing_does_not_charge(student_exists, course_exists, message):
    school = FakeSchool(student_exists=student_exists, course_exists=course_exists)
    assert school.enroll() == EnrollmentResult.fail(message)
    assert school.calls == []


def test_enroll_payment_fails_does_not_save_or_refund():
    school = FakeSchool(payment_succeeds=False)
    assert not school.enroll().success
    assert school.calls == ["charge 500"]


def test_enroll_save_fails_refunds_logs_and_does_not_notify():
    error = OSError("mất kết nối")
    school = FakeSchool(save_error=error)

    assert not school.enroll().success

    assert school.calls == ["charge 500", "save", "refund T1"]
    assert school.logged_errors == [error]


def test_enroll_notification_fails_still_succeeds_and_logs():
    error = OSError("mail server hỏng")
    school = FakeSchool(notify_error=error)

    assert school.enroll().success

    assert school.calls == ["charge 500", "save", "notify"]
    assert school.logged_errors == [error]
