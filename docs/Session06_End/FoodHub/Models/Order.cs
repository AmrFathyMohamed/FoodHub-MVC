using System.ComponentModel.DataAnnotations;

namespace FoodHub.Models;

public enum OrderStatus
{
    Pending,
    Accepted,
    Preparing,
    OnTheWay,
    Delivered,
    Cancelled
}

public class Order
{
    public int Id { get; set; }

    [StringLength(20)]
    public string OrderNumber { get; set; } = string.Empty;     // FH-261117-8F3A2C

    public string UserId { get; set; } = string.Empty;
    public AppUser? User { get; set; }

    public int RestaurantId { get; set; }
    public Restaurant? Restaurant { get; set; }

    // Snapshot وقت الطلب — لو العميل غيّر عنوانه بعدين، الأوردر القديم ميتغيرش
    [StringLength(80)]  public string CustomerName { get; set; } = string.Empty;
    [StringLength(20)]  public string Phone { get; set; } = string.Empty;
    [StringLength(200)] public string DeliveryAddress { get; set; } = string.Empty;
    [StringLength(300)] public string? Notes { get; set; }

    public decimal Subtotal { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<OrderItem> Items { get; set; } = [];
}
