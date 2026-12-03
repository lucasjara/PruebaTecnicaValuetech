using Regions.Data.Database;
using Xunit;

namespace Regions.Data.Tests;

public sealed class SqlConnectionFactoryTests
{
    [Fact]
    public void Constructor_Throws_ForNullOrEmptyConnectionString()
    {
        Assert.Throws<ArgumentException>(() => new SqlConnectionFactory(""));
        Assert.Throws<ArgumentException>(() => new SqlConnectionFactory("   "));
    }

    [Fact]
    public void CreateConnection_AppendsDefaultConnectRetryCount()
    {
        var factory = new SqlConnectionFactory("Server=.;Database=Regions;Trusted_Connection=True");

        using var connection = factory.CreateConnection();

        Assert.Contains("ConnectRetryCount=3", connection.ConnectionString, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void CreateConnection_PreservesExistingConnectRetryCount()
    {
        var factory = new SqlConnectionFactory("Server=.;Database=Regions;ConnectRetryCount=5");

        using var connection = factory.CreateConnection();

        Assert.Contains("ConnectRetryCount=5", connection.ConnectionString, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("ConnectRetryCount=3", connection.ConnectionString, StringComparison.OrdinalIgnoreCase);
    }
}