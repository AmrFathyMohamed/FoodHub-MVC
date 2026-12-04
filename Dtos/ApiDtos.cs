namespace FoodHub.Dtos;

// الـ JSON اللي بيرجع من /api — نفس فكرة DTOs في FinShark (مش بنرجّع الـ Entity أبداً)
public record RestaurantSummaryDto(int Id, string Name, string Slug, string Cuisine, bool IsOpen, decimal DeliveryFee);

public record MenuItemDto(int Id, string Name, string? Description, decimal Price, bool IsPopular);
