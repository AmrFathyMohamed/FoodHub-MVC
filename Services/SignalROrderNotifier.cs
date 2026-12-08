using FoodHub.Hubs;
using FoodHub.Models;
using Microsoft.AspNetCore.SignalR;

namespace FoodHub.Services;

// IHubContext: نبعت من أي Controller/Service — مش لازم نكون جوه الـ Hub
public class SignalROrderNotifier : IOrderNotifier
{
    private readonly IHubContext<OrderHub> _hub;

    public SignalROrderNotifier(IHubContext<OrderHub> hub)
    {
        _hub = hub;
    }

    public Task OrderPlacedAsync(Order order, string restaurantName) =>
        _hub.Clients
            .Groups([OrderHub.AllKitchens, OrderHub.KitchenGroup(order.RestaurantId)])
            .SendAsync("OrderPlaced", new
            {
                order.Id,
                order.OrderNumber,
                Restaurant = restaurantName,
                order.CustomerName,
                order.Total
            });

    public Task StatusChangedAsync(Order order) =>
        _hub.Clients
            .Group(OrderHub.OrderGroup(order.Id))
            .SendAsync("StatusChanged", new { order.Id, Status = order.Status.ToString() });
}
