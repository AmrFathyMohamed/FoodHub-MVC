# 📚 docs — نسخة FoodHub في آخر كل Session

كل فولدر هنا = **مشروع كامل منفصل** بيوضح FoodHub كان شكله إيه في **آخر** الـ Session دي.
تقدر تفتح أي واحد لوحده وتقارنه بالي قبله عشان تشوف إيه اللي اتضاف بالظبط.

> ⚠️ الفولدر ده **مش جزء من الـ Build** بتاع المشروع الرئيسي (مستبعد في `FoodHub.csproj` بـ `DefaultItemExcludes`).
> لو عايز تشغّل نسخة منهم: افتح الـ `FoodHub.csproj` اللي جوّاها لوحده وغيّر اسم الداتابيز في `appsettings.json` عشان متلمسش `FoodHubDB`.

---

## Session01_End — الأساسيات: MVC من غير داتابيز

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **Model** | `Models/Restaurant.cs` | شكل الداتا (كلاس عادي) |
| **Controller** | `Controllers/RestaurantsController.cs` | بيستقبل الـ Request ويختار الـ View |
| **View** | `Views/Restaurants/*.cshtml` | HTML + Razor بيعرض الداتا |
| Fake data | `Data/FakeRestaurants.cs` | List ثابتة بدل الداتابيز |
| Routing | `Program.cs` | `{controller=Home}/{action=Index}/{id?}` |

## Session02_End — EF Core + Model Binding + Validation

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **DbContext** | `Data/AppDbContext.cs` | الكوبري بين الكلاسات والـ SQL Server |
| Seed | `Data/SeedData.cs` | داتا أولية بـ `HasData` |
| Relations | `Models/Category`, `MenuItem`, `Review` | One-to-Many بين الجداول |
| **Model Binding** | `Binders/FlexibleDecimalModelBinder.cs` | Custom Binder يفهم `12,5` و `12.5` |
| **Validation** | `Validation/EgyptianPhoneAttribute.cs` | Custom Attribute لرقم موبايل مصري |

## Session03_End — CRUD + ViewModels + Filters

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **ViewModel** | `ViewModels/RestaurantFormViewModel.cs` | فورم منفصل عن الـ Entity (Overposting) |
| Mapper | `Mappers/RestaurantMappers.cs` | تحويل Entity ↔ ViewModel |
| **Action Filter** | `Filters/ActionTimingFilter.cs` | كود بيشتغل قبل/بعد كل Action (Header `X-Action-Ms`) |
| Partial Views | `Views/Shared/_*.cshtml` | أجزاء HTML بتتكرر |
| Client validation | `_ValidationScriptsPartial` | نفس الـ Validation في المتصفح |

## Session04_End — Routing + Areas + Layouts + View Components + Tag Helpers

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **SEO Routes** | `Program.cs` | `/r/{slug}` و `/cuisine/{category}` + Constraints |
| Slug | `Helpers/SlugHelper.cs` | "Pizza Corner" → `pizza-corner` |
| **Area** | `Areas/Admin/*` | لوحة تحكم منفصلة بـ Controllers و Layout خاص |
| **View Component** | `ViewComponents/CategoryMenuViewComponent.cs` | Partial ذكي عنده Logic + داتابيز (قايمة الأنواع) |
| **Tag Helper** | `TagHelpers/ActiveNavTagHelper.cs` | `fh-active` → يلوّن اللينك بتاع الصفحة الحالية |
| Layout Sections | `Views/Shared/_Layout.cshtml` | `@RenderSection("Hero")` / `Breadcrumbs` |

## Session05_End — AJAX + Web API + HttpClient + Caching

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **AJAX Partial** | `RestaurantsController.Search` + `_RestaurantGrid` | بحث لايف من غير Reload |
| AJAX Post | `Controllers/ReviewsController.cs` | تقييمات: Load more + إضافة |
| **Web API** | `Controllers/Api/RestaurantsApiController.cs` + `Dtos/` | JSON جوه نفس مشروع الـ MVC |
| **Typed HttpClient** | `Services/CurrencyService.cs` | السيرفر بيكلّم API خارجي (سعر الدولار) |
| **Caching** | `Helpers/CacheKeys.cs`, `Services/CatalogCacheInvalidator.cs` | Output Cache + Memory Cache + Response Cache ومسحهم لما الأدمن يعدّل |

