using FoodHub.Data;
using FoodHub.Models;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers;

// Session 5: Controller بيرجّع Partial Views (قطع HTML) للـ AJAX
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

    // GET /reviews/list?restaurantId=1&page=2  → HTML partial (مش صفحة كاملة)
    [HttpGet]
    public async Task<IActionResult> List(int restaurantId, int page = 1)
    {
        page = Math.Max(1, page);

        var reviews = await _db.Reviews
            .AsNoTracking()
            .Where(r => r.RestaurantId == restaurantId)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize + 1)                    // واحد زيادة عشان نعرف فيه صفحة بعدها ولا لأ
            .ToListAsync();

        var hasMore = reviews.Count > PageSize;
        var model = new ReviewPageViewModel(restaurantId, reviews.Take(PageSize).ToList(), hasMore ? page + 1 : null);

        return PartialView("_ReviewPage", model);   // من غير Layout
    }

    // POST /reviews/create  (من fetch + FormData)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ReviewFormViewModel vm)
    {
        if (!await _db.Restaurants.AnyAsync(r => r.Id == vm.RestaurantId))
            return NotFound();

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);    // 400 + JSON فيه الأخطاء → الـ JS يعرضها

        var review = new Review
        {
            RestaurantId = vm.RestaurantId,
            Rating = vm.Rating,
            Comment = vm.Comment?.Trim(),
            CustomerName = vm.CustomerName.Trim()
        };
        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();
        await _cache.InvalidateAsync(HttpContext.RequestAborted);   // التقييم اتغيّر → الكاش قديم

        return PartialView("~/Views/Restaurants/_ReviewItem.cshtml", review);
    }
}
