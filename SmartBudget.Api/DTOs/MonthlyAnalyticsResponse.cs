using System.Runtime.InteropServices;
using Microsoft.AspNetCore.SignalR;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.DTOs;

// Monthly income/expense analytics report with currency conversion
public class MonthlyAnalyticsResponse
{
    public int Year {get; set;} = DateTime.UtcNow.Year;
    public int Month {get; set;} = DateTime.UtcNow.Month;
    public Currency Currency {get; set;}
    public decimal TotalIncome {get; set;}
    public decimal TotalExpanse {get; set;}
    public decimal NetBalance {get; set;}
    public DateTime RateDate {get; set;}
    public string RateSource {get; set;} = string.Empty;
    public List<CategorySummaryDTO> Expense {get; set;} = new();
    public List<CategorySummaryDTO> Income {get; set;} = new();
}

// Summary of one category within the analytics report
public class CategorySummaryDTO
{   
    public int CategoryID {get; set;}
    public string Name {get; set;} = string.Empty;
    public string Color {get; set;} = string.Empty;
    public decimal Amount {get; set;}
    public decimal Percentage {get; set;}
}