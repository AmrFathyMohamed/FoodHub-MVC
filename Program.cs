using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Filters;
using FoodHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using FoodHub.Services;
using FoodHub.Helpers;
using FoodHub.Endpoints;
using FoodHub.Hubs;
using FoodHub.Middleware;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    // S2: الـ Custom Model Binder في أول القائمة عشان ياخد الأولوية
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());

    // S3: Global Action Filter — بيشتغل على كل Action في المشروع
    options.Filters.Add<ActionTimingFilter>();

    // S6: CSRF protection على كل POST/PUT/DELETE في المشروع تلقائياً
    // (لو نسيت [ValidateAntiForgeryToken] على Action → محمي برضه)
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// S4: URLs بحروف صغيرة → /admin/restaurants بدل /Admin/Restaurants (أحسن للـ SEO)
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== S5: Caching =====
builder.Services.AddMemoryCache();                         // Data Cache (IMemoryCache)
builder.Services.AddOutputCache(options =>                 // Output Cache (صفحات HTML كاملة)
{
    options.AddPolicy("Restaurants", policy => policy
        .Expire(TimeSpan.FromSeconds(60))
        .SetVaryByQuery("q", "category")                   // نسخة مختلفة لكل بحث
        .Tag(CacheKeys.RestaurantsTag));                   // عشان نقدر نمسحهم كلهم مرة واحدة
});
// Singleton: مش شايل state خاص بالـ request (والـ IOutputCacheStore و IMemoryCache نفسهم Singleton)
builder.Services.AddSingleton<ICatalogCacheInvalidator, CatalogCacheInvalidator>();

// ===== S5: Typed HttpClient لـ API خارجي =====
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>(client =>
{
    client.BaseAddress = new Uri("https://open.er-api.com/");
    client.Timeout = TimeSpan.FromSeconds(3);              // الـ API الخارجي بطيء؟ منستناهوش للأبد
});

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

    // S6 Security: حماية الكوكي نفسها
    options.Cookie.HttpOnly = true;                        // JavaScript ميقدرش يقراها (XSS)
    options.Cookie.SameSite = SameSiteMode.Lax;            // متتبعتش مع POST جاي من موقع تاني (CSRF)
    // HTTPS بس في الـ Production — وفي التطوير نسمح بـ http
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
        ? CookieSecurePolicy.SameAsRequest
        : CookieSecurePolicy.Always;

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

// ===== S6: Session State (الكارت) =====
builder.Services.AddDistributedMemoryCache();     // مكان تخزين الـ Session (Redis في الـ Production)
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".FoodHub.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);   // الكارت يفضل ساعتين من غير استخدام
});
builder.Services.AddHttpContextAccessor();         // SessionCartService محتاج يوصل للـ Session
builder.Services.AddScoped<ICartService, SessionCartService>();

// ===== S7: SignalR (Real-time) =====
builder.Services.AddSignalR();
// Singleton: IHubContext نفسه Singleton ومفيش state خاص بالـ request
builder.Services.AddSingleton<IOrderNotifier, SignalROrderNotifier>();

// ===== S7: Health check (IIS / Docker / Azure بيسألوا عليه: السيرفر عايش؟) =====
builder.Services.AddHealthChecks();

var app = builder.Build();

// S7: Development → Developer Exception Page (فيها Stack Trace) شغالة تلقائياً
//     Production  → صفحة Error محترمة من غير أي تفاصيل + Log (HomeController.Error)
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/home/error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStatusCodePagesWithReExecute("/home/status/{0}");   // S7: 404 → صفحة لطيفة بنفس الـ Layout
app.UseSecurityHeaders();                                  // S7: Custom Middleware (Security headers)
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseSession();                          // S6: الكارت
app.UseOutputCache();                      // S5: بعد Authentication → المستخدم المسجّل عمره ما ياخد صفحة متكيّشة

app.MapStaticAssets();

// S7: Endpoints مش Controllers
app.MapHub<OrderHub>("/hubs/orders");                      // SignalR Hub
app.MapGet("/sitemap.xml", SitemapEndpoint.HandleAsync);   // "HTTP Handler" قديماً → Minimal endpoint
app.MapHealthChecks("/health");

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
