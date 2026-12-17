using Microsoft.AspNetCore.Identity;

namespace EmlakPortali.Models
{
    public class AppRole : IdentityRole
    {
        public const string Admin = "Admin";
        public const string Moderator = "Moderator";
        public const string Uye = "Uye";
        public const string Staff = Admin + "," + Moderator;

        public static readonly string[] SystemRoles = { Admin, Moderator, Uye };
    }
}
