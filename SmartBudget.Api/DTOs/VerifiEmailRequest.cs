using System.ComponentModel.DataAnnotations;

namespace SmartBudget.Api.DTOs;

// Request to verify email with a confirmation code
public class VerifyEmailRequest
{
    [Required]
    public string Email {get; set;} = string.Empty;
    [Required]
    public string Code {get; set;} = string.Empty;
}