using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace UTM_Market.Infrastructure.Data;

/// <summary>
/// Implementation of <see cref="IDbConnectionFactory"/> for SQL Server.
/// </summary>
internal sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory, IDisposable
{
    private readonly string _connectionString = options.Value.DefaultConnection;

    public IDbConnection CreateConnection()
    {
        var connection = new SqlConnection(_connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }

    public void Dispose()
    {
        // In this simple case, there are no resources to dispose.
        // If the factory held a connection pool or other resources, they would be cleaned up here.
    }
}
