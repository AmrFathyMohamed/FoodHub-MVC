using System.Diagnostics;
using FoodHub.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodHub.Controllers;

public class HomeController : Controller
{
    // GET /  أو  /Home/Index
    public IActionResult Index()
    {
        ViewData["Title"] = "Home";
        ViewData["Tagline"] = "Order from the best restaurants in Assiut";
        return View();   // → Views/Home/Index.cshtml
    }

    public IActionResult Privacy() => View();

    // Session 4: Attribute Routing — الـ URL مكتوب على الـ Action نفسه
    // GET /about-us   (مش /Home/About)
    [HttpGet("/about-us")]
    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
