using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Services;

// Provides currency exchange rate snapshots
public interface ICurrencyRateProvider
{
    Task<CurrencyRatesSnapshot> GetRatesAsync();
}