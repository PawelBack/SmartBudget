namespace SmartBudget.Api.Models;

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