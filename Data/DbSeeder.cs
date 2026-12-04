using FoodHub.Models;
using Microsoft.AspNetCore.Identity;

namespace FoodHub.Data;

// بيشتغل مع كل تشغيل: يتأكد إن الـ Roles والحسابات التجريبية موجودة (Idempotent — مبيكررش)
public static class DbSeeder
{
    public static async Task SeedIdentityAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();          // RoleManager/UserManager = Scoped → لازم Scope
        var sp = scope.ServiceProvider;
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var db = sp.GetRequiredService<AppDbContext>();

        // (1) الـ Roles
        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // (2) حسابات تجريبية من appsettings.Development.json بس — مفيش باسوردات في الكود
        await EnsureUserAsync(userManager, config["Seed:AdminEmail"], config["Seed:AdminPassword"], "FoodHub Admin", AppRoles.Admin);
        var owner = await EnsureUserAsync(userManager, config["Seed:OwnerEmail"], config["Seed:OwnerPassword"], "Koshary Owner", AppRoles.Owner);

        // (3) صاحب مطعم الكشري (Id = 1) — هنستخدمه في Phase 4 (لوحة الأوردرات)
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
            return null;   // في الـ Production مفيش Seed section → مفيش حسابات تجريبية

        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            user = new AppUser { UserName = email, Email = email, FullName = fullName, EmailConfirmed = true };
            var result = await users.CreateAsync(user, password);
            if (!result.Succeeded)
                throw new InvalidOperationException($"Seeding {email} failed: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        if (!await users.IsInRoleAsync(user, role))
            await users.AddToRoleAsync(user, role);

        return user;
    }
}