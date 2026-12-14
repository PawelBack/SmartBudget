namespace SmartBudget.Api.Models;

// Financial transaction record
public class Transaction
{
    public int UserId {get; set;}
    public User? User {get; set;}
    public int Id {get; set;}
    public decimal Amount {get; set;}
    public Currency Currency {get; set;} = Currency.USD;
    public DateTime Date {get; set;} = DateTime.UtcNow;
    public string? Note {get; set;}
    
  
    public int CategoryId {get; set;}
    public Category? Category {get; set;} // EF navigation property
}