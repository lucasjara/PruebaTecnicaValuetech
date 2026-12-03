using Microsoft.Data.SqlClient;

namespace Regions.Data.Database;

public sealed class SqlConnectionFactory
{
    private const string DefaultConnectRetryCount = "ConnectRetryCount=3";

    private readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
        }

        _connectionString = connectionString.Contains("ConnectRetryCount", StringComparison.OrdinalIgnoreCase)
            ? connectionString
            : $"{connectionString.TrimEnd(';')};{DefaultConnectRetryCount}";
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }
}