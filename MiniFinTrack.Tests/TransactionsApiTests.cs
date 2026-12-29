using Xunit;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniFinTrack.Api.Data;
using MiniFinTrack.Api.Models;
using MiniFinTrack.Api.Dtos;
using Microsoft.AspNetCore.Mvc.Diagnostics;

public class TransactionsApiTests
{
    [Fact]
    public async Task PostTransaction_WithNegativeAmount_ReturnsBadRequest()
    {
        // Arrange
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
        var transaction = new
            {
                Description = "Coffee",
                Amount = -5.50m,
                Type = "Expense",
                Category = "Food",
                Date = "2026-12-21"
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
        await AuthTestHelper.AuthenticateAsync(client);

        var transaction = new
            {
            Description = "Coffee",
            Amount = 5.50m,
            Type = "Expense",
            Category = "Food",
            Date = "2026-12-21"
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
                Assert.Equal(transaction.Type,retrieved.Type);
            }
        finally
            {
                var deleteResponse = await client.DeleteAsync($"/api/transactions/{created.Id}");
                Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
                var afterDeleteResponse = await client.GetAsync($"/api/transactions/{created.Id}");
                Assert.Equal(HttpStatusCode.NotFound, afterDeleteResponse.StatusCode);
            }
        }
     [Fact]
    public async Task GetTransaction_WithNonexistentId_ReturnsNotFound()
    {
        // Arrange
        using var factory = new FinTrackWebApplicationFactory();
        using var client =  factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
        // Act
        var getResponse = await client.GetAsync($"/api/transactions/999999999");
        // Assert
        Assert.Equal(HttpStatusCode.NotFound,getResponse.StatusCode);
    }
    [Fact]
    public async Task PostTransaction_WithZeroAmount_ReturnsBadRequest()
    {
         var transaction = new
            {
            Description = "Coffee",
            Amount = 0m,
            Type = "Expense",
            Category = "Food",
            Date = "2026-12-21"
            };
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
         var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        transaction);
        Assert.Equal(HttpStatusCode.BadRequest,postResponse.StatusCode);
    }
    [Fact]
    public async Task PostTransaction_WithInvalidType_ReturnsBadRequest()
    {
         var transaction = new
            {
            Description = "Coffee",
            Amount = 5.50m,
            Type = "Food",
            Category = "Food",
            Date = "2026-12-21"
            };
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
         var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        transaction);
        Assert.Equal(HttpStatusCode.BadRequest,postResponse.StatusCode);
    }
    [Fact]
    public async Task PostTransaction_WithInvalidCategory_ReturnsBadRequest()
    {
         var transaction = new
            {
            Description = "Coffee",
            Amount = 5.50m,
            Type = "Expense",
            Category = "Food2",
            Date = "2026-12-21"
            };
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
         var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        transaction);
        Assert.Equal(HttpStatusCode.BadRequest,postResponse.StatusCode);
    }
    [Fact]
    public async Task PostTransaction_WithSadaqahCategory_IsSavedAndReturned()
    {
         var transaction = new
            {
            Description = "Gaza",
            Amount = 10m,
            Type = "Expense",
            Category = "Sadaqah",
            Date = "2026-12-21"
            };
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
         var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        transaction);
        var created = await postResponse.Content.ReadFromJsonAsync<Transaction>();
        try
        {
            Assert.Equal(HttpStatusCode.Created,postResponse.StatusCode); 
            Assert.NotNull(created);
            Assert.Equal("Sadaqah", created.Category);
        }
     
       finally
       {   if(created != null && postResponse.IsSuccessStatusCode)
            {
             var deleteResponse = await client.DeleteAsync($"/api/transactions/{created.Id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            var afterDeleteResponse = await client.GetAsync($"/api/transactions/{created.Id}");
            Assert.Equal(HttpStatusCode.NotFound, afterDeleteResponse.StatusCode);
            }
        }
    }
    [Fact]
    public async Task GetTransactions_WhenDatabaseUnavailable_ReturnsInternalServerError()
    {
        // Arrange
        using var factory = new BrokenDatabaseWebApplicationFactory();
        using var client = factory.CreateClient();
        await AuthTestHelper.AuthenticateAsync(client);
        // Act
        var getResponse = await client.GetAsync("/api/transactions");
        // Assert
        Assert.Equal(HttpStatusCode.InternalServerError,getResponse.StatusCode);
        string body = await getResponse.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Username=test_failure_user", body);
        Assert.DoesNotContain("NpgsqlException",body);
    }
    [Fact]
    public async Task GetTransactions_WithPageSize_ReturnsPagedResult()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient(); 
        await AuthTestHelper.AuthenticateAsync(client);  
        string marker = $"paging-{Guid.NewGuid()}";
        List<int> createdIds = new List<int>();
        try
        {
        for(int i = 1; i<=3; i++)
        {
             var transaction = new
            {
            Description = marker,
            Amount = 10m,
            Type = "Expense",
            Category = "Food",
            Date = "2026-12-21"
            };
        var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        transaction);
        Assert.Equal(HttpStatusCode.Created,postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<Transaction>();
            Assert.NotNull(created);
            createdIds.Add(created.Id);
        }
        var getResponse = await client.GetAsync($"/api/transactions?search={marker}&pageSize=2");
        var result = await getResponse.Content.ReadFromJsonAsync<PagedResult<Transaction>>();
        Assert.Equal(HttpStatusCode.OK,getResponse.StatusCode);
        Assert.NotNull(result);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.TotalPages);

        }
        finally
        {
            foreach(int id in createdIds)
            {
             var deleteResponse = await client.DeleteAsync($"/api/transactions/{id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            var afterDeleteResponse = await client.GetAsync($"/api/transactions/{id}");
            Assert.Equal(HttpStatusCode.NotFound, afterDeleteResponse.StatusCode);
            }
        }
    }
    [Fact]
    public async Task GetTransactions_ByDefault_ReturnsNewestDateFirst()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient(); 
        await AuthTestHelper.AuthenticateAsync(client);  
        string marker = $"date-order-{Guid.NewGuid()}";
        List<int> createdIds = new List<int>();
        try
        {
          var newerTransaction = new
            {
            Description = marker,
            Amount = 10m,
            Type = "Expense",
            Category = "Food",
            Date = "2026-12-20"
            };
             var olderTransaction = new
            {
            Description = marker,
            Amount = 110m,
            Type = "Expense",
            Category = "Food",
            Date = "2026-11-01"
            };
        var postResponse = await client.PostAsJsonAsync(
        "/api/transactions",
        newerTransaction);
        Assert.Equal(HttpStatusCode.Created,postResponse.StatusCode);
        var created = await postResponse.Content.ReadFromJsonAsync<Transaction>();
            Assert.NotNull(created);
            createdIds.Add(created.Id);
        var postResponse2 = await client.PostAsJsonAsync(
        "/api/transactions",
        olderTransaction); 
        Assert.Equal(HttpStatusCode.Created,postResponse2.StatusCode);
        var created2 = await postResponse2.Content.ReadFromJsonAsync<Transaction>();
            Assert.NotNull(created2);
            createdIds.Add(created2.Id);
        var getResponse = await client.GetAsync($"/api/transactions?search={marker}&pageSize=2");
        Assert.Equal(HttpStatusCode.OK,getResponse.StatusCode);
        var result = await getResponse.Content.ReadFromJsonAsync<PagedResult<Transaction>>();
        Assert.NotNull(result);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(new DateOnly(2026, 12, 20),result.Items[0].Date);
        Assert.Equal(new DateOnly(2026,11,01),result.Items[1].Date);
        }
        finally
        {
            foreach(int id in createdIds)
            {
             var deleteResponse = await client.DeleteAsync($"/api/transactions/{id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            var afterDeleteResponse = await client.GetAsync($"/api/transactions/{id}");
            Assert.Equal(HttpStatusCode.NotFound, afterDeleteResponse.StatusCode);
            }
        }
    }
}