using FoodHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;

    // Session 2: الـ DbContext جاي بالـ DI — نفس اللي عملناه في FinShark
    public RestaurantsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /Restaurants?category=pizza&q=corner
    public async Task<IActionResult> Index(string? category, string? q)
    {
        // LINQ to Entities: بنبني الـ query خطوة خطوة — مفيش SQL بيتنفّذ لحد ToListAsync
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
}
