using Npgsql;

namespace KtTrading.Data;

public static class DatabaseConnectionFactory
{
    public static string GetConnectionString(IConfiguration configuration)
    {
        var configuredConnectionString = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

        var connectionString = new NpgsqlConnectionStringBuilder(configuredConnectionString)
        {
            Database = "KtTransport"
        };

        if (string.IsNullOrWhiteSpace(connectionString.Password))
        {
            connectionString.Password = configuration["ConnectionStrings:Postgres:Password"]
                ?? Environment.GetEnvironmentVariable("POSTGRES_PASSWORD")
                ?? throw new InvalidOperationException(
                    "Set ConnectionStrings:Postgres:Password in user secrets or set the POSTGRES_PASSWORD environment variable.");
        }

        return connectionString.ConnectionString;
    }
}
