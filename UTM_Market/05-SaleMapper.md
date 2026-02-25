# Manifiesto del Mapeador de Ventas (Agregado Completo)

Este documento detalla la implementación de `SaleMapper`, el componente de la capa de infraestructura responsable de la traducción del agregado de `Venta` (compuesto por `Sale` y `SaleDetail`) entre las capas de Dominio y Persistencia. El diseño está optimizado para **.NET 10 Native AOT** y se centra en el mapeo profundo (*deep mapping*) de colecciones.

## 1. Árbol de Directorios de la Capa de Infraestructura

Con la adición del `SaleMapper`, la capa de infraestructura queda estructurada de la siguiente manera:

```
src/Infrastructure/
├── Mappers/
│   ├── ProductMapper.cs
│   └── SaleMapper.cs
└── Models/
    └── Data/
        ├── DetalleVentaEntity.cs
        ├── ProductoEntity.cs
        └── VentaEntity.cs
```

## 2. Código Fuente de `SaleMapper.cs`

El mapeador se ha implementado como una clase estática con métodos de extensión, siguiendo el patrón establecido para garantizar el máximo rendimiento y la compatibilidad con AOT. La lógica clave reside en la orquestación del mapeo de la entidad principal y su colección de detalles.

```csharp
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
```

## 3. Ejemplo de Uso en un Repositorio

La recuperación de un agregado `Sale` completo requiere orquestar varias consultas y luego usar el mapeador para ensamblar el objeto de dominio.

```csharp
// --- Fragmento de un hipotético SaleRepository.cs ---

public async Task<Sale?> GetSaleAggregateByIdAsync(int saleId)
{
    await using var connection = new SqlConnection(_connectionString);
    
    // 1. Obtener la entidad principal de la venta
    var ventaEntity = await connection.QuerySingleOrDefaultAsync<VentaEntity>(
        "SELECT * FROM Venta WHERE VentaID = @saleId", new { saleId });

    if (ventaEntity == null) return null;

    // 2. Obtener todas las entidades de detalle asociadas
    var detallesEntity = (await connection.QueryAsync<DetalleVentaEntity>(
        "SELECT * FROM DetalleVenta WHERE VentaID = @saleId", new { saleId })).ToList();

    // 3. Obtener todos los Product-ID únicos de los detalles
    var productIds = detallesEntity.Select(d => d.ProductoID).Distinct();

    // 4. Pre-cargar todos los objetos de dominio de Product necesarios
    var productosDomain = (await connection.QueryAsync<ProductoEntity>(
        "SELECT * FROM Producto WHERE ProductoID IN @productIds", new { productIds }))
        .Select(p => p.ToDomain()) // Usando ProductMapper
        .ToList();

    // 5. Usar el SaleMapper para ensamblar el agregado completo, pasando todas las piezas
    return ventaEntity.ToDomain(detallesEntity, productosDomain);
}
```

## 4. Nota de Arquitectura: C# 14 y Mapeo de Agregados

El uso de **métodos de extensión estáticos en C# 14** para el mapeo de agregados complejos como `Sale` ofrece ventajas significativas en una arquitectura limpia y moderna:

1.  **Orquestación Clara y AOT-Friendly:** El patrón obliga al desarrollador a ser explícito sobre las dependencias de datos. Como se ve en el ejemplo, el repositorio debe obtener `VentaEntity`, `DetalleVentaEntity` y los `Product` correspondientes. El mapeador simplemente los "ensambla". Esta claridad es perfecta para el análisis estático de AOT, ya que no hay rutas de código ocultas ni dependencias mágicas.

2.  **Rendimiento en el Mapeo de Colecciones:** Al pasar las colecciones completas al mapeador, podemos usar estructuras de datos de alto rendimiento como diccionarios (usado como una tabla de búsqueda o *look-up table*, `productLut`) para correlacionar los detalles con sus productos en tiempo O(1) por cada detalle, en lugar de iterar la lista de productos para cada detalle (lo que sería O(N*M)). Esto es crucial para ventas con muchos artículos.

3.  **Preservación de la Pureza del Dominio:** El objeto de dominio `SaleDetail` requiere un objeto `Product` real, no solo un `ProductoID`. Esta restricción es una decisión de diseño de DDD para garantizar que `SaleDetail` siempre tenga un contexto de producto válido. El mapeador respeta esta regla y actúa como el "ensamblador" que satisface las dependencias del constructor del dominio, manteniendo la capa de infraestructura como la única responsable de conocer los IDs y las claves foráneas.

En conclusión, este patrón de mapeo estático y explícito, aunque requiere más orquestación en el repositorio, produce un sistema más robusto, performante y totalmente compatible con las optimizaciones de compilación más avanzadas de .NET 10.
