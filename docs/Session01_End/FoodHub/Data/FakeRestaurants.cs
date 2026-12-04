using FoodHub.Models;

namespace FoodHub.Data;

// Session 1 فقط: داتا في الميموري لحد ما نوصّل EF Core في Session 2
public static class FakeRestaurants
{
    public static readonly List<Restaurant> All =
    [
        new() { Id = 1, Name = "Koshary El Tahrir", Cuisine = "Egyptian", Rating = 4.7, DeliveryFee = 15, DeliveryMinutes = 25, IsOpen = true },
        new() { Id = 2, Name = "Pizza Corner",      Cuisine = "Pizza",    Rating = 4.3, DeliveryFee = 20, DeliveryMinutes = 35, IsOpen = true },
        new() { Id = 3, Name = "Grill House",       Cuisine = "Grill",    Rating = 4.5, DeliveryFee = 25, DeliveryMinutes = 40, IsOpen = false },
        new() { Id = 4, Name = "Sweet Tooth",       Cuisine = "Desserts", Rating = 4.8, DeliveryFee = 10, DeliveryMinutes = 20, IsOpen = true }
    ];
}
