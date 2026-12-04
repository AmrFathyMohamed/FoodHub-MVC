namespace FoodHub.Services;

public interface ICurrencyService
{
    /// <summary>كام دولار في الجنيه الواحد — null لو الـ API الخارجي مش متاح</summary>
    Task<decimal?> GetEgpToUsdRateAsync(CancellationToken ct = default);
}
