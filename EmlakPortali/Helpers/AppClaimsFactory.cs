using System.Security.Claims;
using EmlakPortali.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace EmlakPortali.Helpers
{
    // Üst menüde ad soyad ve fotoğraf göstermek için giriş cookie'sine iki claim daha ekliyorum
    public class AppClaimsFactory : UserClaimsPrincipalFactory<AppUser, AppRole>
    {
        public AppClaimsFactory(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, IOptions<IdentityOptions> options)
            : base(userManager, roleManager, options) { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);
            identity.AddClaim(new Claim("FullName", user.FullName ?? user.UserName));
            identity.AddClaim(new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png"));
            return identity;
        }
    }
}
