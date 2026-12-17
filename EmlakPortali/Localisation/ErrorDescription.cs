using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Localisation
{
    // Identity'nin İngilizce hata mesajlarını Türkçeleştirdim
    public class ErrorDescription : IdentityErrorDescriber
    {
        private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

        public override IdentityError DuplicateUserName(string userName) => Error("DuplicateUserName", $"{userName} kullanıcı adı kayıtlıdır!");
        public override IdentityError DuplicateEmail(string email) => Error("DuplicateEmail", $"{email} e-posta adresi kayıtlıdır!");
        public override IdentityError InvalidUserName(string userName) => Error("InvalidUserName", "Kullanıcı adında sadece harf (Türkçe karakter olmadan) ve rakam kullanabilirsiniz!");
        public override IdentityError PasswordTooShort(int length) => Error("PasswordTooShort", $"Parola en az {length} karakter olmalıdır!");
        public override IdentityError PasswordRequiresDigit() => Error("PasswordRequiresDigit", "Parolada en az bir rakam olmalıdır!");
        public override IdentityError PasswordRequiresLower() => Error("PasswordRequiresLower", "Parolada en az bir küçük harf olmalıdır!");
        public override IdentityError PasswordRequiresUpper() => Error("PasswordRequiresUpper", "Parolada en az bir büyük harf olmalıdır!");
        public override IdentityError PasswordMismatch() => Error("PasswordMismatch", "Mevcut parola hatalı!");
        public override IdentityError DuplicateRoleName(string role) => Error("DuplicateRoleName", $"{role} rolü zaten var!");
    }
}
