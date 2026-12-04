using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Endpoints;
using FoodHub.Filters;
using FoodHub.Helpers;
using FoodHub.Hubs;
using FoodHub.Interfaces;
using FoodHub.Middleware;
using FoodHub.Models;
using FoodHub.Repositories;
using FoodHub.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===================== Services =====================

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());   // S2
    options.Filters.Add<ActionTimingFilter>();                                          // S3
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());                   // S6
});

builder.Services.AddRouting(options => options.LowercaseUrls = true);                  // S4

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// S6: Identity
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/accessdenied";
    options.Cookie.Name = ".FoodHub.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.Events.OnRedirectToLogin = ctx => RedirectOrStatus(ctx.Request, ctx.Response, ctx.RedirectUri, 401);
    options.Events.OnRedirectToAccessDenied = ctx => RedirectOrStatus(ctx.Request, ctx.Response, ctx.RedirectUri, 403);
});

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanManageOrders", policy => policy.RequireRole(AppRoles.Admin, AppRoles.Owner));

// S6: Session (Cart)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".FoodHub.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICartService, SessionCartService>();

// S5: Caching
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

// S7: Repository (Loosely coupled → Unit Tests)
builder.Services.AddScoped<IRestaurantRepository, RestaurantRepository>();

// S7: SignalR (Real-time)
builder.Services.AddSignalR();
builder.Services.AddSingleton<IOrderNotifier, SignalROrderNotifier>();

// S7: Health check (Azure / IIS / Docker بيسألوا عليه: السيرفر عايش؟)
builder.Services.AddHealthChecks();

var app = builder.Build();

// ===================== Pipeline =====================

// Development: صفحة Developer Exception (فيها Stack Trace) شغالة تلقائياً
// Production: صفحة Error محترمة من غير أي تفاصيل + Log
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/home/error");     // S7
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/home/status/{0}");   // S7: 404 / 403 → صفحة لطيفة بنفس الـ Layout
app.UseSecurityHeaders();                                  // S7: Custom Middleware

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();
app.UseOutputCache();

app.MapStaticAssets();

// S7: Endpoints مش Controllers
app.MapHub<OrderHub>("/hubs/orders");                     // SignalR
app.MapGet("/sitemap.xml", SitemapEndpoint.HandleAsync);  // "HTTP Handler"
app.MapHealthChecks("/health");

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

// عشان مشروع الـ Tests يقدر يشوف Program لو احتجنا Integration Tests بعدين
public partial class Program { }
