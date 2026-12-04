using FoodHub.Data;
using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Controllers;

// Session 1: أول Controller لينا — بيرجّع View (HTML) مش JSON زي FinShark
public class RestaurantsController : Controller
{
    // GET /Restaurants
    public IActionResult Index()
    {
        var restaurants = FakeRestaurants.All
            .OrderByDescending(r => r.Rating)
            .ToList();

        return View(restaurants);   // Model = List<Restaurant>
    }

    // GET /Restaurants/Details/2   ← الـ 2 جاية من {id?} في الـ route
    public IActionResult Details(int id)
    {
        var restaurant = FakeRestaurants.All.FirstOrDefault(r => r.Id == id);
        if (restaurant is null)
            return NotFound();      // 404 — نفس فكرة FinShark

        return View(restaurant);
    }
}
