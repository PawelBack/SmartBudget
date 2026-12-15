using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Data;
using SmartBudget.Api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Constants;

namespace SmartBudget.Api.Transactions;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TransactionsController : ControllerBase
{
    // Get ID of currently authenticated user from JWT claims
    private int GetCurrentUserId()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return userId;
    }

    private readonly AppDbContext _context;
    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    // Get all transactions for current user with category included
    [HttpGet]
    public async Task<ActionResult<List<Transaction>>> GetTransaction()
    {
        var userId = GetCurrentUserId();
        
        var transactions = await _context.Transactions.Where(t => t.UserId == userId).Include(t => t.Category).ToListAsync();
        return Ok(transactions);
    }

    // Create a new transaction for current user
    [HttpPost]
    public async Task<ActionResult<Transaction>> CreateTransaction(Transaction transaction)
    {
        int userId = GetCurrentUserId();

        if(transaction.Amount <= 0)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.TransactionInvalidAmount, Message = "Amount must be greater than 0"});
        }
        
        if (!await _context.Categories.AnyAsync(c => c.Id == transaction.CategoryId && c.UserId == userId && !c.IsArchived))
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.TransactionNotFound, Message = "Category not found or archived"});
        }

        transaction.UserId = userId;
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return Ok(transaction);
    }

    // Delete a transaction owned by current user
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteTransaction(int id)
    {
                var userId = GetCurrentUserId();
        
        var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        
        if (transaction == null)
        {
            return NotFound(new ApiErrorResponce{Code = ErrorCodes.TransactionNotFound, Message = "Transaction not found"});
        } 

        _context.Transactions.Remove(transaction);
        await _context.SaveChangesAsync();
        return Ok();

    }

    // Update transaction fields owned by current user
    [HttpPut("{id}")]
    public async Task<ActionResult<Transaction>> UpdateTransaction(int id, Transaction updatedTransaction)
    {
        var userId = GetCurrentUserId();

        var transaction = await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        if (transaction == null)
        {
            return NotFound(new ApiErrorResponce{Code = ErrorCodes.TransactionNotFound, Message = "Transaction not found"});
        } else 
        if (updatedTransaction.Amount <= 0)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.TransactionInvalidAmount, Message ="Amount can't be less than 0"});
        }

        if (!await _context.Categories.AnyAsync(c => c.Id == updatedTransaction.CategoryId && c.UserId == userId && !c.IsArchived))
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.TransactionNotFound, Message = "Category not found or archived"});
        } 
        
        transaction.Amount = updatedTransaction.Amount;
        transaction.CategoryId = updatedTransaction.CategoryId;
        transaction.Currency = updatedTransaction.Currency;
        transaction.Date = updatedTransaction.Date;
        transaction.Note = updatedTransaction.Note;

        await _context.SaveChangesAsync();
        return Ok(transaction);
    }
}