using SmartBudget.Api.Models;

namespace SmartBudget.Api.DTOs;

// Snapshot of currency exchange rates from USD at a given date
public class CurrencyRatesSnapshot
{
    public Dictionary<Currency, decimal> RatesFromUSD {get; set;} = new();
    public DateTime RateDate {get; set;} = DateTime.UtcNow;
    public string Source {get; set;} = string.Empty; 
}
