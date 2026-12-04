using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class RestaurantsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ICurrencyService _currency;

    public RestaurantsController(AppDbContext db, ICurrencyService currency)
    {
        _db = db;
        _currency = currency;
    }

    // GET /restaurants · /cuisine/pizza · /restaurants?q=koshary
    // S5: Output Cache → الصفحة كلها (HTML) بتتخزن 60 ثانية (Policy في Program.cs)
    [OutputCache(PolicyName = "Restaurants")]
    public async Task<IActionResult> Index(string? category, string? q)
    {
        ViewBag.Categories = await _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
        ViewData["CurrentCategory"] = category;
        ViewData["Search"] = q;
        return View(await FilterAsync(category, q));
    }

    // GET /restaurants/search?q=piz&category=  → Partial (الجريد بس) للـ AJAX
    [OutputCache(PolicyName = "Restaurants")]
    public async Task<IActionResult> Search(string? category, string? q)
    {
        return PartialView("_RestaurantGrid", await FilterAsync(category, q));   // HTML من غير Layout
    }

    // GET /r/pizza-corner
    // مفيش OutputCache هنا: الصفحة فيها فورم POST → Anti-forgery cookie → Output Cache بيرفض يخزّن رد فيه Set-Cookie
    public async Task<IActionResult> Details(string slug)
    {
        var restaurant = await _db.Restaurants
            .AsNoTracking()
            .Include(r => r.Category)
            .Include(r => r.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name))
            .Include(r => r.Reviews.OrderByDescending(rv => rv.CreatedAt).ThenByDescending(rv => rv.Id))
            .FirstOrDefaultAsync(r => r.Slug == slug);

        if (restaurant is null)
            return NotFound();

        // أول صفحة تقييمات بتترندر من السيرفر — الباقي بالـ AJAX (Load more)
        var firstPage = restaurant.Reviews.Take(ReviewsController.PageSize).ToList();
        ViewBag.ReviewPage = new ReviewPageViewModel(restaurant.Id, firstPage,
            restaurant.Reviews.Count > ReviewsController.PageSize ? 2 : null);

        // Typed HttpClient → سعر الدولار (null لو الـ API الخارجي واقع)
        ViewData["UsdRate"] = await _currency.GetEgpToUsdRateAsync(HttpContext.RequestAborted);

        return View(restaurant);
    }

    // نفس الـ query بتاع Index و Search → في مكان واحد
    private async Task<List<Restaurant>> FilterAsync(string? category, string? q)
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

        return await query
            .OrderByDescending(r => r.IsOpen)
            .ThenBy(r => r.Name)
            .ToListAsync();
    }
}
