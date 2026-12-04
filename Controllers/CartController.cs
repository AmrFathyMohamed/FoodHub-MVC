using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

// الكارت شغال من غير Login (Session) — الـ Login مطلوب في الـ Checkout بس
public class CartController : Controller
{
    private readonly AppDbContext _db;
    private readonly ICartService _cart;

    public CartController(AppDbContext db, ICartService cart)
    {
        _db = db;
        _cart = cart;
    }

    // GET /cart
    public IActionResult Index() => View(_cart.Get());

    // GET /cart/summary → JSON للـ badge في الـ navbar
    // NoStore: الرد ده مختلف لكل زائر → ممنوع يتكيّش
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Summary()
    {
        var cart = _cart.Get();
        return Json(new { count = cart.Count, subtotal = cart.Subtotal });
    }

    // POST /cart/add   body: { "menuItemId": 4, "quantity": 1, "replace": false }
    // الـ Anti-Forgery Token جاي في Header اسمه RequestVerificationToken (الـ Global filter بيتحقق منه)
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddToCartRequest request)
    {
        // السعر والاسم من الداتابيز — مش من المتصفح أبداً (Price tampering)
        var item = await _db.MenuItems
            .AsNoTracking()
            .Include(m => m.Restaurant)
            .FirstOrDefaultAsync(m => m.Id == request.MenuItemId && m.IsAvailable);

        if (item?.Restaurant is null)
            return NotFound(new { message = "This item is not available." });

        if (!item.Restaurant.IsOpen)
            return BadRequest(new { message = $"{item.Restaurant.Name} is closed now." });

        var cart = _cart.Get();
        if (request.Replace)
            cart.Clear();

        var result = cart.Add(item.RestaurantId, item.Restaurant.Name, item.Restaurant.Slug,
                              item.Id, item.Name, item.Price, Math.Clamp(request.Quantity, 1, Cart.MaxQuantity));

        if (result == AddToCartResult.DifferentRestaurant)
            return Conflict(new { message = $"Your cart has items from {cart.RestaurantName}. Start a new cart?" });   // 409

        _cart.Save(cart);
        return Json(new { count = cart.Count, subtotal = cart.Subtotal, message = $"{item.Name} added 👍" });
    }

    // POST /cart/update (فورم عادي — PRG)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int menuItemId, int quantity)
    {
        var cart = _cart.Get();
        cart.SetQuantity(menuItemId, quantity);
        _cart.Save(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int menuItemId)
    {
        var cart = _cart.Get();
        cart.Remove(menuItemId);
        _cart.Save(cart);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        _cart.Clear();
        TempData["Success"] = "Cart cleared.";
        return RedirectToAction(nameof(Index));
    }
}
