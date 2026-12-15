using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ValueGeneration.Internal;
using SmartBudget.Api.Data;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Services;

// Computes monthly income/expense analytics with currency conversion
public class BudgetAnalyticsService : IBudgetAnalyticsService
{
    private readonly AppDbContext _context;
    private readonly ICurrencyRateProvider _rateProvider;
    public BudgetAnalyticsService(AppDbContext context, ICurrencyRateProvider rateProvider)
    {
        _context = context;
        _rateProvider = rateProvider;
    }

    // Build monthly analytics report for a user, converting all amounts to target currency
    public async Task<MonthlyAnalyticsResponse> GetMonthlyAnalyticsResponseAsync(int userId, int year, int month, Currency targetCurrency)
    {
        var transactions = await _context.Transactions
            .Include(t => t.Category)
            .Where(t => t.UserId == userId && t.Date.Year == year && t.Date.Month == month)
            .ToListAsync();

        var rates = await _rateProvider.GetRatesAsync();

        var convertedTimes = transactions.Select(t => new ConvertedTransaction
        {
            CategoryId = t.CategoryId,
            CategoryName = t.Category!.Name,
            CategoryColor = t.Category.Color,
            Type = t.Category.Type,
            Amount = t.Amount / rates.RatesFromUSD[t.Currency] * rates.RatesFromUSD[targetCurrency]
        }).ToList();

        var totalIncome = Math.Round(convertedTimes.Where(x => x.Type == TransactionType.Income).Sum(x => x.Amount), 2);
        var totalExpanse = Math.Round(convertedTimes.Where(x => x.Type == TransactionType.Expence).Sum(x => x.Amount), 2);

        return new MonthlyAnalyticsResponse
        {
            Year = year,
            Month = month,
            Currency = targetCurrency,
            TotalIncome = totalIncome,
            TotalExpanse = totalExpanse,
            NetBalance = totalIncome - totalExpanse,
            RateDate = rates.RateDate,
            RateSource = rates.Source,
            Expense = BuildBreakdown(convertedTimes, TransactionType.Expence, totalExpanse),
            Income = BuildBreakdown(convertedTimes, TransactionType.Income, totalIncome)
        };
    }

    private class ConvertedTransaction
    {
        public int CategoryId {get; set;}
        public string CategoryName {get; set;} = string.Empty;
        public string CategoryColor {get; set;} = string.Empty;
        public TransactionType Type {get; set;}
        public decimal Amount {get; set;}
    }

    private List<CategorySummaryDTO> BuildBreakdown(List<ConvertedTransaction> items, TransactionType type, decimal total)
    {
        if (total == 0)
        {
            return new List<CategorySummaryDTO>();
        }

        var grouped = items
            .Where(x => x.Type == type)
            .GroupBy(x => new {x.CategoryId, x.CategoryName, x.CategoryColor})
            .Select(g =>
            {
                var sum = Math.Round(g.Sum(x => x.Amount), 2);
                return new CategorySummaryDTO
                {
                    CategoryID = g.Key.CategoryId,
                    Name = g.Key.CategoryName,
                    Color = g.Key.CategoryColor,
                    Amount = sum,
                    Percentage = Math.Round((sum / total) * 100m, 2)
                };
            })
            .OrderByDescending(c => c.Amount)
            .ToList();

        var result = new List<CategorySummaryDTO>();
        decimal otherAmount = 0;
        decimal otherPercentage = 0;

        foreach (var category in grouped)
        {
            if (result.Count < 5 && category.Percentage >= 3m)
            {
                result.Add(category);
            }
            else
            {
                otherAmount += category.Amount;
                otherPercentage += category.Percentage;
            }
        }

        if (otherAmount > 0)
        {
            result.Add(new CategorySummaryDTO
            {
                CategoryID = 0,
                Name = "OTHER_CATEGORIES",
                Color = "#9E9E9E",
                Amount = Math.Round(otherAmount, 2),
                Percentage = Math.Round(otherPercentage, 2)
            });
        }
        return result;
    }
}