using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Areas.Admin.Controllers;

// S7: لوحة المطبخ — Admin يشوف الكل، Owner يشوف مطاعمه بس
// Policy مش Role: "CanManageOrders" = Admin أو Owner → الـ Owner يدخل هنا بس ومش باقي الـ Admin
[Area("Admin")]
[Authorize(Policy = "CanManageOrders")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;
    private readonly IOrderNotifier _notifier;

    public OrdersController(AppDbContext db, UserManager<AppUser> userManager, IOrderNotifier notifier)
    {
        _db = db;
        _userManager = userManager;
        _notifier = notifier;
    }

    // GET /admin/orders
    public async Task<IActionResult> Index()
    {
        var query = _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
            .AsQueryable();

        if (!User.IsInRole(AppRoles.Admin))
        {
            var userId = _userManager.GetUserId(User);
            query = query.Where(o => o.Restaurant!.OwnerId == userId);
        }

        var orders = await query
            .OrderBy(o => o.Status == OrderStatus.Delivered || o.Status == OrderStatus.Cancelled)   // المفتوح الأول
            .ThenByDescending(o => o.CreatedAt)
            .Take(50)
            .ToListAsync();

        return View(orders);
    }

    // POST /admin/orders/updatestatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _db.Orders.Include(o => o.Restaurant).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
            return NotFound();

        // Owner بيحاول يغيّر أوردر مطعم مش بتاعه؟ → 403
        if (!User.IsInRole(AppRoles.Admin) && order.Restaurant!.OwnerId != _userManager.GetUserId(User))
            return Forbid();

        if (!Enum.IsDefined(status))
            return BadRequest();

        order.Status = status;
        await _db.SaveChangesAsync();
        await _notifier.StatusChangedAsync(order);              // العميل يشوف التغيير لحظياً 📡

        TempData["Success"] = $"{order.OrderNumber} → {status}";
        return RedirectToAction(nameof(Index));
    }
}
