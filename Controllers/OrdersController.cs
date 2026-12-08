using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

// [Authorize] على الـ Controller كله → لازم Login لأي Action هنا
[Authorize]
public class OrdersController : Controller
{
    private readonly AppDbContext _db;
    private readonly ICartService _cart;
    private readonly UserManager<AppUser> _userManager;
    private readonly IOrderNotifier _notifier;   // S7: SignalR

    public OrdersController(AppDbContext db, ICartService cart, UserManager<AppUser> userManager, IOrderNotifier notifier)
    {
        _db = db;
        _cart = cart;
        _userManager = userManager;
        _notifier = notifier;
    }

    // GET /orders  → أوردراتي
    public async Task<IActionResult> Index()
    {
        var userId = _userManager.GetUserId(User);
        var orders = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Where(o => o.UserId == userId)               // ⚠️ أوردرات المستخدم ده بس
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return View(orders);
    }

    // GET /orders/details/5
    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .AsNoTracking()
            .Include(o => o.Restaurant)
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
            return NotFound();

        // IDOR protection: أي حد ممكن يغيّر الـ id في الـ URL → لازم نتأكد إن الأوردر بتاعه
        if (order.UserId != _userManager.GetUserId(User) && !User.IsInRole(AppRoles.Admin))
            return Forbid();

        return View(order);
    }

    // GET /orders/checkout
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var cart = _cart.Get();
        if (cart.IsEmpty)
            return RedirectToAction("Index", "Cart");

        var restaurant = await _db.Restaurants.AsNoTracking().FirstOrDefaultAsync(r => r.Id == cart.RestaurantId);
        if (restaurant is null)
        {
            _cart.Clear();                      // المطعم اتمسح بعد ما المستخدم حط أصناف في الكارت
            return RedirectToAction("Index", "Cart");
        }

        var user = await _userManager.GetUserAsync(User);
        return View(new CheckoutViewModel
        {
            CustomerName = user?.FullName ?? "",
            Phone = user?.PhoneNumber ?? "",
            DeliveryAddress = user?.DefaultAddress ?? "",
            Cart = cart,
            DeliveryFee = restaurant.DeliveryFee,
            MinOrder = restaurant.MinOrder
        });
    }

    // POST /orders/checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(CheckoutViewModel vm)
    {
        var cart = _cart.Get();
        if (cart.IsEmpty)
            return RedirectToAction("Index", "Cart");

        var restaurant = await _db.Restaurants.FirstOrDefaultAsync(r => r.Id == cart.RestaurantId);
        if (restaurant is null || !restaurant.IsOpen)
        {
            TempData["Error"] = "This restaurant is not accepting orders right now.";
            return RedirectToAction("Index", "Cart");
        }

        // الأسعار من الداتابيز تاني (ممكن تكون اتغيرت من ساعة ما اتحطت في الكارت)
        var ids = cart.Items.Select(i => i.MenuItemId).ToList();
        var menu = await _db.MenuItems
            .Where(m => ids.Contains(m.Id) && m.RestaurantId == restaurant.Id && m.IsAvailable)
            .ToDictionaryAsync(m => m.Id);

        if (menu.Count != ids.Count)
            ModelState.AddModelError(string.Empty, "Some items are no longer available. Please review your cart.");

        var items = cart.Items
            .Where(i => menu.ContainsKey(i.MenuItemId))
            .Select(i => new OrderItem
            {
                MenuItemId = i.MenuItemId,
                Name = menu[i.MenuItemId].Name,
                UnitPrice = menu[i.MenuItemId].Price,
                Quantity = i.Quantity
            })
            .ToList();

        var subtotal = items.Sum(i => i.LineTotal);
        if (subtotal < restaurant.MinOrder)
            ModelState.AddModelError(string.Empty, $"Minimum order for {restaurant.Name} is {restaurant.MinOrder:0} EGP.");

        if (!ModelState.IsValid)
        {
            vm.Cart = cart;
            vm.DeliveryFee = restaurant.DeliveryFee;
            vm.MinOrder = restaurant.MinOrder;
            return View(vm);
        }

        var order = new Order
        {
            OrderNumber = $"FH-{DateTime.UtcNow:yyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}",
            UserId = _userManager.GetUserId(User)!,
            RestaurantId = restaurant.Id,
            CustomerName = vm.CustomerName.Trim(),
            Phone = vm.Phone.Replace(" ", ""),
            DeliveryAddress = vm.DeliveryAddress.Trim(),
            Notes = vm.Notes?.Trim(),
            Subtotal = subtotal,
            DeliveryFee = restaurant.DeliveryFee,
            Total = subtotal + restaurant.DeliveryFee,
            Items = items
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();          // Order + OrderItems في Transaction واحدة — يا كله يا ولا حاجة

        // نحفظ العنوان والموبايل للمرة الجاية
        var user = await _userManager.GetUserAsync(User);
        if (user is not null)
        {
            user.DefaultAddress = order.DeliveryAddress;
            user.PhoneNumber = order.Phone;
            await _userManager.UpdateAsync(user);
        }

        _cart.Clear();
        // S7: نبلّغ مطبخ المطعم لايف إن فيه أوردر جديد
        await _notifier.OrderPlacedAsync(order, restaurant.Name);
        TempData["Success"] = $"Order {order.OrderNumber} placed! 🎉";
        return RedirectToAction(nameof(Details), new { id = order.Id });
    }
}