## Session06_End — Identity + Security + Session (الكارت) + Orders

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **Identity** | `Models/AppUser.cs`, `Data/AppDbContext.cs` | Users/Roles في الداتابيز |
| Account | `Controllers/AccountController.cs` | Register/Login/Logout يدوي (في المشروع الرئيسي اتعمل بالـ **Scaffold** بدله) |
| **Roles/Claims/Policy** | `Data/AppRoles.cs`, `Program.cs` | `[Authorize(Roles)]` · Claim الاسم · Policy `CanManageOrders` |
| Seeder | `Data/DbSeeder.cs` | Roles + Admin + Owner |
| **Session State** | `Services/SessionCartService.cs`, `Models/Cart.cs` | الكارت متخزن في الـ Session |
| Orders | `Controllers/OrdersController.cs` | Checkout + أوردراتي + حماية IDOR |
| Security | `Program.cs` | CSRF Global · Cookie HttpOnly/SameSite · Lockout · Open Redirect |

## Session07_End — SignalR + Repository + Middleware + Tests + Docker

| الجزء | الملف | بيعمل إيه |
|---|---|---|
| **SignalR** | `Hubs/OrderHub.cs`, `Services/SignalROrderNotifier.cs` | حالة الأوردر بتتحدّث لايف |
| **Repository Pattern** | `Interfaces/IRestaurantRepository.cs`, `Repositories/` | فصل الوصول للداتا عن الـ Controller |
| **Custom Middleware** | `Middleware/SecurityHeadersMiddleware.cs` | Headers أمان على كل Response |
| Minimal Endpoint | `Endpoints/SitemapEndpoint.cs` | `sitemap.xml` للـ SEO |
| Owner panel | `Areas/Admin/Controllers/OrdersController.cs` | لوحة أوردرات المطعم |
| **Unit Tests** | `../FoodHub.Tests/` | xUnit على Cart والـ Helpers والـ Controller |
| Deployment | `../Dockerfile`, `appsettings.Production.json` | تشغيل في Container |

---

## 🧭 MVC في سطرين لكل جزء

| الجزء | وصف بسيط |
|---|---|
| **Model** | كلاس بيمثل الداتا (جدول في الداتابيز) |
| **View** | صفحة `.cshtml` = HTML + Razor (`@`) بتعرض الـ Model |
| **Controller** | بيستقبل الـ Request → يجيب الداتا → يرجّع View أو JSON أو Redirect |
| **Action** | Method جوه الـ Controller = URL واحد |
| **Routing** | بيحوّل الـ URL لـ Controller + Action |
| **Model Binding** | بيحوّل الفورم/الـ Query/الـ JSON لـ Parameters و Objects لوحده |
| **Validation** | Attributes زي `[Required]` → `ModelState.IsValid` |
| **ViewModel** | كلاس مخصوص للصفحة (مش الـ Entity) → أمان + مرونة |
| **Partial View** | جزء HTML بيتكرر (`_Name.cshtml`) |
| **Layout** | الإطار المشترك (Navbar + Footer) و `@RenderBody()` |
| **View Component** | Partial عنده Logic وبيجيب داتا لوحده |
| **Tag Helper** | Attribute في الـ HTML بيتحوّل لكود C# (`asp-for`, `asp-action`, `fh-active`) |
| **Filter** | كود بيلف حوالين الـ Action (Authorize, Timing, AntiForgery) |
| **Middleware** | كود بيلف حوالين **كل** Request (Auth, Session, Cache, Static files) |
| **Area** | قسم منفصل جوه المشروع (Admin) |
| **DI** | `builder.Services.Add...` → الـ Controller ياخد اللي محتاجه في الـ Constructor |
| **EF Core** | `DbContext` + LINQ بدل SQL · Migrations لتغيير الجداول |
| **Identity** | Users + Passwords (Hash) + Roles + Claims + Cookie |
| **Session / TempData / Cookies** | حفظ State بين الـ Requests |
| **Caching** | Output (صفحة كاملة) · Memory (داتا) · Response (Headers للمتصفح) |
| **Web API** | Controller بيرجّع JSON بدل HTML |
| **SignalR** | السيرفر يبعت للمتصفح لايف (WebSockets) |
