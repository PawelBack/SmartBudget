using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Services;

// Service for building monthly budget analytics reports
public interface IBudgetAnalyticsService
{
    Task<MonthlyAnalyticsResponse> GetMonthlyAnalyticsResponseAsync(int userId, int year, int month, Currency targetCurrency);
}