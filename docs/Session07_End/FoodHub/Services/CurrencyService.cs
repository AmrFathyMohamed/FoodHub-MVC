using FoodHub.Helpers;
using Microsoft.Extensions.Caching.Memory;

namespace FoodHub.Services;

// Typed HttpClient: السيرفر بتاعنا هو اللي بيكلّم API خارجي (Server-Side call)
// زي ما الـ JavaScript كان بيعمل fetch — بس هنا من C#
public class CurrencyService : ICurrencyService
{
    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CurrencyService> _logger;

    public CurrencyService(HttpClient http, IMemoryCache cache, ILogger<CurrencyService> logger)
    {
        _http = http;
        _cache = cache;
        _logger = logger;
    }

    public async Task<decimal?> GetEgpToUsdRateAsync(CancellationToken ct = default)
    {
        // Data Cache: السعر بيتغير مرة في اليوم — مش محتاجين نسأل الـ API مع كل زيارة
        if (_cache.TryGetValue(CacheKeys.UsdRate, out decimal cached))
            return cached;

        try
        {
            var response = await _http.GetFromJsonAsync<ExchangeRateResponse>("v6/latest/EGP", ct);
            if (response?.Rates is null || !response.Rates.TryGetValue("USD", out var rate))
                return null;

            _cache.Set(CacheKeys.UsdRate, rate, TimeSpan.FromHours(6));
            return rate;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException or NotSupportedException)
        {
            // الـ API الخارجي وقع؟ الموقع بتاعنا لازم يكمّل عادي
            _logger.LogWarning(ex, "Exchange-rate API is unavailable");
            return null;
        }
    }

    public sealed record ExchangeRateResponse(string? Result, Dictionary<string, decimal>? Rates);
}
