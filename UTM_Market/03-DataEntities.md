# Manifiesto de Entidades de Datos (Capa de Infraestructura)

Este documento define las clases de entidad de la capa de infraestructura, diseñadas para un mapeo directo y de alto rendimiento con la base de datos SQL Server. Estas entidades son compatibles con **Native AOT**, una característica clave de .NET 10 para aplicaciones de consola de inicio rápido y bajo consumo de memoria.

## 1. Código Fuente de las Entidades de Datos

Las siguientes clases son POCOs (Plain Old CLR Objects) puros, definidos como `partial` para permitir la extensibilidad y utilizando características de C# 14 como *Primary Constructors* y la palabra clave `field` para implementar validaciones de negocio directamente desde el esquema de la base de datos.

### ProductoEntity.cs
Mapea 1:1 con la tabla `Producto`.

```csharp
namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Represents the 'Producto' table in the database.
/// This is a pure data model for AOT-compatible persistence.
/// </summary>
/// <param name="ProductoID">The primary key.</param>
public partial class ProductoEntity(int ProductoID)
{
    public int ProductoID { get; } = ProductoID;
    public required string Nombre { get; set; }
    public required string SKU { get; set; }
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set
        {
            // Mirrors CHECK [Precio] >= 0
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Precio), "Precio cannot be negative.");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            // Mirrors CHECK [Stock] >= 0
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Stock), "Stock cannot be negative.");
            field = value;
        }
    }
}
```

### VentaEntity.cs
Mapea 1:1 con la tabla `Venta`.

```csharp
namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Represents the 'Venta' table in the database.
/// This is a pure data model for AOT-compatible persistence.
/// </summary>
/// <param name="VentaID">The primary key.</param>
public partial class VentaEntity(int VentaID)
{
    public int VentaID { get; } = VentaID;
    public required string Folio { get; set; }
    public DateTime FechaVenta { get; set; }
    public int TotalArticulos { get; set; }

    public decimal TotalVenta
    {
        get => field;
        set
        {
            // Mirrors CHECK [TotalVenta] >= 0
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(TotalVenta), "TotalVenta cannot be negative.");
            field = value;
        }
    }
    
    /// <summary>
    /// Represents the sale status. 1=Pending, 2=Completed, 3=Cancelled.
    /// </summary>
    public byte Estatus
    {
        get => field;
        set
        {
            // Mirrors CHECK [Estatus] IN (1, 2, 3)
            if (value < 1 || value > 3)
                throw new ArgumentOutOfRangeException(nameof(Estatus), "Estatus must be between 1 and 3.");
            field = value;
        }
    }
}
```

### DetalleVentaEntity.cs
Mapea 1:1 con la tabla `DetalleVenta`.

```csharp
namespace UTM_Market.Infrastructure.Models.Data;

/// <summary>
/// Represents the 'DetalleVenta' table in the database.
/// This is a pure data model for AOT-compatible persistence.
/// </summary>
/// <param name="DetalleID">The primary key.</param>
public partial class DetalleVentaEntity(int DetalleID)
{
    public int DetalleID { get; } = DetalleID;
    public int VentaID { get; set; }
    public int ProductoID { get; set; }

    public decimal PrecioUnitario
    {
        get => field;
        set
        {
            // Mirrors CHECK [PrecioUnitario] >= 0
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(PrecioUnitario), "PrecioUnitario cannot be negative.");
            field = value;
        }
    }

    public int Cantidad
    {
        get => field;
        set
        {
            // Mirrors CHECK [Cantidad] > 0
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Cantidad), "Cantidad must be greater than 0.");
            field = value;
        }
    }

    public decimal TotalDetalle { get; set; }
}
```

## 2. Nota Técnica: Mapeo Manual vs. ORMs Dinámicos para Native AOT en .NET 10

En el contexto de .NET 10 y la compilación **Native AOT (Ahead-of-Time)**, la elección del método de acceso a datos es crítica para el rendimiento y el tamaño del ejecutable final.

- **ORMs Dinámicos (Ej. Entity Framework Core, Dapper estándar):** Estos frameworks dependen en gran medida de la **reflexión** en tiempo de ejecución. Analizan dinámicamente las clases de entidad, los nombres de las propiedades y los atributos para generar consultas SQL y mapear los resultados a objetos. Si bien esto ofrece una gran flexibilidad y reduce el código manual, es problemático para AOT. El compilador AOT necesita conocer todo el código en el momento de la compilación para poder "recortar" (trim) el framework de .NET y las librerías, eliminando todo lo que no se usa. La naturaleza dinámica de la reflexión impide que el recortador determine qué partes del código son necesarias, forzando la inclusión de mucho código innecesario y, en muchos casos, rompiendo la aplicación porque el código que el ORM necesita fue eliminado.

- **Mapeo Manual (ADO.NET + `SqlDataReader`):** Este enfoque, aunque más verboso, es significativamente superior para escenarios AOT. Al escribir explícitamente el código que lee cada columna del `SqlDataReader` y la asigna a una propiedad de la entidad (ej. `producto.Nombre = reader.GetString(1);`), eliminamos por completo la necesidad de reflexión.
  - **Ventajas para AOT:**
    1.  **Análisis Estático Completo:** El compilador AOT ve exactamente qué métodos y propiedades se utilizan, permitiendo un *trimming* extremadamente agresivo y seguro.
    2.  **Rendimiento Máximo:** Se evita la sobrecarga computacional de la reflexión en tiempo de ejecución. El código de mapeo se compila directamente a instrucciones de máquina optimizadas.
    3.  **Binarios Mínimos:** Al eliminar la dependencia de las complejas bibliotecas de reflexión de los ORMs, el tamaño del ejecutable final se reduce drásticamente.

En resumen, para una aplicación de consola en .NET 10 donde el rendimiento de inicio, el bajo consumo de memoria y un binario único y ligero son primordiales, el **mapeo manual es la arquitectura de persistencia definitiva y recomendada**.
