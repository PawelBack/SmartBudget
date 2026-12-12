using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Data;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Transactions;

[ApiController]
[Route("api/[controller]")]
public class TransactionsController : ControllerBase
{
    private readonly AppDbContext _context;
    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Transaction>>> GetTransaction()
    {
        var transactions = await _context.Transactions.Include(t => t.Category).ToListAsync();
        return Ok(transactions);
    }

    [HttpPost]
    public async Task<ActionResult<Transaction>> CreateTransaction(Transaction transaction)
    {
        if(transaction.Amount <= 0)
        {
            return BadRequest("Amount must be greater than 0");
        } else if (await _context.Categories.AnyAsync(c => c.Id == transaction.CategoryId))
        {
            return BadRequest("Category not found");
        }

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
        return Ok(transaction);
    }
}