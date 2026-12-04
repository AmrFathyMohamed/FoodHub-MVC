using FoodHub.Helpers;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Memory;

namespace FoodHub.Services;

public class CatalogCacheInvalidator : ICatalogCacheInvalidator
{
    private readonly IOutputCacheStore _outputCache;
    private readonly IMemoryCache _memoryCache;

    public CatalogCacheInvalidator(IOutputCacheStore outputCache, IMemoryCache memoryCache)
    {
        _outputCache = outputCache;
        _memoryCache = memoryCache;
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        await _outputCache.EvictByTagAsync(CacheKeys.RestaurantsTag, ct);   // كل صفحات HTML اللي عليها التاج
        _memoryCache.Remove(CacheKeys.CategoryMenu);                        // داتا الـ menu
    }
}
