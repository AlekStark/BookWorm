using Microsoft.AspNetCore.Identity;

namespace BookWormWeb.Services
{
    public class RussianIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new()
            {
                Code = nameof(PasswordRequiresNonAlphanumeric),
                Description = "Пароль должен содержать хотя бы один специальный символ (!, @, #, $ и т.д.)"
            };

        public override IdentityError PasswordRequiresLower() =>
            new()
            {
                Code = nameof(PasswordRequiresLower),
                Description = "Пароль должен содержать хотя бы одну строчную букву (a-z)"
            };

        public override IdentityError PasswordRequiresUpper() =>
            new()
            {
                Code = nameof(PasswordRequiresUpper),
                Description = "Пароль должен содержать хотя бы одну заглавную букву (A-Z)"
            };

        public override IdentityError PasswordRequiresDigit() =>
            new()
            {
                Code = nameof(PasswordRequiresDigit),
                Description = "Пароль должен содержать хотя бы одну цифру (0-9)"
            };

        public override IdentityError PasswordTooShort(int length) =>
            new()
            {
                Code = nameof(PasswordTooShort),
                Description = $"Пароль должен содержать не менее {length} символов"
            };

        public override IdentityError DuplicateUserName(string userName) =>
            new()
            {
                Code = nameof(DuplicateUserName),
                Description = $"Имя пользователя «{userName}» уже занято"
            };

        public override IdentityError DuplicateEmail(string email) =>
            new()
            {
                Code = nameof(DuplicateEmail),
                Description = $"Email «{email}» уже зарегистрирован"
            };

        public override IdentityError InvalidEmail(string? email) =>
            new()
            {
                Code = nameof(InvalidEmail),
                Description = "Некорректный email"
            };

        public override IdentityError PasswordMismatch() =>
            new()
            {
                Code = nameof(PasswordMismatch),
                Description = "Неверный пароль"
            };
    }
}
