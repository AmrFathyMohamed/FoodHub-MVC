using FoodHub.Models;
using Microsoft.AspNetCore.Identity;

namespace FoodHub.Data;

// بيشتغل مرة مع كل تشغيل: يتأكد إن الـ Roles والحسابات التجريبية موجودة
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var db = sp.GetRequiredService<AppDbContext>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // الحسابات التجريبية من appsettings.Development.json بس — مفيش باسوردات في الكود
        await EnsureUserAsync(userManager, config["Seed:AdminEmail"], config["Seed:AdminPassword"], "FoodHub Admin", AppRoles.Admin);
        var owner = await EnsureUserAsync(userManager, config["Seed:OwnerEmail"], config["Seed:OwnerPassword"], "Koshary Owner", AppRoles.Owner);

        // صاحب مطعم الكشري (Id = 1) — هنستخدمه في Session 7 (لوحة الأوردرات)
        if (owner is not null && await db.Restaurants.FindAsync(1) is { OwnerId: null } koshary)
        {
            koshary.OwnerId = owner.Id;
            await db.SaveChangesAsync();
        }
    }

    private static async Task<AppUser?> EnsureUserAsync(UserManager<AppUser> users, string? email, string? password,
                                                        string fullName, string role)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new AppUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Seeding {email} failed: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            await users.AddClaimAsync(user, new System.Security.Claims.Claim(AppClaims.FullName, fullName));
        }

        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);

        return user;
    }
}
