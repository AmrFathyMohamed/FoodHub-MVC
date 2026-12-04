using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Filters;
using FoodHub.Helpers;
using FoodHub.Models;
using FoodHub.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());
    options.Filters.Add<ActionTimingFilter>();

    // Session 6: CSRF protection على كل POST/PUT/DELETE في المشروع تلقائياً
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Session 6: Identity =====
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;                    // Brute-force protection
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();                                       // للـ Reset password tokens

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/accessdenied";
    options.Cookie.Name = ".FoodHub.Auth";
    options.Cookie.HttpOnly = true;                                    // JavaScript ميقدرش يقراها (XSS)
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;           // HTTPS بس
    options.Cookie.SameSite = SameSiteMode.Lax;                        // CSRF
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;

    // طلبات الـ AJAX: بدل Redirect لصفحة Login (302 → HTML) نرجّع 401/403 → الـ JS يتصرف
    options.Events.OnRedirectToLogin = ctx => RedirectOrStatus(ctx.Request, ctx.Response, ctx.RedirectUri, 401);
    options.Events.OnRedirectToAccessDenied = ctx => RedirectOrStatus(ctx.Request, ctx.Response, ctx.RedirectUri, 403);
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanManageOrders", policy => policy.RequireRole(AppRoles.Admin, AppRoles.Owner));

// ===== Session 6: Session State (الكارت) =====
builder.Services.AddDistributedMemoryCache();     // مكان تخزين الـ Session (Redis في الـ Production)
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".FoodHub.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, SessionCartService>();

// ===== Session 5: Caching =====
builder.Services.AddMemoryCache();
builder.Services.AddOutputCache(options =>
{
    options.AddPolicy("Restaurants", policy => policy
        .Expire(TimeSpan.FromSeconds(60))
        .SetVaryByQuery("q", "category")
        .Tag(CacheKeys.RestaurantsTag));
});
builder.Services.AddSingleton<ICatalogCacheInvalidator, CatalogCacheInvalidator>();

builder.Services.AddHttpClient<ICurrencyService, CurrencyService>(client =>
{
    client.BaseAddress = new Uri("https://open.er-api.com/");
    client.Timeout = TimeSpan.FromSeconds(3);
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();                         // Strict-Transport-Security: المتصفح يستخدم HTTPS بس
}

app.UseHttpsRedirection();
app.UseRouting();

// Session 6: الترتيب مهم — مين إنت؟ وبعدين مسموحلك؟
app.UseAuthentication();
app.UseAuthorization();

app.UseSession();
app.UseOutputCache();                      // بعد Authentication → المستخدم المسجّل ميشوفش صفحة متكيّشة لغيره

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "restaurant",
    pattern: "r/{slug:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Details" });

app.MapControllerRoute(
    name: "cuisine",
    pattern: "cuisine/{category:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Index" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Session 6: Roles + حسابات تجريبية
await DbSeeder.SeedAsync(app.Services);

app.Run();

static Task RedirectOrStatus(HttpRequest request, HttpResponse response, string redirectUri, int statusCode)
{
    if (request.Headers.XRequestedWith == "XMLHttpRequest")
        response.StatusCode = statusCode;
    else
        response.Redirect(redirectUri);
    return Task.CompletedTask;
}
