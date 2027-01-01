namespace MiniFinTrack.Api.Models;
public class Transaction
{
    public int Id { get; set; }
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    public string Type { get; set; } = "";
    public string Category { get; set; } = "Other";
    public DateOnly Date {get; set;}
    public int UserId {get; set;}
}