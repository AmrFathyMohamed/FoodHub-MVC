using FoodHub.Models;

namespace FoodHub.Interfaces;

// Session 7: Loosely coupled — الـ Controller بيعتمد على Interface مش على DbContext
// → في الـ Unit Test نديله Mock بدل داتابيز حقيقية
public interface IRestaurantRepository
{
    Task<List<Category>> GetCategoriesAsync(CancellationToken ct = default);
    Task<List<Restaurant>> FilterAsync(string? category, string? q, CancellationToken ct = default);
    Task<Restaurant?> GetBySlugAsync(string slug, CancellationToken ct = default);
}
