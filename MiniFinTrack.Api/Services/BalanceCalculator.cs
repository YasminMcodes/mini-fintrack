namespace MiniFinTrack.Api.Services;

public class BalanceCalculator
{
    public static decimal Calculate(
    decimal income,
    decimal expenses)
    {
        return income - expenses;
    }
}