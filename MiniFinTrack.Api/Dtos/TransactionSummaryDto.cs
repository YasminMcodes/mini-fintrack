namespace MiniFinTrack.Api.Dtos;

public class TransactionSummaryDto
{
    public decimal TotalIncome {get;set;}
    public decimal TotalExpenses {get; set;}
    public decimal Balance => TotalIncome - TotalExpenses;
}