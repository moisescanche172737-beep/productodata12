# Manifiesto del Mapeador de Productos (Clean Architecture)

Este documento detalla la implementación de `ProductMapper`, un componente crítico en nuestra Arquitectura Limpia que actúa como el puente entre la capa de Dominio y la capa de Infraestructura. El diseño está optimizado para **.NET 10 Native AOT** y utiliza características de **C# 14** para máxima eficiencia y legibilidad.

## 1. Árbol de Directorios Actualizado

La introducción de la capa de mapeo resulta en la siguiente estructura dentro de `src/`:

```
src/
├── Core/
│   └── Entities/
│       ├── Product.cs
│       ├── Sale.cs
│       ├── SaleDetail.cs
│       └── SaleStatus.cs
└── Infrastructure/
    ├── Mappers/
    │   └── ProductMapper.cs
    └── Models/
        └── Data/
            ├── DetalleVentaEntity.cs
            ├── ProductoEntity.cs
            └── VentaEntity.cs
```

## 2. Código Fuente de `ProductMapper.cs`

El mapeador se implementa como una clase estática con métodos de extensión. Este patrón es ideal para la compilación AOT, ya que no introduce sobrecarga de instanciación ni depende de la inyección de dependencias para una simple lógica de transformación.

```csharp
using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provides AOT-compatible, high-performance extension methods for mapping between
/// Product domain objects and Product data entities.
/// This static class avoids reflection and dynamic code generation.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforms a <see cref="ProductoEntity"/> from the data layer into a <see cref="Product"/> domain object.
    /// </summary>
    /// <param name="entity">The data entity to convert.</param>
    /// <returns>A new instance of the <see cref="Product"/> domain object.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the entity is null.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(entity.ProductoID)
        {
            Name = entity.Nombre, // Resuelve discrepancia de nombres
            SKU = entity.SKU,
            Brand = entity.Marca, // Resuelve discrepancia de nombres
            Price = entity.Precio, // Mantiene fidelidad de decimal
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforms a <see cref="Product"/> domain object into a <see cref="ProductoEntity"/> for persistence.
    /// </summary>
    /// <param name="domainObject">The domain object to convert.</param>
    /// <returns>A new instance of the <see cref="ProductoEntity"/> for the data layer.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the domain object is null.</exception>
    public static ProductoEntity ToEntity(this Product domainObject)
    {
        ArgumentNullException.ThrowIfNull(domainObject);

        return new ProductoEntity(domainObject.ProductID)
        {
            Nombre = domainObject.Name,
            SKU = domainObject.SKU,
            Marca = domainObject.Brand,
            Precio = domainObject.Price,
            Stock = domainObject.Stock
        };
    }
}
```

## 3. Ejemplo de Uso en un Repositorio (Snippet)

Dentro de un repositorio, el mapeador se usaría de forma fluida y legible para desacoplar la lógica de acceso a datos del modelo de dominio.

```csharp
// --- Fragmento de un hipotético ProductRepository.cs ---

// using static UTM_Market.Infrastructure.Mappers.ProductMapper; // Importación estática para mayor fluidez

public async Task<Product?> GetByIdAsync(int id)
{
    await using var connection = new SqlConnection(_connectionString);
    
    // Lógica para ejecutar una consulta y obtener 'productoEntity'
    var productoEntity = await connection.QuerySingleOrDefaultAsync<ProductoEntity>(
        "SELECT * FROM Producto WHERE ProductoID = @id", new { id });

    // Se convierte la entidad de datos al objeto de dominio ANTES de devolverlo
    return productoEntity?.ToDomain(); 
}

public async Task AddAsync(Product product)
{
    // El objeto de dominio se convierte a entidad de datos ANTES de persistirlo
    var entity = product.ToEntity();
    
    await using var connection = new SqlConnection(_connectionString);
    
    // Lógica para insertar 'entity' en la base de datos
    await connection.ExecuteAsync(
        "INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) VALUES (@Nombre, @SKU, @Marca, @Precio, @Stock)", 
        entity);
}
```

## 4. Justificación del Uso de Métodos de Extensión Estáticos en C#

La elección de métodos de extensión estáticos (a los que se hace referencia conceptualmente como "bloques de extensión" en el prompt) sobre otros patrones (como servicios inyectados) es una decisión de diseño deliberada para el proyecto **UTM_Market**, especialmente en el contexto de .NET 10 y AOT.

1.  **Rendimiento y Cero Sobrecarga (Zero-Overhead):**
    Los métodos de extensión estáticos se resuelven en tiempo de compilación. Una llamada a `entity.ToDomain()` es sintácticamente idéntica a `ProductMapper.ToDomain(entity)`. No hay ninguna sobrecarga en tiempo de ejecución: no se necesita crear una instancia de un servicio de mapeo, ni hay una búsqueda en un contenedor de inyección de dependencias. Para una operación de alta frecuencia como el mapeo de datos, eliminar esta micro-latencia es crucial para el máximo rendimiento.

2.  **Compatibilidad Total con Native AOT:**
    Este es el beneficio más importante. Al ser un método estático y explícito, el compilador AOT puede "ver" exactamente qué código se está utilizando. No hay magia, no hay reflexión, no hay generación de código dinámico. Esto permite que el proceso de *trimming* (recorte) de .NET sea extremadamente efectivo, eliminando todo el código no utilizado y produciendo un binario final más pequeño y rápido.

3.  **Legibilidad y API Fluida (Fluent API):**
    El código se vuelve más legible y expresivo. En lugar de `var product = _mapper.Map(entity);`, el código `var product = entity.ToDomain();` se lee casi como lenguaje natural, como si la capacidad de convertirse en un objeto de dominio fuera una característica intrínseca de la propia entidad de datos.

4.  **Cohesión y Desacoplamiento (High Cohesion, Low Coupling):**
    Toda la lógica de mapeo para un tipo específico está contenida en una única clase estática cohesiva (`ProductMapper`). Esta clase depende de las entidades del dominio y de la infraestructura, pero las entidades en sí mismas no dependen del mapeador, manteniendo el principio de dependencia en la dirección correcta (hacia el núcleo del dominio).

En resumen, los métodos de extensión estáticos en C# 14 nos proporcionan una herramienta que es, al mismo tiempo, la más performante, la más compatible con la compilación moderna y una de las más limpias desde el punto de vista de la arquitectura del software.
