using System.Runtime.InteropServices;

namespace SmartBudget.Api.DTOs;

public class AuthResponse
{
    public int UserId {get; set;}
    public string Token {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
}