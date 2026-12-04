using System.Security.Claims;
using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

public class ReviewsController : Controller
{
    public const int PageSize = 3;

    private readonly AppDbContext _db;
    private readonly ICatalogCacheInvalidator _cache;

    public ReviewsController(AppDbContext db, ICatalogCacheInvalidator cache)
    {
        _db = db;
        _cache = cache;
    }

    [HttpGet]
    public async Task<IActionResult> List(int restaurantId, int page = 1)
    {
        page = Math.Max(1, page);

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.RestaurantId == restaurantId)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize + 1)
            .ToListAsync();

        var hasMore = reviews.Count > PageSize;
        var model = new ReviewPageViewModel(restaurantId, reviews.Take(PageSize).ToList(), hasMore ? page + 1 : null);

        return PartialView("_ReviewPage", model);
    }

    // Session 6: لازم Login — والاسم جاي من الـ Claim مش من الفورم
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel vm)
    {
        if (!await _db.Restaurants.AnyAsync(r => r.Id == vm.RestaurantId))
            return NotFound();

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var review = new Review
        {
            RestaurantId = vm.RestaurantId,
            Rating = vm.Rating,
            Comment = vm.Comment?.Trim(),
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            CustomerName = User.FindFirstValue(AppClaims.FullName) ?? User.Identity!.Name!
        };
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        await _cache.InvalidateAsync(HttpContext.RequestAborted);

        return PartialView("~/Views/Restaurants/_ReviewItem.cshtml", review);
    }
}
