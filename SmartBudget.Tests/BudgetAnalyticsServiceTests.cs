using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Data;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;
using SmartBudget.Api.Services;

namespace SmartBudget.Tests;

// Unit tests for BudgetAnalyticsService using in-memory database
public class BudgetAnalyticsServiceTests
{
    private AppDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            return new AppDbContext(options);
    }

    // Fake currency provider that returns fixed test rates
    private class FakeCurrency : ICurrencyRateProvider
    {
        public Task<CurrencyRatesSnapshot> GetRatesAsync()
        {
            return Task.FromResult(new CurrencyRatesSnapshot
            {
               Source = "TEST",
               RateDate = DateTime.UtcNow,
               RatesFromUSD = new Dictionary<Currency, decimal>
               {
                   {Currency.USD, 1m},
                   {Currency.EUR, 0.93m},
                   {Currency.PLN, 4.14m},
                   {Currency.BYN, 3.03m}
               } 
            });
        }
    }

    [Fact]
    public async Task GetMonthlyAnalytics_EmptyTransactions_ReturnsZeros()
    {
        using var context = CreateInMemoryContext();

        var service = new BudgetAnalyticsService(context, new FakeCurrency());

        var result = await service.GetMonthlyAnalyticsResponseAsync(1, 2026, 12, Currency.PLN);

        Assert.Equal(0m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpanse);
        Assert.Empty(result.Expense);
    }

    [Fact]
    public async Task GetMonthlyAnalytics_ConvertsCurrenciesAndIsolatesUsers()
    {
        using var context = CreateInMemoryContext();
        context.Categories.AddRange(
            new Category {Id = 1, UserId = 1, Name = "Food", Type = TransactionType.Expence, Color = "#893423"},
            new Category {Id = 2, UserId = 2, Name = "Transport", Type = TransactionType.Expence, Color = "#874394"}
        );
        context.Transactions.AddRange(
            new Transaction {UserId = 1, CategoryId = 1, Amount = 100m, Currency = Currency.USD, Date = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc)},
            new Transaction {UserId = 2, CategoryId = 2, Amount = 500m, Currency = Currency.PLN, Date = new DateTime(2026, 12, 13, 0, 0, 0, DateTimeKind.Utc)}
        );

        await context.SaveChangesAsync();

        var service = new BudgetAnalyticsService(context, new FakeCurrency());
        var result = await service.GetMonthlyAnalyticsResponseAsync(1, 2026, 12, Currency.BYN);

        Assert.Equal(303m, result.TotalExpanse);
    }

    [Fact]
    public async Task GetMonthlyAnalytics_GroupsSmallCategoriesIntoOther()
    {
        using var context = CreateInMemoryContext();
        for (int i = 1; i <= 6; i++)
        {
            context.Categories.Add(new Category {Id = i, UserId = 1, Name = $"Cat{i}", Type = TransactionType.Expence});
            decimal amount = i <= 5 ? 100m : 5m;
            context.Transactions.Add(new Transaction {UserId = 1, CategoryId = i, Amount = amount, Currency = Currency.USD, Date = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc)});
        }
        await context.SaveChangesAsync();

        var service = new BudgetAnalyticsService(context, new FakeCurrency());
        var result = await service.GetMonthlyAnalyticsResponseAsync(1, 2026, 12, Currency.EUR);

        Assert.Equal(6, result.Expense.Count);
        Assert.Equal("OTHER_CATEGORIES", result.Expense.Last().Name);
        Assert.Equal("#9E9E9E", result.Expense.Last().Color);
    }
}