using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Data;
public class AppDbContext : DbContext //Connection between code and database
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) //Connection settings for Program.cs
    {
        
    }
    public DbSet<Category> Categories {get; set;} //New table
    public DbSet<Transaction> Transactions {get; set;}
}