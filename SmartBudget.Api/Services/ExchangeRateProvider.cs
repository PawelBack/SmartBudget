using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using Microsoft.Extensions.Caching.Memory;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Services;

// Fetches currency rates from external API with in-memory caching and fallback rates
public class ExchangeRateProvider : ICurrencyRateProvider
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IMemoryCache _cache;
    private readonly ILogger<ExchangeRateProvider> _logger;
    private const string CacheKey = "currency_rates_usd";

    public ExchangeRateProvider(IHttpClientFactory httpClientFactory, IMemoryCache cache, ILogger<ExchangeRateProvider> logger)
    {
        _httpClientFactory = httpClientFactory;
        _cache = cache;
        _logger = logger;
    }

    public async Task<CurrencyRatesSnapshot> GetRatesAsync()
    {
        // Return cached rates if available
        if (_cache.TryGetValue(CacheKey, out CurrencyRatesSnapshot? cachedSnapshot) && cachedSnapshot != null)
        {
            return cachedSnapshot;
        }

        try
        {
            var client = _httpClientFactory.CreateClient();
            var responce = await client.GetFromJsonAsync<ExchangeRateApiResponce>("https://open.er-api.com/v6/latest/USD");
            if (responce != null)
            {
                var snapshot = new CurrencyRatesSnapshot
                {
                    Source = "OPEN_ER_API",
                    RatesFromUSD = new Dictionary<Currency, decimal>
                    {
                        {Currency.USD, 1m},
                        {Currency.EUR, responce.Rates["EUR"]},
                        {Currency.PLN, responce.Rates["PLN"]},
                        {Currency.BYN, responce.Rates["BYN"]}
                    }
                };
                _cache.Set(CacheKey, snapshot, TimeSpan.FromHours(6));
                return snapshot;
            } throw new InvalidOperationException("Empty response from currency API");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Usiing fallback currency rates");
            var snapshot = new CurrencyRatesSnapshot
            {
                Source = "FALLBACK",
                RatesFromUSD = new Dictionary<Currency, decimal>
                {
                    {Currency.USD, 1m},
                    {Currency.EUR, 0.93m},
                    {Currency.PLN, 4.16m},
                    {Currency.BYN, 3.03m}
                }
            };
            return snapshot;
        }
    }
   public class ExchangeRateApiResponce {public Dictionary<string, decimal> Rates {get; set;} = new();} 
}