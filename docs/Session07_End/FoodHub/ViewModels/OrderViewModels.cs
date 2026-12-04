using System.ComponentModel.DataAnnotations;
using FoodHub.Models;
using FoodHub.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FoodHub.ViewModels;

public class CheckoutViewModel
{
    [Required, StringLength(80)]
    [Display(Name = "Full name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required, EgyptianPhone]
    [Display(Name = "Mobile number")]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 10)]
    [Display(Name = "Delivery address")]
    public string DeliveryAddress { get; set; } = string.Empty;

    [StringLength(300)]
    [DataType(DataType.MultilineText)]
    public string? Notes { get; set; }

    // للعرض بس — مش جاي من الفورم
    [ValidateNever] public Cart Cart { get; set; } = new();
    [ValidateNever] public decimal DeliveryFee { get; set; }
    [ValidateNever] public decimal MinOrder { get; set; }
}

// JSON body بتاع POST /cart/add
public record AddToCartRequest(int MenuItemId, int Quantity = 1, bool Replace = false);
