namespace SmartBudget.Api.Models;

// App user account
public class User
{
    public int Id {get; set;}
    public string Email {get; set;} = string.Empty;
    public string PasswordHash {get; set;} = string.Empty;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public bool IsEmailConfirmed {get; set;}
    public string? VerificationCode {get; set;}
    public DateTime? VerificationCodeExpiresAt {get; set;}
}