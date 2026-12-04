using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodHub.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }
    public Order? Order { get; set; }

    // nullable: لو الصنف اتمسح من المنيو، الأوردر القديم يفضل موجود (SetNull)
    public int? MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }

    [StringLength(100)]
    public string Name { get; set; } = string.Empty;     // Snapshot للاسم
    public decimal UnitPrice { get; set; }                // Snapshot للسعر

    public int Quantity { get; set; }

    [NotMapped]
    public decimal LineTotal => UnitPrice * Quantity;
}
