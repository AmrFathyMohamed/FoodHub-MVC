using System.ComponentModel.DataAnnotations;
using FoodHub.Validation;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FoodHub.ViewModels;

// ViewModel = شكل الفورم بالظبط (زي الـ DTO في FinShark بالظبط بس للـ View)
// الـ Entity مش بيتربط بالفورم مباشرة → مفيش Over-Posting (هنشرحه في Session 6)
public class RestaurantFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    [Display(Name = "Restaurant name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(120)]
    [RegularExpression("^[a-z0-9]+(-[a-z0-9]+)*$", ErrorMessage = "Slug: lowercase letters, numbers and dashes only")]
    [Display(Name = "URL slug", Prompt = "pizza-corner")]
    public string Slug { get; set; } = string.Empty;

    [StringLength(500)]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, EgyptianPhone]
    [Display(Name = "Phone number", Prompt = "01012345678")]
    public string Phone { get; set; } = string.Empty;

    [Range(0, 200)]
    [Display(Name = "Delivery fee (EGP)")]
    public decimal DeliveryFee { get; set; }

    [Range(0, 1000)]
    [Display(Name = "Minimum order (EGP)")]
    public decimal MinOrder { get; set; }

    [Range(10, 120)]
    [Display(Name = "Delivery time (min)")]
    public int DeliveryMinutes { get; set; } = 30;

    [Display(Name = "Open now")]
    public bool IsOpen { get; set; } = true;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a cuisine")]
    [Display(Name = "Cuisine")]
    public int CategoryId { get; set; }

    // للـ dropdown بس — مش جاية من الفورم، فبنقول للـ Validation يتجاهلها
    [ValidateNever]
    public IEnumerable<SelectListItem> Categories { get; set; } = [];
}
