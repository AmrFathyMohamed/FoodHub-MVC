using FoodHub.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

[Area("Admin")]                       // من غيرها الـ Controller مش هيتربط بالـ Area
[Authorize(Roles = AppRoles.Admin)]   // Session 6: الـ Admin بس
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
        ViewData["Restaurants"] = await _db.Restaurants.CountAsync();
        ViewData["OpenNow"] = await _db.Restaurants.CountAsync(r => r.IsOpen);
        ViewData["MenuItems"] = await _db.MenuItems.CountAsync();
        ViewData["Reviews"] = await _db.Reviews.CountAsync();
        return View();
    }
}
