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
            Category = "Expense"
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
            Category = "Income"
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
    public void CreateTransaction_WithInvalidCategory_ShouldBeInvalid()
    {
        var transaction = new CreateTransactionDto
        {
            Description = "Coffee",
            Amount = 5.50m,
            Category = "Shopping"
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