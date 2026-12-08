using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Npgsql;

public class FinTrackWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        string connectionString = Environment.GetEnvironmentVariable("FINTRACK_TEST_CONNECTION")
                                  ?? throw new InvalidOperationException(
                                    "FINTRACK_TEST_CONNECTION is not configured."
                                  );
        var connectionBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        if(connectionBuilder.Database != "fintrack_test_db")
        {
            throw new InvalidOperationException(
                "Integration tests must use fintrack_test_db"
            );
        }
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = connectionString
                });
        });
    }
}