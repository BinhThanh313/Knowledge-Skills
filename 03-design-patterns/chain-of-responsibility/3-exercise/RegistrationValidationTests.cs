using DesignPatterns.ChainOfResponsibility;

namespace DesignPatterns.Tests.ChainOfResponsibility;

public class ValidationHandlerTests
{
    private sealed class FakeUsers(params string[] emails) : IUserRepository
    {
        public bool EmailExists(string email) => emails.Contains(email);
    }

    [Fact]
    public void Validate_NotEmpty_ReportsEachBlankField() =>
        Assert.Equal(
            [NotEmptyHandler.EmailError, NotEmptyHandler.PasswordError],
            new NotEmptyHandler().Validate(new("", " ")));

    [Theory]
    [InlineData("an@example.com", true)]
    [InlineData("an.example.com", false)]
    [InlineData("An <an@example.com>", false)]
    [InlineData("", true)]                      // ô trống là việc của NotEmptyHandler
    public void Validate_EmailFormat_ChecksAddress(string email, bool isValid) =>
        Assert.Equal(isValid, new EmailFormatHandler().Validate(new(email, "x")).Count == 0);

    [Theory]
    [InlineData("abcdefg1", true)]
    [InlineData("abcdef1", false)]      // 7 ký tự
    [InlineData("abcdefgh", false)]     // không có số
    [InlineData("", true)]
    public void Validate_PasswordStrength_ChecksLengthAndDigit(string password, bool isValid) =>
        Assert.Equal(isValid, new PasswordStrengthHandler().Validate(new("x", password)).Count == 0);

    [Theory]
    [InlineData("moi@example.com", true)]
    [InlineData("cu@example.com", false)]
    public void Validate_EmailNotTaken_AsksRepository(string email, bool isValid) =>
        Assert.Equal(isValid, new EmailNotTakenHandler(new FakeUsers("cu@example.com")).Validate(new(email, "x")).Count == 0);
}

public class RegistrationValidatorTests
{
    private static readonly Registration AnyRegistration = new("an@example.com", "matkhau1");

    private sealed class FakeHandler(params string[] errors) : IValidationHandler
    {
        public int Calls { get; private set; }

        public IReadOnlyList<string> Validate(Registration registration)
        {
            Calls++;
            return errors;
        }
    }

    [Fact]
    public void ValidateUntilFirstFailure_SecondFails_DoesNotRunThird()
    {
        var third = new FakeHandler("lỗi 3");
        var validator = new RegistrationValidator([new FakeHandler(), new FakeHandler("lỗi 2"), third]);

        Assert.Equal(["lỗi 2"], validator.ValidateUntilFirstFailure(AnyRegistration));
        Assert.Equal(0, third.Calls);
    }

    [Fact]
    public void ValidateAll_SameHandlers_CollectsEveryErrorInOrder()
    {
        var validator = new RegistrationValidator([new FakeHandler("lỗi 1"), new FakeHandler(), new FakeHandler("lỗi 3")]);
        Assert.Equal(["lỗi 1", "lỗi 3"], validator.ValidateAll(AnyRegistration));
    }

    [Fact]
    public void BothModes_ValidRegistration_ReturnNoErrors()
    {
        var validator = new RegistrationValidator(
            [new NotEmptyHandler(), new EmailFormatHandler(), new PasswordStrengthHandler()]);

        Assert.Empty(validator.ValidateUntilFirstFailure(AnyRegistration));
        Assert.Empty(validator.ValidateAll(AnyRegistration));
    }
}
