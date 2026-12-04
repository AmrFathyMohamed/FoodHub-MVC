using FoodHub.Data;
using FoodHub.Mappers;
using FoodHub.Models;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;

    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Restaurants?category=pizza&q=corner
    public async Task<IActionResult> Index(string? category, string? q)
    {
        var query = _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.Reviews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(r => r.Category!.Slug == category);

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(r => r.Name.Contains(q) || (r.Description != null && r.Description.Contains(q)));

        var restaurants = await query
            .OrderByDescending(r => r.IsOpen)
            .ThenBy(r => r.Name)
            .ToListAsync();

        // Session 3: نبعت بيانات إضافية للـ View غير الـ Model
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();  // dynamic
        ViewData["CurrentCategory"] = category;                                                          // dictionary
        ViewData["Search"] = q;

        return View(restaurants);
    }

    // GET /Restaurants/Details/2
    public async Task<IActionResult> Details(int id)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name))
            .Include(r => r.Reviews.OrderByDescending(rv => rv.CreatedAt))
            .FirstOrDefaultAsync(r => r.Id == id);

        if (restaurant is null)
            return NotFound();

        return View(restaurant);
    }

    // GET /Restaurants/Create → فورم فاضي
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var vm = new RestaurantFormViewModel();
        await FillCategoriesAsync(vm);
        return View(vm);
    }

    // POST /Restaurants/Create → الفورم اتبعت
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RestaurantFormViewModel vm)
    {
        if (await _db.Restaurants.AnyAsync(r => r.Slug == vm.Slug))
            ModelState.AddModelError(nameof(vm.Slug), "This slug is already used by another restaurant.");

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(vm);     // الـ dropdown مبيرجعش مع الفورم — لازم نملاه تاني
            return View(vm);                    // نفس الفورم + رسايل الأخطاء + القيم اللي كتبها
        }

        var restaurant = new Restaurant();
        vm.ApplyTo(restaurant);
        _db.Restaurants.Add(restaurant);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"Restaurant '{restaurant.Name}' was created.";
        return RedirectToAction(nameof(Details), new { id = restaurant.Id });   // PRG: Post → Redirect → Get
    }

    // GET /Restaurants/Edit/2
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        var vm = restaurant.ToFormViewModel();
        await FillCategoriesAsync(vm);
        return View(vm);
    }

    // POST /Restaurants/Edit/2
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RestaurantFormViewModel vm)
    {
        if (id != vm.Id)
            return BadRequest();

        if (await _db.Restaurants.AnyAsync(r => r.Slug == vm.Slug && r.Id != id))
            ModelState.AddModelError(nameof(vm.Slug), "This slug is already used by another restaurant.");

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(vm);
            return View(vm);
        }

        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        vm.ApplyTo(restaurant);               // Tracked entity → EF هيعمل UPDATE للأعمدة اللي اتغيرت بس
        await _db.SaveChangesAsync();

        TempData["Success"] = "Changes saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // GET /Restaurants/Delete/2 → صفحة تأكيد
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems)
            .FirstOrDefaultAsync(r => r.Id == id);

        return restaurant is null ? NotFound() : View(restaurant);
    }

    // POST /Restaurants/Delete/2 — نفس الـ URL بس اسم الـ method مختلف (ActionName)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var restaurant = await _db.Restaurants.FindAsync(id);
        if (restaurant is null)
            return NotFound();

        _db.Restaurants.Remove(restaurant);
        await _db.SaveChangesAsync();

        TempData["Success"] = $"'{restaurant.Name}' was deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillCategoriesAsync(RestaurantFormViewModel vm)
    {
        var categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        vm.Categories = new SelectList(categories, nameof(Category.Id), nameof(Category.Name), vm.CategoryId);
    }
}
