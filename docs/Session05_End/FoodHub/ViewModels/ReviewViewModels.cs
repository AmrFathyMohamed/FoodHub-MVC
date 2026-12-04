using System.ComponentModel.DataAnnotations;
using FoodHub.Models;

namespace FoodHub.ViewModels;

public class ReviewFormViewModel
{
    public int RestaurantId { get; set; }

    [Range(1, 5, ErrorMessage = "Choose 1 to 5 stars")]
    public int Rating { get; set; } = 5;

    [StringLength(500)]
    public string? Comment { get; set; }

    [Required, StringLength(60)]
    [Display(Name = "Your name")]
    public string CustomerName { get; set; } = string.Empty;
}

// صفحة واحدة من التقييمات + هل فيه صفحة بعدها؟
public record ReviewPageViewModel(int RestaurantId, IReadOnlyList<Review> Reviews, int? NextPage);
