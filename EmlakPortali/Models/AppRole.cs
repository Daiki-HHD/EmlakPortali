using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    // Rol tablosu (AspNetRoles). Sistem rolleri: Admin, Moderator, Uye
    public class AppRole : IdentityRole
    {
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string Uye = "Uye";
        public const string Staff = Admin + "," + Moderator;   // [Authorize(Roles = AppRole.Staff)]

        public static readonly string[] SystemRoles = { Admin, Moderator, Uye };
    }
}
