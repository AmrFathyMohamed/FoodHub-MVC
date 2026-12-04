using FoodHub.Data;
using FoodHub.Helpers;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace FoodHub.ViewComponents;

public class CategoryMenuViewComponent : ViewComponent
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;

    public CategoryMenuViewComponent(AppDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        // Session 5: الـ menu ده في كل صفحة → من غير كاش = query في كل request
        var items = await _cache.GetOrCreateAsync(CacheKeys.CategoryMenu, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return await _db.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new CategoryMenuItem(c.Name, c.Slug, c.Icon, c.Restaurants.Count))
                .ToListAsync();
        });

        return View(items);
    }
}
