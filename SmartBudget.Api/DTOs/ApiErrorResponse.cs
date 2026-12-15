using System.Runtime.InteropServices;

namespace SmartBudget.Api.DTOs;

// Standard API error response body
public class ApiErrorResponce
{
    public string Code {get; set;} = string.Empty;
    public string Message {get; set;} = string.Empty;
}