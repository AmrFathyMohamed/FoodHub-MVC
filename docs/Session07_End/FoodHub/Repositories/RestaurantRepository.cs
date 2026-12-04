using FoodHub.Data;
using FoodHub.Interfaces;
using FoodHub.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Repositories;

// نفس الـ queries اللي كانت في RestaurantsController — اتنقلت هنا بس
public class RestaurantRepository : IRestaurantRepository
{
    private readonly AppDbContext _db;

    public RestaurantRepository(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<Category>> GetCategoriesAsync(CancellationToken ct = default) =>
        _db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<List<Restaurant>> FilterAsync(string? category, string? q, CancellationToken ct = default)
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
            .ToListAsync(ct);
    }

    public Task<Restaurant?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        _db.Restaurants
            .AsNoTracking()
            .AsSplitQuery()                                // 3 Includes لـ collections → 3 queries أخف بدل JOIN ضخم
            .Include(r => r.Category)
            .Include(r => r.MenuItems.Where(m => m.IsAvailable).OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name))
            .Include(r => r.Reviews.OrderByDescending(rv => rv.CreatedAt).ThenByDescending(rv => rv.Id))
            .FirstOrDefaultAsync(r => r.Slug == slug, ct);
}
