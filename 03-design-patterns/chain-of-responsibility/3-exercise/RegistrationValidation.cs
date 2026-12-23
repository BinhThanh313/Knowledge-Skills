using System.Net.Mail;

namespace DesignPatterns.ChainOfResponsibility;

public sealed record Registration(string Email, string Password);

public interface IUserRepository
{
    bool EmailExists(string email);
}

/// <summary>Trả danh sách lỗi, rỗng nghĩa là hợp lệ. Handler không biết mình nằm ở đâu trong chuỗi.</summary>
public interface IValidationHandler
{
    IReadOnlyList<string> Validate(Registration registration);
}

public sealed class NotEmptyHandler : IValidationHandler
{
    public const string EmailError = "Email không được trống";
    public const string PasswordError = "Mật khẩu không được trống";

    public IReadOnlyList<string> Validate(Registration registration)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(registration.Email)) errors.Add(EmailError);
        if (string.IsNullOrWhiteSpace(registration.Password)) errors.Add(PasswordError);
        return errors;
    }
}

// Các handler dưới bỏ qua giá trị trống: đó là việc của NotEmptyHandler, tránh báo hai lỗi cho một ô.

public sealed class EmailFormatHandler : IValidationHandler
{
    public const string Error = "Email sai định dạng";

    public IReadOnlyList<string> Validate(Registration registration) =>
        string.IsNullOrWhiteSpace(registration.Email) || IsEmail(registration.Email) ? [] : [Error];

    // So lại Address để loại dạng "Tên <a@x.com>" mà MailAddress cũng chấp nhận.
    private static bool IsEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && address.Address == value;
}

public sealed class PasswordStrengthHandler : IValidationHandler
{
    public const string Error = "Mật khẩu cần ít nhất 8 ký tự và có số";
    private const int MinLength = 8;

    public IReadOnlyList<string> Validate(Registration registration) =>
        string.IsNullOrWhiteSpace(registration.Password) || IsStrong(registration.Password) ? [] : [Error];

    private static bool IsStrong(string password) =>
        password.Length >= MinLength && password.Any(char.IsDigit);
}

public sealed class EmailNotTakenHandler(IUserRepository users) : IValidationHandler
{
    public const string Error = "Email đã được đăng ký";

    public IReadOnlyList<string> Validate(Registration registration) =>
        !string.IsNullOrWhiteSpace(registration.Email) && users.EmailExists(registration.Email) ? [Error] : [];
}

/// <summary>Quyết định cách chạy chuỗi, nhờ vậy handler không cần biết chế độ nào đang dùng.</summary>
public sealed class RegistrationValidator(IReadOnlyList<IValidationHandler> handlers)
{
    /// <summary>Dừng ở handler đầu tiên có lỗi; các handler sau không chạy.</summary>
    public IReadOnlyList<string> ValidateUntilFirstFailure(Registration registration)
    {
        foreach (var handler in handlers)
        {
            var errors = handler.Validate(registration);
            if (errors.Count > 0) return errors;
        }
        return [];
    }

    /// <summary>Chạy hết chuỗi và gom mọi lỗi.</summary>
    public IReadOnlyList<string> ValidateAll(Registration registration) =>
        handlers.SelectMany(handler => handler.Validate(registration)).ToList();
}
