# Chain of Responsibility: bài tập nâng cao

Xây pipeline kiểm tra đăng ký tài khoản với `IValidationHandler`:
- Các handler: `NotEmptyHandler`, `EmailFormatHandler`, `PasswordStrengthHandler` (≥ 8 ký tự, có số), `EmailNotTakenHandler` (dùng `IUserRepository`).
- Hỗ trợ dừng ở lỗi đầu tiên và chế độ gom tất cả lỗi mà không phải viết lại handler.
- Viết unit test từng handler, cả chuỗi và `EmailNotTakenHandler` bằng fake repo.

<details>
<summary>Lời giải</summary>

- Code: [`RegistrationValidation.cs`](RegistrationValidation.cs)
- Test: [`RegistrationValidationTests.cs`](RegistrationValidationTests.cs)

```csharp
public interface IValidationHandler
{
    IReadOnlyList<string> Validate(Registration registration);
}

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
```

Điểm cần chú ý:
- Lời giải giữ chuỗi trong một danh sách thay vì `SetNext`. Handler chỉ kiểm tra, còn việc dừng hay chạy tiếp do `RegistrationValidator` quyết định, nên có hai chế độ mà không viết lại handler nào.
- Hai phương thức riêng thay cho tham số `bool stopAtFirst` (tránh flag argument).
- Handler trả danh sách rỗng khi hợp lệ, không trả `null`.
- Ô trống chỉ do `NotEmptyHandler` báo, các handler khác bỏ qua để người dùng không thấy hai lỗi cho một ô.

</details>
