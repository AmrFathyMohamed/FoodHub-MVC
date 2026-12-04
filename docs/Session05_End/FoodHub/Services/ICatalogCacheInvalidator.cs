namespace FoodHub.Services;

// أي تعديل في المطاعم/المنيو/التقييمات → لازم نمسح الكاش القديم
public interface ICatalogCacheInvalidator
{
    Task InvalidateAsync(CancellationToken ct = default);
}
