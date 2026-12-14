using System.ComponentModel.DataAnnotations;

namespace SmartBudget.Api.DTOs;


public class RegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email {get; set;} = string.Empty;

    [Required]
    [MinLength(6)]
    [MaxLength(32)]
    public string Password {get; set;} = string.Empty;

}