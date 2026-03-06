using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases; // For CustomerFilter
using UTM_Market.Infrastructure.Data;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// A Native AOT-compatible implementation of the <see cref="ICustomerRepository"/>.
/// This repository uses raw ADO.NET and manual mapping to avoid reflection.
/// </summary>
internal sealed class CustomerRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : ICustomerRepository
{
    public async Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "SELECT CustomerID, FullName, Email, IsActive FROM Clientes WHERE CustomerID = @CustomerId";
        await using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@CustomerId", customerId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapReaderToDomain(reader);
        }
        return null;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "SELECT CustomerID, FullName, Email, IsActive FROM Clientes WHERE Email = @Email";
        await using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Email", email);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapReaderToDomain(reader);
        }
        return null;
    }

    public async IAsyncEnumerable<Customer> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "SELECT CustomerID, FullName, Email, IsActive FROM Clientes ORDER BY FullName;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapReaderToDomain(reader);
        }
    }

    public async IAsyncEnumerable<Customer> FindAsync(CustomerFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        var queryBuilder = new StringBuilder("SELECT CustomerID, FullName, Email, IsActive FROM Clientes WHERE 1=1");
        var command = new SqlCommand();

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            queryBuilder.Append(" AND FullName LIKE @FullName");
            command.Parameters.AddWithValue("@FullName", $"%{filter.FullName}%");
        }
        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            queryBuilder.Append(" AND Email LIKE @Email");
            command.Parameters.AddWithValue("@Email", $"%{filter.Email}%");
        }
        if (filter.IsActive.HasValue)
        {
            queryBuilder.Append(" AND IsActive = @IsActive");
            command.Parameters.AddWithValue("@IsActive", filter.IsActive.Value);
        }

        command.CommandText = queryBuilder.ToString();
        command.Connection = (SqlConnection)connection;

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapReaderToDomain(reader);
        }
    }

    public async Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "INSERT INTO Clientes (FullName, Email, IsActive) VALUES (@FullName, @Email, @IsActive); SELECT SCOPE_IDENTITY();"; // Get generated ID

        await using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);

        var newId = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
        
        // Update the customer object with the newly generated ID
        customer.CustomerId = newId; 
        return customer;
    }

    public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "UPDATE Clientes SET FullName = @FullName, Email = @Email, IsActive = @IsActive WHERE CustomerID = @CustomerId;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        command.Parameters.AddWithValue("@FullName", customer.FullName);
        command.Parameters.AddWithValue("@Email", customer.Email);
        command.Parameters.AddWithValue("@IsActive", customer.IsActive);
        command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(int customerId, bool isActive, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "UPDATE Clientes SET IsActive = @IsActive WHERE CustomerID = @CustomerId;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        command.Parameters.AddWithValue("@IsActive", isActive);
        command.Parameters.AddWithValue("@CustomerId", customerId);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static Customer MapReaderToDomain(IDataRecord reader)
    {
        // Use default constructor and assign properties, as Customer.cs was simplified
        var customer = new Customer();
        customer.CustomerId = reader.GetInt32(0);
        customer.FullName = reader.GetString(1);
        customer.Email = reader.GetString(2);
        customer.IsActive = reader.GetBoolean(3);
        return customer;
    }
}
