using FoodHub.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace FoodHub.Hubs;

// SignalR Hub: اتصال مفتوح بين السيرفر والمتصفح → السيرفر يقدر يبعت للعميل من غير ما يسأل
[Authorize]
public class OrderHub : Hub
{
    public const string AllKitchens = "kitchen-all";
    public static string OrderGroup(int orderId) => $"order-{orderId}";
    public static string KitchenGroup(int restaurantId) => $"kitchen-{restaurantId}";

    private readonly AppDbContext _db;

    public OrderHub(AppDbContext db)
    {
        _db = db;
    }

    // العميل بيتابع أوردر واحد — بتاعه هو بس
    public async Task JoinOrder(int orderId)
    {
        var userId = Context.UserIdentifier;                           // = ClaimTypes.NameIdentifier من الـ Cookie
        var isAdmin = Context.User?.IsInRole(AppRoles.Admin) == true;

        var allowed = await _db.Orders.AnyAsync(o => o.Id == orderId && (isAdmin || o.UserId == userId));
        if (!allowed)
            throw new HubException("You can't follow this order.");

        await Groups.AddToGroupAsync(Context.ConnectionId, OrderGroup(orderId));
    }

    // المطبخ: الـ Admin يسمع كل المطاعم، والـ Owner يسمع مطاعمه بس
    // ⚠️ السيرفر هو اللي بيقرر الـ groups — مش بياخد restaurantId من المتصفح أصلاً
    [Authorize(Policy = "CanManageOrders")]
    public async Task JoinKitchen()
    {
        if (Context.User!.IsInRole(AppRoles.Admin))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, AllKitchens);
            return;
        }

        var restaurantIds = await _db.Restaurants
            .Where(r => r.OwnerId == Context.UserIdentifier)
            .Select(r => r.Id)
            .ToListAsync();

        foreach (var id in restaurantIds)
            await Groups.AddToGroupAsync(Context.ConnectionId, KitchenGroup(id));
    }
}
