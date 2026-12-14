using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.SignalR;

namespace SmartBudget.Api.DTOs;

// Request to log in an existing user
public class LoginRequest
{
    [Required]
    public string Email {get; set;} = string.Empty;

    [Required]
    public string Password {get; set;} = string.Empty;
}