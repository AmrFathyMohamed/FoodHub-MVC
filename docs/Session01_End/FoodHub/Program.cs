var builder = WebApplication.CreateBuilder(args);

// (1) Services: بنقول للـ DI إن عندنا Controllers + Views (مش API بس زي FinShark)
builder.Services.AddControllersWithViews();

var app = builder.Build();

// (2) Pipeline: كل request بيعدّي على الـ middlewares دي بالترتيب
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();   // wwwroot (css, js, lib)

// (3) Conventional Routing: /{controller}/{action}/{id?}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
