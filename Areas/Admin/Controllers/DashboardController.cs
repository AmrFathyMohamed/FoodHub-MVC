using FoodHub.Areas.Admin.Models;
using FoodHub.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = AppRoles.Admin)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class DashboardController : Controller
{
    private readonly AppDbContext _db;

    public DashboardController(AppDbContext db)
    {
        _db = db;
    }

    // GET /admin
    public async Task<IActionResult> Index()
    {
        var today = DateTime.UtcNow.Date;
        var weekStart = today.AddDays(-6);

        // آخر 7 أيام: نجيب التاريخ والإجمالي بس (Projection) ونجمّع في C#
        var week = await _db.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= weekStart)
            .Select(o => new { o.CreatedAt, o.Total })
            .ToListAsync();

        // آخر 6 أوردرات — نجيبهم الأول (ToListAsync) وبعدين نحوّلهم لـ record (o.Status.ToString() مش بيتترجم SQL)
        var recent = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .OrderByDescending(o => o.CreatedAt)
            .Take(6)
            .ToListAsync();

        var vm = new DashboardViewModel
        {
            Restaurants = await _db.Restaurants.CountAsync(),
            OpenNow = await _db.Restaurants.CountAsync(r => r.IsOpen),
            MenuItems = await _db.MenuItems.CountAsync(),
            Reviews = await _db.Reviews.CountAsync(),

            OrdersToday = week.Count(o => o.CreatedAt >= today),
            RevenueToday = week.Where(o => o.CreatedAt >= today).Sum(o => o.Total),

            // 7 أيام حتى لو يوم مفيهوش أوردرات (Enumerable.Range)
            Week = Enumerable.Range(0, 7)
                .Select(i => weekStart.AddDays(i))
                .Select(d => new DailyOrders(d.ToString("ddd"), week.Count(o => o.CreatedAt.Date == d)))
                .ToList(),

            RecentOrders = recent
                .Select(o => new RecentOrder(o.Id, o.CustomerName, o.Restaurant?.Name ?? "-", o.Total,
                                             o.Status.ToString(), o.CreatedAt.ToLocalTime()))
                .ToList()
        };

        return View(vm);
    }
}
