using System.Diagnostics;
using FoodHub.Models;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace FoodHub.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IWebHostEnvironment _env;

    public HomeController(ILogger<HomeController> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        _env = env;
    }

    // GET /
    [OutputCache(Duration = 300)]     // S5
    public IActionResult Index()
    {
        ViewData["Title"] = "Home";
        ViewData["Tagline"] = "Order from the best restaurants in Assiut";
        return View();
    }

    public IActionResult Privacy() => View();

    [HttpGet("/about-us")]            // S4
    public IActionResult About() => View();

    // S7: للتجربة بس — بيرمي Exception عشان نشوف صفحة الـ Error (مقفول في Production)
    public IActionResult Boom()
    {
        if (!_env.IsDevelopment() && !_env.IsStaging())
            return NotFound();

        throw new InvalidOperationException("Kitchen is on fire 🔥 (test exception)");
    }

    // UseExceptionHandler("/home/error") بيعمل Re-execute للـ Action ده لما يحصل Exception
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [IgnoreAntiforgeryToken]          // ممكن يتنفّذ بعد POST فشل — منرجعش 400 فوق الـ 500
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (feature is not null)
        {
            // الـ Request Id بيظهر للمستخدم → لما يكلّم الدعم نلاقي الـ log بتاعه بالظبط
            _logger.LogError(feature.Error, "Unhandled exception on {Path} (RequestId {RequestId})", feature.Path, requestId);
        }

        return View(new ErrorViewModel { RequestId = requestId });
    }

    // UseStatusCodePagesWithReExecute("/home/status/{0}") → 404, 400 ...
    // [Route] مش [HttpGet]: الـ Re-execute بيحافظ على الـ Method الأصلي (ممكن يكون POST)
    [Route("/home/status/{code:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int code)
    {
        ViewData["Code"] = code;
        return View(code == 404 ? "NotFound" : "Status");
    }
}
