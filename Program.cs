using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Filters;
using FoodHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FoodHub.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // S2: الـ Custom Model Binder في أول القائمة عشان ياخد الأولوية
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());

    // S3: Global Action Filter — بيشتغل على كل Action في المشروع
    options.Filters.Add<ActionTimingFilter>();
});

// S4: URLs بحروف صغيرة → /admin/restaurants بدل /Admin/Restaurants (أحسن للـ SEO)
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== S6: Identity =====
// AddDefaultIdentity = Identity + صفحات الـ UI الجاهزة (Login/Register...) + Token Providers
builder.Services.AddDefaultIdentity<AppUser>(options =>
{
    // مفيش Email Sender حقيقي → لو true محدش هيعرف يعمل Login (مستني تأكيد إيميل عمره ما هيوصل)
    options.SignIn.RequireConfirmedAccount = false;
    // مفيش حسابين بنفس الإيميل
    options.User.RequireUniqueEmail = true;

    // شروط الباسورد: 8 حروف + رقم + Capital + رمز (زي Admin@1234)
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    // Brute force: 5 محاولات غلط → الحساب يتقفل 5 دقايق (بيشتغل لأن lockoutOnFailure: true في Login)
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
})
    .AddRoles<IdentityRole>()                                   // من غيره مفيش RoleManager ولا [Authorize(Roles)]
    .AddEntityFrameworkStores<AppDbContext>()                   // الـ Users والـ Roles في نفس داتابيز FoodHub
    .AddClaimsPrincipalFactory<AppClaimsPrincipalFactory>();    // ⚠️ بعد AddRoles — بتضيف Claim الاسم

// الكوكي بتاعة الـ Login: صفحات التحويل + مدة الصلاحية
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
    options.SlidingExpiration = true;   // كل ما اليوزر يستخدم الموقع المدة تتجدد

    // طلبات AJAX/fetch: نرجّع 401 (مش عامل Login) أو 403 (مش مسموحله) بدل Redirect لصفحة HTML
    // عشان الـ JavaScript يفهم الرد ويتصرف
    options.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        }
        else
        {
            ctx.Response.Redirect(ctx.RedirectUri);
        }
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        }
        else
        {
            ctx.Response.Redirect(ctx.RedirectUri);
        }
        return Task.CompletedTask;
    };
});

// Policies: قواعد بأسماء → [Authorize(Policy = "...")]
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CanManageOrders", p => p.RequireRole(AppRoles.Admin, AppRoles.Owner));
});

// صفحات الـ Identity (Login/Register/...) عبارة عن Razor Pages → لازم نسجّلها
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

// S4: الترتيب مهم — الأكثر تحديداً الأول، والـ default في الآخر

// (1) Areas: /admin → Dashboard (مش Home — مفيش HomeController في الـ Admin)
//     {area:exists} = Constraint: يتطابق بس لو فيه Area بالاسم ده فعلاً
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// (2) SEO: /r/pizza-corner بدل /Restaurants/Details/2
//     regex → حروف صغيرة وأرقام وشَرطة بس، غير كده الـ route مش هيتطابق
app.MapControllerRoute(
    name: "restaurant",
    pattern: "r/{slug:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Details" });

// (3) SEO: /cuisine/pizza بدل /Restaurants?category=pizza
//     الـ URL مفيهوش controller/action → بنحددهم إحنا في defaults
app.MapControllerRoute(
    name: "cuisine",
    pattern: "cuisine/{category:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Index" });

// (4) Default — دايماً في الآخر
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Routes صفحات الـ Identity: /Identity/Account/Login ...
// S6: Routes صفحات الـ Identity (Razor Pages): /Identity/Account/Login ...
app.MapRazorPages().WithStaticAssets();

// S6: مع كل تشغيل → يتأكد إن الـ Roles وحسابات Admin/Owner موجودة
await DbSeeder.SeedIdentityAsync(app.Services);

app.Run();
