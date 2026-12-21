using Xunit;
using System.ComponentModel.DataAnnotations;
using MiniFinTrack.Api.Dtos;

public class TransactionValidationTests
{
    [Fact]
    public void CreateTransaction_WithNegativeAmount_ShouldBeInvalid()
    {
        // Arrange
        var transaction = new CreateTransactionDto
        {
            Description = "Coffee",
            Amount = -5.50m,
            Type = "Expense",
            Category = "Food",
            Date = new DateOnly(2026, 12, 21)
        };

        var context = new ValidationContext(transaction);
        var results = new List<ValidationResult>();

        // Act
        bool isValid = Validator.TryValidateObject(
            transaction,
            context,
            results,
            validateAllProperties: true
        );

        // Assert
        Assert.False(isValid);
        Assert.Contains(results, result => result.MemberNames.Contains("Amount"));
    }
    [Fact]
    public void CreateTransaction_WithValidData_ShouldBeValid()
    {
        var transaction = new CreateTransactionDto
        {
            Description = "Salary",
            Amount = 2500m,
            Type = "Income",
            Category = "Salary",
            Date = new DateOnly(2026, 12, 21)
        };
         var context = new ValidationContext(transaction);
        var results = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(
            transaction,
            context,
            results,
            validateAllProperties: true
        );
        Assert.True(isValid);
    }
    [Fact]
    public void CreateTransaction_WithInvalidType_ShouldBeInvalid()
    {
        var transaction = new CreateTransactionDto
        {
            Description = "Coffee",
            Amount = 5.50m,
            Type = "Food",
            Category = "Food",
            Date = new DateOnly(2026, 12, 21)
        };
        var context = new ValidationContext(transaction);
        var results = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(
            transaction,
            context,
            results,
            validateAllProperties: true
        );
        Assert.False(isValid);
        Assert.Contains(results,result => result.MemberNames.Contains("Type"));
    }
    [Fact]
    public void CreateTransaction_WithInvalidCategory_ShouldBeInvalid()
    {
        var transaction = new CreateTransactionDto
        {
            Description = "Coffee",
            Amount = 5.50m,
            Type = "Food",
            Category = "Food2",
            Date = new DateOnly(2026, 12, 21)
        };
        var context = new ValidationContext(transaction);
        var results = new List<ValidationResult>();
        bool isValid = Validator.TryValidateObject(
            transaction,
            context,
            results,
            validateAllProperties: true
        );
        Assert.False(isValid);
        Assert.Contains(results,result => result.MemberNames.Contains("Category"));
    }
}