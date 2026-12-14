using Microsoft.EntityFrameworkCore;
using SmartBudget.Api.Models;

namespace SmartBudget.Api.Data;
// Database context: connects code to database
public class AppDbContext : DbContext //Connection between code and database
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) //Connection settings for Program.cs
    {
        
    }
    public DbSet<Category> Categories {get; set;} //Categories table
    public DbSet<Transaction> Transactions {get; set;} //Transactions table
    public DbSet<User> Users {get; set;} //Users table
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique(); //Enforce unique Email in DB
    }
}