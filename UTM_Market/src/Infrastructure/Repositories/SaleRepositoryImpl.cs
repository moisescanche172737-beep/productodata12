using System.Data;
using Microsoft.Data.SqlClient;
using System.Runtime.CompilerServices;
using System.Text;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;
using UTM_Market.Infrastructure.Data;
using UTM_Market.Infrastructure.Mappers;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Repositories;

/// <summary>
/// Native AOT-compatible implementation of the <see cref="ISaleRepository"/>.
/// This repository uses raw ADO.NET and a single, grouped query to prevent N+1 problems
/// when loading the Sale aggregate and its details.
/// </summary>
internal sealed class SaleRepositoryImpl(IDbConnectionFactory dbConnectionFactory) : ISaleRepository
{
    private const string BaseSaleQuery = @"
        SELECT
            v.VentaID, v.Folio, v.FechaVenta, v.Estatus, v.TotalArticulos, v.TotalVenta,
            dv.DetalleID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle,
            p.ProductoID, p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
        FROM Venta v
        JOIN DetalleVenta dv ON v.VentaID = dv.VentaID
        JOIN Producto p ON dv.ProductoID = p.ProductoID";

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var query = $"{BaseSaleQuery} WHERE v.VentaID = @Id ORDER BY v.VentaID;";
        
        using var connection = dbConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(query, (SqlConnection)connection);
        command.Parameters.AddWithValue("@Id", id);

