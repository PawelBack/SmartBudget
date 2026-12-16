namespace SmartBudget.Api.Services;

// Service for sending verification emails
public interface IEmailSender
{
    Task SendVerificationCodeAsync(string toEmail, string code);
}