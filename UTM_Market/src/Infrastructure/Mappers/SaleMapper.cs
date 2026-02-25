using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;
using System.Linq;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provides AOT-compatible, high-performance extension methods for deep mapping
/// between the Sale aggregate (domain) and its corresponding data entities.
/// </summary>
public static class SaleMapper
{
    /// <summary>
    /// Transforms a VentaEntity and its details into a complete Sale aggregate root.
    /// This is a "deep" mapping operation.
    /// </summary>
    /// <param name="ventaEntity">The main sale entity from the database.</param>
    /// <param name="detallesEntity">The collection of sale detail entities from the database.</param>
    /// <param name="productos">The collection of related Product domain objects, pre-fetched for performance.</param>
    /// <returns>A fully constituted Sale aggregate root.</returns>
    /// <exception cref="ArgumentNullException">Thrown if any of the required arguments are null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if a product required by a detail is not found.</exception>
    public static Sale ToDomain(this VentaEntity ventaEntity, IEnumerable<DetalleVentaEntity> detallesEntity, IEnumerable<Product> productos)
    {
        ArgumentNullException.ThrowIfNull(ventaEntity);
        ArgumentNullException.ThrowIfNull(detallesEntity);
        ArgumentNullException.ThrowIfNull(productos);

        var sale = new Sale(ventaEntity.VentaID, ventaEntity.Folio)
        {
            Status = (SaleStatus)ventaEntity.Estatus // Cast from byte to enum
        };
        
        // Use a dictionary for fast lookups (O(1)) of products by ID
        var productLut = productos.ToDictionary(p => p.ProductID);

        foreach (var detalleEntity in detallesEntity)
        {
            if (!productLut.TryGetValue(detalleEntity.ProductoID, out var product))
            {
                throw new InvalidOperationException($"Product with ID {detalleEntity.ProductoID} not found for sale detail {detalleEntity.DetalleID}.");
            }
            
            // The Sale.AddDetail method correctly encapsulates the logic of creating a SaleDetail
            sale.AddDetail(product, detalleEntity.Cantidad);
        }

        return sale;
    }

    /// <summary>
    /// Transforms a Sale aggregate root into a VentaEntity for persistence.
    /// </summary>
    /// <param name="sale">The Sale domain object.</param>
    /// <returns>A VentaEntity ready for persistence.</returns>
    public static VentaEntity ToEntity(this Sale sale)
    {
        ArgumentNullException.ThrowIfNull(sale);

        return new VentaEntity(sale.SaleID)
        {
            Folio = sale.Folio,
            FechaVenta = sale.SaleDate,
            TotalArticulos = sale.TotalItems, // Calculated from domain
            TotalVenta = sale.TotalSale,       // Calculated from domain
            Estatus = (byte)sale.Status      // Cast from enum to byte
        };
    }

    /// <summary>
    /// Transforms a collection of SaleDetail domain objects into a collection of DetalleVentaEntity for persistence.
    /// </summary>
    /// <param name="saleDetails">The collection of SaleDetail domain objects.</param>
    /// <param name="ventaId">The parent VentaID to associate with each detail.</param>
    /// <returns>A list of DetalleVentaEntity objects.</returns>
    public static IEnumerable<DetalleVentaEntity> ToEntity(this IEnumerable<SaleDetail> saleDetails, int ventaId)
    {
        ArgumentNullException.ThrowIfNull(saleDetails);

        return saleDetails.Select(d => new DetalleVentaEntity(0) // Assuming ID is auto-generated
        {
            VentaID = ventaId,
            ProductoID = d.Product.ProductID,
            PrecioUnitario = d.UnitPrice,
            Cantidad = d.Quantity,
            TotalDetalle = d.TotalDetail
        });
    }
}
