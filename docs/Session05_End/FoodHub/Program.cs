using FoodHub.Binders;
using FoodHub.Data;
using FoodHub.Filters;
using FoodHub.Helpers;
using FoodHub.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.ModelBinderProviders.Insert(0, new FlexibleDecimalModelBinderProvider());
    options.Filters.Add<ActionTimingFilter>();
});

// Session 4: URLs بحروف صغيرة → /admin/restaurants بدل /Admin/Restaurants (أحسن للـ SEO)
builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ===== Session 5: Caching =====
builder.Services.AddMemoryCache();                         // Data Cache (IMemoryCache)
builder.Services.AddOutputCache(options =>                 // Output Cache (صفحات HTML كاملة)
{
    options.AddPolicy("Restaurants", policy => policy
        .Expire(TimeSpan.FromSeconds(60))
        .SetVaryByQuery("q", "category")                   // نسخة مختلفة لكل بحث
        .Tag(CacheKeys.RestaurantsTag));                   // عشان نقدر نمسحهم مرة واحدة
});
builder.Services.AddSingleton<ICatalogCacheInvalidator, CatalogCacheInvalidator>();

// ===== Session 5: Typed HttpClient لـ API خارجي =====
builder.Services.AddHttpClient<ICurrencyService, CurrencyService>(client =>
{
    client.BaseAddress = new Uri("https://open.er-api.com/");
    client.Timeout = TimeSpan.FromSeconds(3);              // الـ API الخارجي بطيء؟ منستناهوش للأبد
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.UseOutputCache();   // Session 5: بعد UseRouting (وبعد UseCors لو موجود)

app.MapStaticAssets();

// Session 4: الترتيب مهم — الأكثر تحديداً الأول، والـ default في الآخر

// (1) Areas: /admin/restaurants/edit/3
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// (2) SEO: /r/pizza-corner بدل /Restaurants/Details/2
app.MapControllerRoute(
    name: "restaurant",
    pattern: "r/{slug:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Details" });

// (3) SEO: /cuisine/pizza بدل /Restaurants?category=pizza
app.MapControllerRoute(
    name: "cuisine",
    pattern: "cuisine/{category:regex(^[a-z0-9-]+$)}",
    defaults: new { controller = "Restaurants", action = "Index" });

// (4) Default
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
