namespace MiniFinTrack.Api.Dtos;

public class TransactionQueryParameters
{
    public string? Type { get; set; }
    public string? Category { get; set; }
    public string? Search { get; set; }
    public string? SortBy { get; set; }
    public string? SortDir { get; set; }
}