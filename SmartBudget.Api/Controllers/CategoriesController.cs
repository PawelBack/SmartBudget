using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Data;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Controllers;

[ApiController]
[Route("api/[controller]")] 
 public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;
    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetCategory()
    {
        var categories = await _context.Categories.ToListAsync();
        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return BadRequest("Category name can't be empty");
        }

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Ok(category);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        } else if (await _context.Transactions.AnyAsync(t => t.CategoryId == id))
        {
            return BadRequest("Can't delete category with existing transactions");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Category>> UpdateCategory(int id, Category updatedCategory)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        } else if (string.IsNullOrWhiteSpace(updatedCategory.Name))
        {
            return BadRequest("Category need name");
        }  

        category.Name = updatedCategory.Name;
        category.Type = updatedCategory.Type;
        await _context.SaveChangesAsync();
        return Ok(category);
    }
 }