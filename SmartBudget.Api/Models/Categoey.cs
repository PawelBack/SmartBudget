namespace SmartBudget.Api.Models;

// Budget category (income or expense)
public class Category
{
    public int UserId {get; set;}
    public User? User {get; set;}
    public int Id {get; set;}
    public string Name {get; set;} = string.Empty;
    public TransactionType Type {get; set;}
    public string Color {get; set;} = "#808080";
    public bool IsArchived {get; set;} = false;
    
}