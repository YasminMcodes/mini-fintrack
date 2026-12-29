using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Xunit;

public static class AuthTestHelper
{
    public const string TestEmail = "integration-tests@mail.com";
    public const string TestPassword = "longenough";
    private record TokenResponse(string Token);
    public static async Task AuthenticateAsync(HttpClient client)
    {
        using var factory = new FinTrackWebApplicationFactory();
        using var authClient = factory.CreateClient();
        await authClient.PostAsJsonAsync("/api/auth/register", new {Email= TestEmail, Password= TestPassword});
        var loginResponse = await authClient.PostAsJsonAsync("/api/auth/login",new {Email= TestEmail, Password= TestPassword});
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        var body = await loginResponse.Content.ReadFromJsonAsync<TokenResponse>();
        Assert.NotNull(body);
        client.DefaultRequestHeaders.Authorization =
           new AuthenticationHeaderValue("Bearer", body.Token);
    }
}