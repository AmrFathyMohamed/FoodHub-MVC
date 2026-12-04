using FoodHub.Models;

namespace FoodHub.Services;

public interface IOrderNotifier
{
    Task OrderPlacedAsync(Order order, string restaurantName);
    Task StatusChangedAsync(Order order);
}
