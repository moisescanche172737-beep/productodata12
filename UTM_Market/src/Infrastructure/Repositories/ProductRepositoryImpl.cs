using System.Data;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.Data.SqlClient;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// A Native AOT-compatible implementation of the <see cref="IProductRepository"/>.
/// This repository uses raw ADO.NET and manual mapping to avoid reflection.
/// </summary>
internal sealed class ProductRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        
        const string query = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @ProductId";
        await using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@ProductId", productId);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapReaderToEntity(reader);
            return entity.ToDomain();
        }
        return null;
    }

    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto ORDER BY Nombre;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapReaderToEntity(reader);
            yield return entity.ToDomain();
        }
    }

    public async IAsyncEnumerable<Product> FindAsync(string? skuFilter, string? brandFilter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        var queryBuilder = new StringBuilder("SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1");
        
        var command = new SqlCommand();

        if (!string.IsNullOrWhiteSpace(skuFilter))
        {
            queryBuilder.Append(" AND SKU = @SKU");
            command.Parameters.AddWithValue("@SKU", skuFilter);
        }
        if (!string.IsNullOrWhiteSpace(brandFilter))
        {
            queryBuilder.Append(" AND Marca = @Marca");
            command.Parameters.AddWithValue("@Marca", brandFilter);
        }

        command.CommandText = queryBuilder.ToString();
        command.Connection = (SqlConnection)connection;
        
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var entity = MapReaderToEntity(reader);
            yield return entity.ToDomain();
        }
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        var entity = product.ToEntity();

        const string query = "INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock);";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        var entity = product.ToEntity();

        const string query = "UPDATE Producto SET Nombre = @Nombre, SKU = @SKU, Marca = @Marca, Precio = @Precio, Stock = @Stock WHERE ProductoID = @ProductoID;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        command.Parameters.AddWithValue("@ProductoID", entity.ProductoID);
        command.Parameters.AddWithValue("@Nombre", entity.Nombre);
        command.Parameters.AddWithValue("@SKU", entity.SKU);
        command.Parameters.AddWithValue("@Marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@Precio", entity.Precio);
        command.Parameters.AddWithValue("@Stock", entity.Stock);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "UPDATE Producto SET Stock = @Stock WHERE ProductoID = @ProductoID;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        command.Parameters.AddWithValue("@ProductoID", productId);
        command.Parameters.AddWithValue("@Stock", newStock);

        var rowsAffected = await command.ExecuteNonQueryAsync(cancellationToken);
        
        // --- TEMPORARY DIAGNOSTIC ---
        Console.WriteLine($"[DEBUG] UpdateStockAsync: ProductID={productId}, NewStock={newStock}, RowsAffected={rowsAffected}");
    }
    
    public async Task<int> CountAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        const string query = "SELECT COUNT(*) FROM Producto;";
        await using var command = new SqlCommand(query, (SqlConnection)connection);

        var result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null ? 0 : Convert.ToInt32(result);
    }

    private static ProductoEntity MapReaderToEntity(IDataRecord reader)
    {
        return new ProductoEntity(reader.GetInt32(0))
        {
            Nombre = reader.GetString(1),
            SKU = reader.GetString(2),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
