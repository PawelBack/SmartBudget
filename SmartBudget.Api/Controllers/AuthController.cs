using Microsoft.AspNetCore.Mvc;
using SmartBudget.Api.Data;
using SmartBudget.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.DTOs;
using System.Drawing;
using Microsoft.AspNetCore.Diagnostics;
using SmartBudget.Api.Constants;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using SmartBudget.Api.Services;
using System.Security;

namespace SmartBudget.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;
    private readonly IEmailSender _emailSender;
    public AuthController(AppDbContext context, IConfiguration configuration, ILogger<AuthController> logger, IEmailSender emailSender)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
        _emailSender = emailSender;
    }

    private string GenerateJwtToken(User user)
    {
        // Read server secret key for encryption
        var jwtKey = _configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt key is missing");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

        // Create digital signature with key and HmacSha256
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        // Add user data (ID and email) to token claims
        var claims = new[] {new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), new Claim(ClaimTypes.Email, user.Email)};
        // Build token: issuer, audience, claims, expiry (7 days), signature
        var token = new JwtSecurityToken(issuer: _configuration["Jwt:Issuer"], audience: _configuration["Jwt:Audience"], claims: claims, expires: DateTime.UtcNow.AddDays(7), signingCredentials: creds);
        // Convert token object to string and return
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        // Normalize email and check if it already exists
        var email = request.Email.Trim().ToLower();
        
        var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        var code = Random.Shared.Next(100000, 999999).ToString();

        if (existingUser != null)
            {
             if (existingUser.IsEmailConfirmed)
                {
                    return BadRequest(new ApiErrorResponce { Code = ErrorCodes.AuthEmailInUse, Message = "Email already in use" });
                }

        existingUser.PasswordHash = new PasswordHasher<User>().HashPassword(existingUser, request.Password);
        existingUser.VerificationCode = code;
        existingUser.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
        await _context.SaveChangesAsync();

        await _emailSender.SendVerificationCodeAsync(existingUser.Email, code);
        return Ok(new { requiresVerification = true, email = existingUser.Email });
        }

        // Hash password and create user
        var user = new User
        {
            Email = email,
            IsEmailConfirmed = false,
            VerificationCode = code,
            VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };
        user.PasswordHash = new PasswordHasher<User>().HashPassword(user, request.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        await _emailSender.SendVerificationCodeAsync(user.Email, code);

        _logger.LogInformation("Verification code sent to {Email}", user.Email);

        return Ok(new
            {
                requiresVerification = true,
                email = user.Email
            });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        // Find user by email
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == request.Email.Trim().ToLower());
        if (user == null)
        {
            _logger.LogWarning("Login failed for email {Email}: invalid credentials", request.Email.Trim().ToLower());
            return Unauthorized(new ApiErrorResponce{Code = ErrorCodes.AuthInvalidCredentials ,Message = "Invalid email or password"});
        }

        // Verify password hash
        var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if(result == PasswordVerificationResult.Failed)
        {
            _logger.LogWarning("Login failed for email {Email}: invalid credentials", request.Email.Trim().ToLower());
            return Unauthorized(new ApiErrorResponce{Code = ErrorCodes.AuthInvalidCredentials, Message = "Invalid email or password"});
        }

       if (!user.IsEmailConfirmed)
        {
            var newCode = Random.Shared.Next(100000, 999999).ToString();
            user.VerificationCode = newCode;
            user.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            await _context.SaveChangesAsync();

            await _emailSender.SendVerificationCodeAsync(user.Email, newCode);

            return StatusCode(403, new ApiErrorResponce
            {
                Code = ErrorCodes.EmailNotConfirmed,
                Message = "Please verify your email first"
            });
        }


        var token = GenerateJwtToken(user);

        _logger.LogInformation("User {UserId} ({Email}) logged in successfully. Token issued: ***", user.Id, user.Email);

        return Ok(new AuthResponse {UserId = user.Id, Email = user.Email, Token = token});
    }

    [HttpPost("verify-email")]
    public async Task<ActionResult<AuthResponse>> VerifyEmail(VerifyEmailRequest request)
    {
        var email = request.Email.Trim().ToLower();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null || string.IsNullOrWhiteSpace(user.VerificationCode) || user.VerificationCode != request.Code.Trim() ||
        user.VerificationCodeExpiresAt == null || user.VerificationCodeExpiresAt <= DateTime.UtcNow)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.InvalidVerificationCode, Message = "Invalid or expired verification code"});
        }
    
        user.IsEmailConfirmed = true;
        user.VerificationCode = null;
        user.VerificationCodeExpiresAt = null;

        await _context.SaveChangesAsync();

        var token = GenerateJwtToken(user);
        return Ok(new AuthResponse {UserId = user.Id, Email = user.Email, Token = token});

    }
}
