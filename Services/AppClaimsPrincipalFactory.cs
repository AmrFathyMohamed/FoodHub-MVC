using FoodHub.Data;
using FoodHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace FoodHub.Services
{
    // S6 Identity: الكلاس ده هو اللي بيبني الـ User (ClaimsPrincipal) وقت الـ Login
    // بنزوّد Claim الاسم → يتخزن جوه الكوكي → نقراه في أي View بـ User.FindFirst(AppClaims.FullName)
    // من غير ما نروح للداتابيز كل Request
    // ⚠️ في Program.cs لازم .AddClaimsPrincipalFactory تيجي بعد .AddRoles (وإلا AddRoles يستبدلها)
    public class AppClaimsPrincipalFactory : UserClaimsPrincipalFactory<AppUser , IdentityRole>
    {
        public AppClaimsPrincipalFactory(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IOptions<IdentityOptions> options
            )
            :base(userManager,roleManager,options) { }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
        {
            // base: بيحط Id + UserName + Email + Roles + SecurityStamp
            var identity = await base.GenerateClaimsAsync(user);
            // إحنا: نزوّد الاسم الكامل
            identity.AddClaim(new Claim(AppClaims.FullName, user.FullName ?? string.Empty));
            return identity;
        }
    }
}
