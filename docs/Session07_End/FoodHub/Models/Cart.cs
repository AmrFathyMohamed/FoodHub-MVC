namespace FoodHub.Models;

public class CartItem
{
    public int MenuItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public enum AddToCartResult { Added, Increased, DifferentRestaurant }

// Session 6: الكارت بيتخزن في الـ Session (JSON)
// المنطق كله هنا — C# عادي من غير HttpContext → سهل نعمله Unit Test في Session 7
public class Cart
{
    public const int MaxQuantity = 20;

    public int? RestaurantId { get; set; }
    public string? RestaurantName { get; set; }
    public string? RestaurantSlug { get; set; }
    public List<CartItem> Items { get; set; } = [];

    public int Count => Items.Sum(i => i.Quantity);
    public decimal Subtotal => Items.Sum(i => i.LineTotal);
    public bool IsEmpty => Items.Count == 0;

    // قاعدة البيزنس: الكارت من مطعم واحد بس (زي أي تطبيق delivery)
    public AddToCartResult Add(int restaurantId, string restaurantName, string restaurantSlug,
                               int menuItemId, string name, decimal unitPrice, int quantity = 1)
    {
        if (quantity < 1) throw new ArgumentOutOfRangeException(nameof(quantity));

        if (RestaurantId is not null && RestaurantId != restaurantId && !IsEmpty)
            return AddToCartResult.DifferentRestaurant;

        RestaurantId = restaurantId;
        RestaurantName = restaurantName;
        RestaurantSlug = restaurantSlug;

        var existing = Items.FirstOrDefault(i => i.MenuItemId == menuItemId);
        if (existing is not null)
        {
            existing.Quantity = Math.Min(MaxQuantity, existing.Quantity + quantity);
            return AddToCartResult.Increased;
        }

        Items.Add(new CartItem { MenuItemId = menuItemId, Name = name, UnitPrice = unitPrice, Quantity = Math.Min(MaxQuantity, quantity) });
        return AddToCartResult.Added;
    }

    public void SetQuantity(int menuItemId, int quantity)
    {
        var item = Items.FirstOrDefault(i => i.MenuItemId == menuItemId);
        if (item is null) return;

        if (quantity <= 0) Remove(menuItemId);
        else item.Quantity = Math.Min(MaxQuantity, quantity);
    }

    public void Remove(int menuItemId)
    {
        Items.RemoveAll(i => i.MenuItemId == menuItemId);
        if (IsEmpty) Clear();
    }

    public void Clear()
    {
        Items.Clear();
        RestaurantId = null;
        RestaurantName = null;
        RestaurantSlug = null;
    }
}
