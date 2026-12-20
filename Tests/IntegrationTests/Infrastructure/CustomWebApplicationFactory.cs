using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Repository.Models;

namespace IntegrationTests.Infrastructure
{
    public class CustomWebApplicationFactory : WebApplicationFactory<Program>
    {
        public const string TestDatabaseName = "My_Stor_Test";
        private const string ConnectionStringVariable = "MYSTOR_TEST_CONNECTION";
        private const string DefaultConnectionString =
            "Server=DESKTOP-4G5A9E;Database=" + TestDatabaseName + ";Integrated Security=True;TrustServerCertificate=True";

        public string ConnectionString { get; } = ReadConnectionString();

        private static string ReadConnectionString()
        {
            string connectionString = Environment.GetEnvironmentVariable(ConnectionStringVariable) ?? DefaultConnectionString;
            string databaseName = new SqlConnectionStringBuilder(connectionString).InitialCatalog;

            // The fixture deletes and recreates this database, so it must never be the real one.
            if (databaseName != TestDatabaseName)
                throw new InvalidOperationException(
                    $"Integration tests may only use the '{TestDatabaseName}' database, but {ConnectionStringVariable} points to '{databaseName}'.");

            return connectionString;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<DbContextOptions<MyStorContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<MyStorContext>>();
                services.AddDbContext<MyStorContext>(options => options.UseSqlServer(ConnectionString), ServiceLifetime.Transient);

                // Removes NLog too, so tests don't write log files or send error emails.
                services.RemoveAll<ILoggerProvider>();
            });
        }
    }
}
