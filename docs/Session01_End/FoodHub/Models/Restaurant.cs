namespace FoodHub.Models;

// Session 1: موديل مبدئي بسيط — في Session 2 هيتحوّل لـ Entity حقيقي في الداتابيز
public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public double Rating { get; set; }
    public decimal DeliveryFee { get; set; }
    public int DeliveryMinutes { get; set; }
    public bool IsOpen { get; set; }
}
