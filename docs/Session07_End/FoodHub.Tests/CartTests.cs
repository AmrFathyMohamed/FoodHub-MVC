using FoodHub.Models;

namespace FoodHub.Tests;

// Unit Tests للـ Business Logic — C# عادي، مفيش HttpContext ولا داتابيز
public class CartTests
{
    private static Cart CartWithKoshary(int quantity = 1)
    {
        var cart = new Cart();
        cart.Add(restaurantId: 1, "Koshary El Tahrir", "koshary-el-tahrir", menuItemId: 10, "Koshary Large", 45m, quantity);
        return cart;
    }

    [Fact]
    public void Add_NewItem_AddsItWithTheRestaurant()
    {
        // Arrange
        var cart = new Cart();

        // Act
        var result = cart.Add(1, "Koshary El Tahrir", "koshary-el-tahrir", 10, "Koshary Large", 45m);

        // Assert
        Assert.Equal(AddToCartResult.Added, result);
        Assert.Equal(1, cart.RestaurantId);
        Assert.Single(cart.Items);
        Assert.Equal(1, cart.Count);
    }

    [Fact]
    public void Add_SameItemTwice_IncreasesQuantity()
    {
        var cart = CartWithKoshary();

        var result = cart.Add(1, "Koshary El Tahrir", "koshary-el-tahrir", 10, "Koshary Large", 45m, quantity: 2);

        Assert.Equal(AddToCartResult.Increased, result);
        Assert.Single(cart.Items);
        Assert.Equal(3, cart.Items[0].Quantity);
    }

    [Fact]
    public void Add_FromDifferentRestaurant_IsRejected_AndCartIsUnchanged()
    {
        var cart = CartWithKoshary();

        var result = cart.Add(2, "Pizza Corner", "pizza-corner", 20, "Margherita", 120m);

        Assert.Equal(AddToCartResult.DifferentRestaurant, result);
        Assert.Equal(1, cart.RestaurantId);
        Assert.Single(cart.Items);
    }

    [Fact]
    public void Add_NeverExceedsMaxQuantity()
    {
        var cart = CartWithKoshary(quantity: Cart.MaxQuantity);

        cart.Add(1, "Koshary El Tahrir", "koshary-el-tahrir", 10, "Koshary Large", 45m, quantity: 5);

        Assert.Equal(Cart.MaxQuantity, cart.Items[0].Quantity);
    }

    [Fact]
    public void Add_ZeroQuantity_Throws()
    {
        var cart = new Cart();
        Assert.Throws<ArgumentOutOfRangeException>(() => cart.Add(1, "R", "r", 10, "Item", 10m, quantity: 0));
    }

    [Fact]
    public void Remove_LastItem_ClearsTheRestaurant()
    {
        var cart = CartWithKoshary();

        cart.Remove(10);

        Assert.True(cart.IsEmpty);
        Assert.Null(cart.RestaurantId);
    }

    [Fact]
    public void Subtotal_IsTheSumOfAllLines()
    {
        var cart = CartWithKoshary(quantity: 2);                                       // 2 × 45 = 90
        cart.Add(1, "Koshary El Tahrir", "koshary-el-tahrir", 11, "Rice Pudding", 20m); // 1 × 20 = 20

        Assert.Equal(110m, cart.Subtotal);
        Assert.Equal(3, cart.Count);
    }
}
