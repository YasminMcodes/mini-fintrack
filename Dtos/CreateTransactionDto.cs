using System.ComponentModel.DataAnnotations;

namespace MiniFinTrack.Api.Dtos;

public class CreateTransactionDto
{
[Required]
public string Description { get; set; } = "";
[Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true)]
public decimal Amount { get; set; }
[Required]
[RegularExpression("^(Income|Expense)$")]
public string Category { get; set; } = "";

}