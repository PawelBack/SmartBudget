using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartBudget.Api.Constants;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Models;
using SmartBudget.Api.Services;

namespace SmartBudget.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IBudgetAnalyticsService _analyticsService;
    public AnalyticsController(IBudgetAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    // Get ID of currently authenticated user from JWT claims
    private int GetCurrentUserId()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return userId;
    }

    // Get monthly income/expense analytics for current user
    [HttpGet("monthly")]
    public async Task<ActionResult<MonthlyAnalyticsResponse>> GetMonthly([FromQuery] int year, [FromQuery] int month, 
    [FromQuery] Currency currency = Currency.USD)
    {
        if (month < 1 || month > 12 || year < 2000 || year > 2100)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.InvalidDateRange, Message = "Invalid year or month"});
        }

        var userId = GetCurrentUserId();
        var report = await _analyticsService.GetMonthlyAnalyticsResponseAsync(userId, year, month, currency);
        return Ok(report);
    }
}