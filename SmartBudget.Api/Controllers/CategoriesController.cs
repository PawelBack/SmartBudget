using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Data;
using SmartBudget.Api.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using SmartBudget.Api.DTOs;
using SmartBudget.Api.Constants;

namespace SmartBudget.Api.Controllers;


[ApiController]
[Route("api/[controller]")] 
[Authorize]
 public class CategoriesController : ControllerBase
{
    // Get ID of currently authenticated user from JWT claims
    private int GetCurrentUserId()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return userId;
    }

    private readonly AppDbContext _context;
    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // Get all categories for current user, optionally include archived
    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetCategory([FromQuery] bool includeArchived = false)
    {
        var userId = GetCurrentUserId();

        var query = _context.Categories.Where(c => c.UserId == userId);
        if (!includeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }

        var categories = await query.ToListAsync();
        return Ok(categories);
    }

    // Create a new category for current user
    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.CategotyNameRequired, Message = "Category name can't be empty"});
        }

        if (string.IsNullOrWhiteSpace(category.Color) || !category.Color.StartsWith("#") || category.Color.Length != 7)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.CategoryInvalidColor, Message = "Invalid color format"});
        }
        
        category.UserId = GetCurrentUserId();
        category.IsArchived = false;
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return Ok(category);
    }

    // Soft-delete: block if category has transactions, otherwise remove
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        var userId = GetCurrentUserId();

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null)
        {
            return NotFound(new ApiErrorResponce{Code = ErrorCodes.CategoryNotFound, Message = "Category not found"});
        } else if (await _context.Transactions.AnyAsync(t => t.CategoryId == id))
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.CategoryInUse, Message = "Can't delete category with existing transactions"});
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return Ok();
    }

    // Update category fields; block type change if transactions exist
    [HttpPut("{id}")]
    public async Task<ActionResult<Category>> UpdateCategory(int id, Category updatedCategory)
    {
        var userId = GetCurrentUserId();

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null)
        {
            return NotFound(new ApiErrorResponce{Code = ErrorCodes.CategoryNotFound, Message = "Category not found"});
        } else if (string.IsNullOrWhiteSpace(updatedCategory.Name) || !updatedCategory.Color.StartsWith("#") || updatedCategory.Color.Length != 7)
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.CategoryInvalidColor, Message = "Category can't update"});
        } else if (updatedCategory.Type != category.Type && await _context.Transactions.AnyAsync(t => t.CategoryId == id))
        {
            return BadRequest(new ApiErrorResponce{Code = ErrorCodes.CategotyTypeLocked, Message = "Cannot change type of category with existing transactions"});
        }

        category.Name = updatedCategory.Name;
        category.Color = updatedCategory.Color;
        category.Type = updatedCategory.Type;
        await _context.SaveChangesAsync();
        return Ok(category);
    }

    // Toggle archived state of a category
    [HttpPatch("{id}/archive")]
    public async Task<ActionResult<Category>> ToggleArchive(int id)
    {
        var userId = GetCurrentUserId();
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        if (category == null)
        {
            return NotFound(new ApiErrorResponce{Code = ErrorCodes.CategoryNotFound, Message = "Category not found"});
        }
        category.IsArchived = !category.IsArchived;
        await _context.SaveChangesAsync();
        return Ok(category);
    }
 }