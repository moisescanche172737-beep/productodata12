# Manifiesto del Contrato de Repositorio de Productos

Este documento define la interfaz `IProductRepository`, el contrato que reside en la capa `Core` de nuestra Arquitectura Limpia. Esta abstracción desacopla completamente la lógica de negocio de los detalles de persistencia, estableciendo un límite claro y AOT-compatible para las operaciones de datos de productos.

## 1. Estructura de Namespaces Recomendada

La introducción de la capa de repositorios en el `Core` sigue una estructura lógica que separa las entidades de sus contratos de acceso a datos.

```
src/
└── Core/
    ├── Entities/
    │   ├── Product.cs
    │   ├── Sale.cs
    │   └── ...
    └── Repositories/
        └── IProductRepository.cs
```
- **`UTM_Market.Core.Entities`**: Contiene los objetos de negocio puros (Agregados, Entidades, Objetos de Valor).
- **`UTM_Market.Core.Repositories`**: Contiene las interfaces que definen cómo el dominio interactúa con el mundo exterior para la persistencia de datos.

## 2. Código Fuente de `IProductRepository.cs`

La interfaz está diseñada para ser moderna, eficiente y resiliente, utilizando características clave de .NET 10 y C# 14.

```csharp
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for a repository that manages Product data.
/// This interface is part of the Core domain and is completely persistence-ignorant.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves a single product by its unique identifier.
    /// </summary>
    /// <param name="productId">The unique identifier of the product.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the
    /// <see cref="Product"/> if found; otherwise, null.
    /// </returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all products, streaming them asynchronously.
    /// This method is optimized for low memory usage when dealing with large datasets.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An asynchronous stream of <see cref="Product"/> objects.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds products based on optional filter criteria.
    /// </summary>
    /// <param name="skuFilter">An optional SKU to filter by.</param>
    /// <param name="brandFilter">An optional brand to filter by.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An asynchronous stream of matching <see cref="Product"/> objects.</returns>
    IAsyncEnumerable<Product> FindAsync(string? skuFilter, string? brandFilter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new product to the persistence layer.
    /// </summary>
    /// <param name="product">The <see cref="Product"/> domain object to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product in the persistence layer.
    /// </summary>
    /// <param name="product">The <see cref="Product"/> domain object to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs a partial, atomic update on a product's stock level.
    /// This is more efficient than retrieving the entire object, modifying it, and saving it back.
    /// </summary>
    /// <param name="productId">The ID of the product to update.</param>
    /// <param name="newStock">The new stock quantity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
```

## 3. Definición del Objeto de Criterios `ProductFilter`

Para el método `FindAsync`, se definió el uso de parámetros opcionales por simplicidad. Sin embargo, si los criterios de búsqueda se volvieran más complejos, el enfoque recomendado y AOT-compatible sería un **record inmutable**, como se muestra a continuación. Este enfoque evita los `Expression Trees` que dependen de la reflexión.

```csharp
/// <summary>
/// Represents a set of criteria for filtering products.
/// Using a record provides immutability and value-based equality for caching or logging.
/// </summary>
public record ProductFilter
{
    public string? NameContains { get; init; }
    public string? Sku { get; init; }
    public string? Brand { get; init; }
    public decimal? MinimumPrice { get; init; }
    public bool? InStock { get; init; }
}
```

## 4. Explicación Técnica: `IAsyncEnumerable<T>` en Aplicaciones de Consola .NET 10

La elección de `IAsyncEnumerable<T>` en lugar del tradicional `Task<IEnumerable<T>>` para los métodos que devuelven colecciones (`GetAllAsync`, `FindAsync`) es una decisión de arquitectura crucial para aplicaciones de consola modernas, especialmente en .NET 10.

1.  **Streaming de Datos y Bajo Consumo de Memoria:**
    -   **`Task<IEnumerable<T>>` (Enfoque tradicional):** El método debe leer **todos** los registros de la base de datos, materializarlos en una colección en memoria (como `List<T>`) y solo entonces devolver la colección completa envuelta en una `Task`. Si la tabla de productos tiene 1 millón de registros, la aplicación intentará cargar 1 millón de objetos `Product` en la RAM antes de que el código cliente pueda procesar el primer elemento. Esto es ineficiente y puede provocar errores `OutOfMemoryException`.
    -   **`IAsyncEnumerable<T>` (Enfoque de streaming):** Este enfoque permite la "extracción" (`pull`) de datos de forma asíncrona. El repositorio puede leer un registro de la base de datos, mapearlo a un objeto `Product` y "entregarlo" (`yield return`) al código cliente. El cliente lo procesa, y solo entonces el repositorio extrae el siguiente registro. El consumo de memoria se mantiene bajo y constante, independientemente de si hay 100 o 10 millones de productos, ya que solo un pequeño búfer de registros reside en memoria en un momento dado.

2.  **Responsividad y Composición:**
    En una aplicación de consola, el usuario puede querer ver el progreso o los resultados a medida que se procesan. Con `IAsyncEnumerable<T>`, se puede usar un bucle `await foreach` para procesar cada producto tan pronto como esté disponible, permitiendo una experiencia de usuario más interactiva.

    ```csharp
    // El cliente puede empezar a procesar productos inmediatamente
    await foreach (var product in productRepository.GetAllAsync(cancellationToken))
    {
        Console.WriteLine($"Procesando producto: {product.Name}");
        // ... realizar alguna acción
    }
    ```

3.  **Cancelación Eficiente:**
    Si se solicita una cancelación a través del `CancellationToken` mientras se recorre el `IAsyncEnumerable<T>`, la operación puede detenerse a mitad de camino. La conexión a la base de datos se puede cerrar y los recursos se liberan, evitando el procesamiento innecesario del resto de la colección, lo que ahorra tiempo y recursos de la base de datos.

En resumen, para una aplicación CLI de alto rendimiento en **UTM_Market**, `IAsyncEnumerable<T>` es la herramienta superior que transforma las operaciones de datos de procesos monolíticos y de alto consumo de memoria a flujos de datos eficientes, responsivos y resilientes.
