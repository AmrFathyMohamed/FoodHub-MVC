using FoodHub.Interfaces;
using FoodHub.Services;
using FoodHub.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace FoodHub.Controllers;

// Session 7: مفيش AppDbContext هنا خالص — Interfaces بس → قابل للاختبار
public class RestaurantsController : Controller
{
    private readonly IRestaurantRepository _restaurants;
    private readonly ICurrencyService _currency;

    public RestaurantsController(IRestaurantRepository restaurants, ICurrencyService currency)
    {
        _restaurants = restaurants;
        _currency = currency;
    }

    [OutputCache(PolicyName = "Restaurants")]
    public async Task<IActionResult> Index(string? category, string? q)
    {
        var ct = HttpContext.RequestAborted;
        ViewBag.Categories = await _restaurants.GetCategoriesAsync(ct);
        ViewData["CurrentCategory"] = category;
        ViewData["Search"] = q;

        return View(await _restaurants.FilterAsync(category, q, ct));
    }

    [OutputCache(PolicyName = "Restaurants")]
    public async Task<IActionResult> Search(string? category, string? q)
    {
        return PartialView("_RestaurantGrid", await _restaurants.FilterAsync(category, q, HttpContext.RequestAborted));
    }

    public async Task<IActionResult> Details(string slug)
    {
        var ct = HttpContext.RequestAborted;
        var restaurant = await _restaurants.GetBySlugAsync(slug, ct);
        if (restaurant is null)
            return NotFound();

        var firstPage = restaurant.Reviews.Take(ReviewsController.PageSize).ToList();
        ViewBag.ReviewPage = new ReviewPageViewModel(restaurant.Id, firstPage,
            restaurant.Reviews.Count > ReviewsController.PageSize ? 2 : null);

        ViewData["UsdRate"] = await _currency.GetEgpToUsdRateAsync(ct);
        return View(restaurant);
    }
}
