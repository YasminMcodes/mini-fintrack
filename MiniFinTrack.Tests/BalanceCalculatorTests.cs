using Xunit;
using MiniFinTrack.Api.Services;
using System.Globalization;

public class BalanceCalculatorTests
{
    [Fact]
    public void Calculate_WithIncomeAndExpenses_ReturnsCorrectBalance()
    {
        decimal income = 2500m;
        decimal expenses = 750m;
        decimal balance = BalanceCalculator.Calculate(income,expenses);
        Assert.Equal(1750m,balance);
    }
    [Theory]
    [InlineData(2500, 750, 1750)]
    [InlineData(1000, 1000, 0)]
    [InlineData(500, 800, -300)]
    public void Calculate_WithDifferentValues_ReturnsExpectedBalance(
        int income,
        int expenses,
        int expected
    )
    {
        decimal result = BalanceCalculator.Calculate(income,expenses);
        Assert.Equal((decimal)expected,result);

    }
    [Theory]
    [InlineData("100.50","25.25","75.25")]
    [InlineData("5.50","2.75","2.75")]
    [InlineData("0.00","0.00","0.00")]
    [InlineData("500.0","800.50","-300.50")]
    public void Calculate_WithDecimalAmounts_ReturnsExpectedBalance(
        string income,
        string expenses,
        string expected
    )
    {
        decimal incomeValue = decimal.Parse(income, CultureInfo.InvariantCulture);
        decimal expensesValue = decimal.Parse(expenses, CultureInfo.InvariantCulture);
        decimal expectedValue = decimal.Parse(expected, CultureInfo.InvariantCulture);

        decimal result = BalanceCalculator.Calculate(incomeValue, expensesValue);
        Assert.Equal(expectedValue, result);
    }
}
