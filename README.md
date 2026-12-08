# 🍔 FoodHub — ASP.NET Core MVC (.NET 10)

موقع طلب أكل من مطاعم أسيوط — مشروع تدريبي (DEPI) بيغطي ASP.NET Core MVC من الأساسيات لحد Identity والـ Caching والـ Session والـ SignalR.

## ✅ اللي اتعمل في المشروع ده

| Session | المحتوى | الحالة |
|---|---|---|
| 1 | MVC Basics: Models / Views / Controllers / Routing | ✅ |
| 2 | EF Core + SQL Server · Relations · Seed · Custom Model Binder · Custom Validation | ✅ |
| 3 | CRUD · ViewModels · Mappers · Partial Views · Client Validation · Action Filter | ✅ |
| 4 | SEO Routes (`/r/{slug}`) · Admin **Area** · Layouts & Sections · **View Component** · **Tag Helper** · Theme | ✅ |
| 5 | AJAX (بحث لايف + تقييمات) · Web API جوه MVC · Typed **HttpClient** · **Caching** (Output / Memory / Response) | ✅ |
| 6 | **Identity بالـ Scaffold** (Register / Login / Manage / Lockout) · Roles · Claims · Policy · Security (CSRF / Cookies / Open Redirect / XSS / IDOR) · **Session Cart** · Checkout · My orders · Dashboard بداتا حقيقية | ✅ |
| 7 | Error handling (صفحة Error + 404) · **Logging** منظّم · **Custom Middleware** (Security headers) · Endpoints (`sitemap.xml` · `/health`) · **SignalR** (أوردرات لايف للمطبخ + تتبّع الأوردر للعميل) · لوحة أوردرات الـ Owner | ✅ (Repository / Tests / Docker كمرجع في `docs/Session07_End`) |

## 📁 فين كل حاجة

| الفولدر | فيه إيه |
|---|---|
| `Controllers/` | صفحات الموقع العام + `Api/` (JSON) + Cart + Orders + Reviews |
| `Areas/Admin/` | لوحة الأدمن (CRUD مطاعم / منيو / أنواع + Dashboard) للـ Admin · **Live orders** للـ Admin والـ Owner |
| `Areas/Identity/` | صفحات Login / Register / Manage (Scaffold من Visual Studio) |
| `Models/` | الـ Entities (Restaurant, MenuItem, Order, AppUser ...) |
| `ViewModels/` · `Dtos/` · `Mappers/` | داتا الفورمات والـ API والتحويل |
| `Data/` | `AppDbContext` · SeedData · `AppRoles` · `DbSeeder` |
| `Services/` | الكارت · الكاش · الـ HttpClient · Claims Factory · `IOrderNotifier` (SignalR) |
| `Hubs/` · `Middleware/` · `Endpoints/` | SignalR Hub · Security headers · `sitemap.xml` |
| `ViewComponents/` · `TagHelpers/` · `Filters/` · `Binders/` · `Validation/` | امتدادات الـ MVC |
| `docs/` | **نسخة كاملة من المشروع في آخر كل Session** + شرح كل جزء ← [docs/README.md](docs/README.md) |

## ▶️ التشغيل

1. `appsettings.json` → `DefaultConnection` (SQL Server Express: `FoodHubDB`)
2. Package Manager Console: `Update-Database`
3. F5 — الـ Seeder بيعمل الـ Roles وحسابات تجريبية من قسم `Seed` في الـ appsettings:
   - Admin → `admin@foodhub.com` (يدخل `/admin`)
   - Owner → `owner@foodhub.com` (صاحب مطعم الكشري)
   - أي حد يعمل Register → **Customer**

## 🔗 أهم الـ URLs

`/restaurants` · `/r/koshary-el-tahrir` · `/cuisine/pizza` · `/cart` · `/orders` · `/admin` · `/admin/orders` (Live) · `/api/restaurants` · `/Identity/Account/Login` · `/Identity/Account/Manage` · `/sitemap.xml` · `/health`

## 📡 تجربة SignalR (Session 7)

1. Browser عادي: ادخل بـ `owner@foodhub.com` → **🧑‍🍳 Kitchen** (`/admin/orders`)
2. Browser تاني (Incognito): اعمل Register كـ Customer → اطلب من **Koshary El Tahrir** → Checkout
3. الأوردر بيظهر عند الـ Owner **لايف** (Toast) من غير Refresh
4. الـ Owner يغيّر الحالة → صفحة الأوردر عند العميل تتحدّث لوحدها
