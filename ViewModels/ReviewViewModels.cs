using System.ComponentModel.DataAnnotations;
using FoodHub.Models;

namespace FoodHub.ViewModels;

// S6: CustomerName اتشال من الفورم — بيتاخد من الـ Claim
public class ReviewFormViewModel
{
    public int RestaurantId { get; set; }

    [Range(1, 5, ErrorMessage = "Choose 1 to 5 stars")]
    public int Rating { get; set; } = 5;

    [StringLength(500)]
    public string? Comment { get; set; }
}

public record ReviewPageViewModel(int RestaurantId, IReadOnlyList<Review> Reviews, int? NextPage);
