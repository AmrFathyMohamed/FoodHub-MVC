using FoodHub.Data;
using FoodHub.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Controllers.Api;

// S5: Web API جوه نفس مشروع الـ MVC — بالظبط زي FinShark
// [ApiController] + ControllerBase + Attribute Routing → JSON مش View
[ApiController]
[Route("api/restaurants")]
public class RestaurantsApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public RestaurantsApiController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/restaurants
    [HttpGet]
    public async Task<ActionResult<List<RestaurantSummaryDto>>> GetAll()
    {
        var list = await _db.Restaurants
            .AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RestaurantSummaryDto(r.Id, r.Name, r.Slug, r.Category!.Name, r.IsOpen, r.DeliveryFee))
            .ToListAsync();

        return Ok(list);
    }

    // GET /api/restaurants/2/menu
    // HTTP Cache: المتصفح يحتفظ بالرد 60 ثانية (Cache-Control: public,max-age=60)
    [HttpGet("{id:int}/menu")]
    [ResponseCache(Duration = 60, Location = ResponseCacheLocation.Any)]
    public async Task<ActionResult<List<MenuItemDto>>> GetMenu(int id)
    {
        if (!await _db.Restaurants.AnyAsync(r => r.Id == id))
            return NotFound();

        var menu = await _db.MenuItems
            .AsNoTracking()
            .Where(m => m.RestaurantId == id && m.IsAvailable)
            .OrderByDescending(m => m.IsPopular).ThenBy(m => m.Name)
            .Select(m => new MenuItemDto(m.Id, m.Name, m.Description, m.Price, m.IsPopular))
            .ToListAsync();

        return Ok(menu);
    }
}
