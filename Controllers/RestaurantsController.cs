using FoodHub.Data;
using FoodHub.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

// S4: الـ Controller العام بقى للعرض بس — الإدارة اتنقلت لـ Areas/Admin
public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;

    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }
    
    // GET /restaurants           ← default route
    // GET /cuisine/pizza          ← route "cuisine" (category جاية من الـ URL)
    // GET /restaurants?q=koshary  ← q جاية من الـ Query String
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

        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        ViewData["CurrentCategory"] = category;
        ViewData["Search"] = q;

        return View(restaurants);
    }

    // GET /r/pizza-corner   ← route "restaurant" — الـ slug بدل الـ id
    public async Task<IActionResult> Details(string slug)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name))
            .Include(r => r.Reviews.OrderByDescending(rv => rv.CreatedAt))
            .FirstOrDefaultAsync(r => r.Slug == slug);

        if (restaurant is null)
            return NotFound();

        return View(restaurant);
    }


    public async Task<IActionResult> Search(string? category, string? q)
    {
        return PartialView("_RestaurantGrid", await FilterAsync(category, q));
    }
    
    private async Task<List<Restaurant>> FilterAsync (string? category, string? q)
    {
        var query = _db.Restaurants.AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.Reviews)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(r => r.Category!.Slug == category);
        }

        if (!string.IsNullOrWhiteSpace(q))
        {
            query = query.Where(r => r.Name.Contains(q) || (r.Description != null && r.Description.Contains(q)));
        }

        return await query.OrderByDescending(r => r.IsOpen).ThenBy(r=>r.Name).ToListAsync();
    }

}
