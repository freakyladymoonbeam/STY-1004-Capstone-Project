using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using IoTPlatform.Infrastructure.Data;
using Microsoft.Extensions.Configuration;


namespace IoTPlatform.IntegrationTests.Fixtures;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // Disable database seeding and migrations during integration tests.
        // Each test creates its own empty SQLite database.
        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["Database:SeedData"] = "false",
                    ["Database:ApplyMigrations"] = "false"
                });
        });

        builder.ConfigureTestServices(services =>
        {
            // Remove the API's SQL Server database configuration.
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType ==
                    typeof(IDbContextOptionsConfiguration<IoTPlatformDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Keep the temporary SQLite database alive.
            services.AddSingleton<DbConnection>(_ =>
            {
                var connection = new SqliteConnection(
                    "DataSource=:memory:");

                connection.Open();

                return connection;
            });

            // Configure the API to use SQLite instead of SQL Server.
            services.AddDbContext<IoTPlatformDbContext>(
                (serviceProvider, options) =>
                {
                    var connection =
                        serviceProvider.GetRequiredService<DbConnection>();

                    options.UseSqlite(connection);
                });
        });
    }
}