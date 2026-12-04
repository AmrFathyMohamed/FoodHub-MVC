namespace FoodHub.Helpers;

// أسماء مفاتيح الكاش في مكان واحد → مفيش typo بين مكان التخزين ومكان المسح
public static class CacheKeys
{
    public const string CategoryMenu = "category-menu";        // IMemoryCache (Data Cache)
    public const string RestaurantsTag = "restaurants";        // Output Cache tag
    public const string UsdRate = "fx-egp-usd";                // IMemoryCache (سعر الدولار)
}
