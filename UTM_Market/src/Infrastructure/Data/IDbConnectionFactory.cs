using System.Data;

namespace UTM_Market.Infrastructure.Data;

/// <summary>
/// Defines a factory for creating database connections.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Creates a new and open database connection.
    /// </summary>
    /// <returns>A new instance of <see cref="IDbConnection"/>.</returns>
    IDbConnection CreateConnection();
}
