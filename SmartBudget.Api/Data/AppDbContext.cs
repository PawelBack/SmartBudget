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
    public DbSet<User> Users {get; set;}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique(); //Enforce unique Email in DB
    }
}