        var sales = await ProcessSaleStream(command, cancellationToken);
        return sales.FirstOrDefault();
    }

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var query = $"{BaseSaleQuery} ORDER BY v.VentaID;";
        
        using var connection = dbConnectionFactory.CreateConnection();
        await using var command = new SqlCommand(query, (SqlConnection)connection);
        
        var sales = await ProcessSaleStream(command, cancellationToken);
        foreach (var sale in sales)
        {
            yield return sale;
        }
    }
    
    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = dbConnectionFactory.CreateConnection();
        var queryBuilder = new StringBuilder(BaseSaleQuery);
        var command = new SqlCommand();
        
        queryBuilder.Append(" WHERE 1=1");
        
        if (filter.StartDate is not null)
        {
            queryBuilder.Append(" AND v.FechaVenta >= @StartDate");
            command.Parameters.AddWithValue("@StartDate", filter.StartDate);
        }
        if (filter.EndDate is not null)
        {
            queryBuilder.Append(" AND v.FechaVenta <= @EndDate");
            command.Parameters.AddWithValue("@EndDate", filter.EndDate);
        }
        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            queryBuilder.Append(" AND v.Folio = @Folio");
            command.Parameters.AddWithValue("@Folio", filter.Folio);
        }
        if (filter.Status is not null)
        {
            queryBuilder.Append(" AND v.Estatus = @Status");
            command.Parameters.AddWithValue("@Status", (byte)filter.Status);
        }
        if (filter.MinimumTotal is not null)
        {
            queryBuilder.Append(" AND v.TotalVenta >= @MinimumTotal");
            command.Parameters.AddWithValue("@MinimumTotal", filter.MinimumTotal);
        }
        
        queryBuilder.Append(" ORDER BY v.VentaID;");
        command.CommandText = queryBuilder.ToString();
        command.Connection = (SqlConnection)connection;

        var sales = await ProcessSaleStream(command, cancellationToken);
        foreach (var sale in sales)
        {
            yield return sale;
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)dbConnectionFactory.CreateConnection();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var ventaEntity = sale.ToEntity();
            
            const string insertVentaQuery = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@Folio, @FechaVenta, @TotalArticulos, @TotalVenta, @Estatus);
                SELECT SCOPE_IDENTITY();";

            await using var ventaCommand = new SqlCommand(insertVentaQuery, connection, transaction);
            ventaCommand.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
            ventaCommand.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
            ventaCommand.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
            ventaCommand.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
            ventaCommand.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);

            var newVentaId = Convert.ToInt32(await ventaCommand.ExecuteScalarAsync(cancellationToken));
            var detalleEntities = sale.SaleDetails.ToEntity(newVentaId);

            foreach (var detalle in detalleEntities)
            {
                const string insertDetalleQuery = @"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                    VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle);";
                await using var detalleCommand = new SqlCommand(insertDetalleQuery, connection, transaction);
                detalleCommand.Parameters.AddWithValue("@VentaID", detalle.VentaID);
                detalleCommand.Parameters.AddWithValue("@ProductoID", detalle.ProductoID);
                detalleCommand.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                detalleCommand.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                detalleCommand.Parameters.AddWithValue("@TotalDetalle", detalle.TotalDetalle);
                await detalleCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);

            // Return a new sale object reflecting the persisted state (with the new ID)
            return new Sale(newVentaId, sale.Folio); 
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
    
    public async Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await using var connection = (SqlConnection)dbConnectionFactory.CreateConnection();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);

        try
        {
            var ventaEntity = sale.ToEntity();
            
            const string updateVentaQuery = @"
                UPDATE Venta SET 
                    Folio = @Folio, 
                    FechaVenta = @FechaVenta, 
                    TotalArticulos = @TotalArticulos, 
                    TotalVenta = @TotalVenta, 
                    Estatus = @Estatus
                WHERE VentaID = @VentaID;";
            
            await using var ventaCommand = new SqlCommand(updateVentaQuery, connection, transaction);
            ventaCommand.Parameters.AddWithValue("@VentaID", ventaEntity.VentaID);
            ventaCommand.Parameters.AddWithValue("@Folio", ventaEntity.Folio);
            ventaCommand.Parameters.AddWithValue("@FechaVenta", ventaEntity.FechaVenta);
            ventaCommand.Parameters.AddWithValue("@TotalArticulos", ventaEntity.TotalArticulos);
            ventaCommand.Parameters.AddWithValue("@TotalVenta", ventaEntity.TotalVenta);
            ventaCommand.Parameters.AddWithValue("@Estatus", ventaEntity.Estatus);
            await ventaCommand.ExecuteNonQueryAsync(cancellationToken);

            // Simple approach: delete existing details and re-insert them
            var deleteDetailsCommand = new SqlCommand("DELETE FROM DetalleVenta WHERE VentaID = @VentaID", connection, transaction);
            deleteDetailsCommand.Parameters.AddWithValue("@VentaID", sale.SaleID);
            await deleteDetailsCommand.ExecuteNonQueryAsync(cancellationToken);

            var detalleEntities = sale.SaleDetails.ToEntity(sale.SaleID);
             foreach (var detalle in detalleEntities)
            {
                const string insertDetalleQuery = @"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                    VALUES (@VentaID, @ProductoID, @PrecioUnitario, @Cantidad, @TotalDetalle);";
                await using var detalleCommand = new SqlCommand(insertDetalleQuery, connection, transaction);
                detalleCommand.Parameters.AddWithValue("@VentaID", detalle.VentaID);
                detalleCommand.Parameters.AddWithValue("@ProductoID", detalle.ProductoID);
                detalleCommand.Parameters.AddWithValue("@PrecioUnitario", detalle.PrecioUnitario);
                detalleCommand.Parameters.AddWithValue("@Cantidad", detalle.Cantidad);
                detalleCommand.Parameters.AddWithValue("@TotalDetalle", detalle.TotalDetalle);
                await detalleCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
    
    private static async Task<List<Sale>> ProcessSaleStream(SqlCommand command, CancellationToken cancellationToken)
    {
        var salesData = new Dictionary<int, (VentaEntity Venta, List<DetalleVentaEntity> Detalles, Dictionary<int, Product> Productos)>();

        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var ventaId = reader.GetInt32(0);
            if (!salesData.ContainsKey(ventaId))
            {
                var ventaEntity = new VentaEntity(ventaId)
                {
                    Folio = reader.GetString(1),
                    FechaVenta = reader.GetDateTime(2),
                    Estatus = reader.GetByte(3),
                    TotalArticulos = reader.GetInt32(4),
                    TotalVenta = reader.GetDecimal(5)
                };
                salesData[ventaId] = (ventaEntity, new List<DetalleVentaEntity>(), new Dictionary<int, Product>());
            }

            var saleData = salesData[ventaId];
            
            var productoId = reader.GetInt32(10);
            var detalleEntity = new DetalleVentaEntity(reader.GetInt32(6))
            {
                VentaID = ventaId,
                ProductoID = productoId,
                PrecioUnitario = reader.GetDecimal(7),
                Cantidad = reader.GetInt32(8),
                TotalDetalle = reader.GetDecimal(9)
            };
            saleData.Detalles.Add(detalleEntity);

            if (!saleData.Productos.ContainsKey(productoId))
            {
                var product = new Product(productoId)
                {
                    Name = reader.GetString(11),
                    SKU = reader.GetString(12),
                    Brand = reader.IsDBNull(13) ? null : reader.GetString(13),
                    Price = reader.GetDecimal(14),
                    Stock = reader.GetInt32(15)
                };
                saleData.Productos[productoId] = product;
            }
        }

        return salesData.Values
            .Select(data => data.Venta.ToDomain(data.Detalles, data.Productos.Values))
            .ToList();
    }
}
