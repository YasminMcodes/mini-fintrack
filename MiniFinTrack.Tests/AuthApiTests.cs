using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

public class AuthApiTests
{
    [Fact]
    public async Task GetTransactions_WithoutToken_ReturnsUnauthorized()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        var getResponse = await client.GetAsync($"/api/transactions");
        Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
    }
     [Fact]
    public async Task GetTransactions_WithInvalidToken_ReturnsUnauthorized()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "not-a-real-token");
        var getResponse = await client.GetAsync($"/api/transactions");
        Assert.Equal(HttpStatusCode.Unauthorized, getResponse.StatusCode);
    }
     [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsConflict()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register",
        new { Email = AuthTestHelper.TestEmail, Password = AuthTestHelper.TestPassword });
        var postResponse = await client.PostAsJsonAsync("/api/auth/register",
        new { Email = AuthTestHelper.TestEmail, Password = AuthTestHelper.TestPassword });
        Assert.Equal(HttpStatusCode.Conflict, postResponse.StatusCode);
    }
     [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register",
        new { Email = AuthTestHelper.TestEmail, Password = AuthTestHelper.TestPassword });
        var postResponse = await client.PostAsJsonAsync("/api/auth/login",
        new { Email = AuthTestHelper.TestEmail, Password = "Wrong-Password"});
        Assert.Equal(HttpStatusCode.Unauthorized, postResponse.StatusCode);
        string body = await postResponse.Content.ReadAsStringAsync();
        Assert.Contains("Invalid email or password.", body);
    }

     [Fact]
    public async Task Register_WithShortPassword_ReturnsBadRequest()
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/auth/register",
        new { Email = $"short-{Guid.NewGuid()}@mail.com", Password = "short"});
        var registerResponse = await client.PostAsJsonAsync("/api/auth/register",
        new { Email = $"short-{Guid.NewGuid()}@mail.com", Password = "short"});
        Assert.Equal(HttpStatusCode.BadRequest, registerResponse.StatusCode);
    }
}