using Xunit;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniFinTrack.Api.Data;
using MiniFinTrack.Api.Models;

public class TransactionsApiTests
{
    [Fact]
    public async Task PostTransaction_WithNegativeAmount_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        var transaction = new
            {
                Description = "Coffee",
                Amount = -5.50m,
                Category = "Expense"
            };
        // Act
        var response = await client.PostAsJsonAsync(
                        "/api/transactions",
                        transaction);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
    }
    [Fact]
   public void IntegrationTests_ShouldUseTestDatabase()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        var configuration =
             factory.Services.GetRequiredService<IConfiguration>();
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        Assert.Contains("Database=fintrack_test_db", connectionString);
    }
    [Fact]
    public async Task TestDatabase_ShouldBeAccessible()
    {
        // Arrange
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var context =
            scope.ServiceProvider.GetRequiredService<FinTrackDbContext>();

        // Act
        bool canConnect = await context.Database.CanConnectAsync();
        // Assert
        Assert.True(canConnect);
    }
    [Fact]
public async Task PostTransaction_WithValidData_CanBeRetrieved()
{
    // Arrange
    using var factory = new FinTrackWebApplicationFactory();
    using var client = factory.CreateClient();
    var transaction = new
        {
           Description = "Coffee",
           Amount = 5.50m,
           Category = "Expense"
            };
    // Act
    var postResponse = await client.PostAsJsonAsync(
    "/api/transactions",
    transaction);
    // Assert
    Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
    var created = await postResponse.Content.ReadFromJsonAsync<Transaction>();
    Assert.NotNull(created);
    try
        {
                var getResponse = await client.GetAsync($"/api/transactions/{created.Id}");
    Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    var retrieved =
    await getResponse.Content.ReadFromJsonAsync<Transaction>();

    Assert.NotNull(retrieved);
    Assert.Equal(created.Id, retrieved.Id);
    Assert.Equal(transaction.Description,retrieved.Description);
    Assert.Equal(transaction.Amount,retrieved.Amount);
    Assert.Equal(transaction.Category,retrieved.Category);
        }
    finally
        {
            await client.DeleteAsync($"/api/transactions/{created.Id}");
        }


}
}