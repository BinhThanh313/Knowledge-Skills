import pytest

from design_patterns.chain_of_responsibility.exercise.registration_validation import (
    EmailFormatHandler,
    EmailNotTakenHandler,
    NotEmptyHandler,
    PasswordStrengthHandler,
    Registration,
    RegistrationValidator,
    UserRepository,
    ValidationHandler,
)


class FakeUsers(UserRepository):
    def __init__(self, *emails: str) -> None:
        self._emails = emails

    def email_exists(self, email: str) -> bool:
        return email in self._emails


class TestValidationHandlers:
    def test_validate_not_empty_reports_each_blank_field(self):
        errors = NotEmptyHandler().validate(Registration("", " "))
        assert errors == [NotEmptyHandler.EMAIL_ERROR, NotEmptyHandler.PASSWORD_ERROR]

    @pytest.mark.parametrize(
        ("email", "is_valid"),
        [
            ("an@example.com", True),
            ("an.example.com", False),
            ("An <an@example.com>", False),
            ("", True),  # ô trống là việc của NotEmptyHandler
        ],
    )
    def test_validate_email_format_checks_address(self, email, is_valid):
        errors = EmailFormatHandler().validate(Registration(email, "x"))
        assert (errors == []) is is_valid

    @pytest.mark.parametrize(
        ("password", "is_valid"),
        [
            ("abcdefg1", True),
            ("abcdef1", False),  # 7 ký tự
            ("abcdefgh", False),  # không có số
            ("", True),
        ],
    )
    def test_validate_password_strength_checks_length_and_digit(self, password, is_valid):
        errors = PasswordStrengthHandler().validate(Registration("x", password))
        assert (errors == []) is is_valid

    @pytest.mark.parametrize(
        ("email", "is_valid"), [("moi@example.com", True), ("cu@example.com", False)]
    )
    def test_validate_email_not_taken_asks_repository(self, email, is_valid):
        handler = EmailNotTakenHandler(FakeUsers("cu@example.com"))
        assert (handler.validate(Registration(email, "x")) == []) is is_valid


class FakeHandler(ValidationHandler):
    def __init__(self, *errors: str) -> None:
        self._errors = list(errors)
        self.calls = 0

    def validate(self, registration: Registration) -> list[str]:
        self.calls += 1
        return self._errors


class TestRegistrationValidator:
    ANY_REGISTRATION = Registration("an@example.com", "matkhau1")

    def test_validate_until_first_failure_second_fails_does_not_run_third(self):
        third = FakeHandler("lỗi 3")
        validator = RegistrationValidator([FakeHandler(), FakeHandler("lỗi 2"), third])

        assert validator.validate_until_first_failure(self.ANY_REGISTRATION) == ["lỗi 2"]
        assert third.calls == 0

    def test_validate_all_same_handlers_collects_every_error_in_order(self):
        validator = RegistrationValidator([FakeHandler("lỗi 1"), FakeHandler(), FakeHandler("lỗi 3")])
        assert validator.validate_all(self.ANY_REGISTRATION) == ["lỗi 1", "lỗi 3"]

    def test_both_modes_valid_registration_return_no_errors(self):
        validator = RegistrationValidator(
            [NotEmptyHandler(), EmailFormatHandler(), PasswordStrengthHandler()]
        )

        assert validator.validate_until_first_failure(self.ANY_REGISTRATION) == []
        assert validator.validate_all(self.ANY_REGISTRATION) == []
