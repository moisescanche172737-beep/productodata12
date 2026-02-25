# Manifiesto de Entidades de Dominio (DDD)

Este documento describe las entidades de dominio puras para el proyecto `UTM_Market`. Han sido diseñadas bajo los principios de Domain-Driven Design y Clean Architecture, utilizando C# 14 para un código conciso y eficiente, totalmente compatible con Native AOT de .NET 10.

## 1. Definición del `Enum` de Estatus de Venta

Se define una enumeración para controlar de forma segura y legible el estado de una transacción de venta.

**`src/Core/Entities/SaleStatus.cs`**
```csharp
namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents the status of a sale transaction.
/// </summary>
public enum SaleStatus
{
    /// <summary>
    /// The sale is currently being processed or is pending completion.
    /// </summary>
    Pending,

    /// <summary>
    /// The sale has been successfully completed and paid.
    /// </summary>
    Completed,

    /// <summary>
    /// The sale has been cancelled.
    /// </summary>
    Cancelled
}
```

## 2. Código Fuente de las Entidades

### Product.cs
La entidad `Product` encapsula las reglas de negocio para los productos del inventario, como la validación de precios y stock no negativos.

**`src/Core/Entities/Product.cs`**
```csharp
namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents a product in the market inventory.
/// Designed as a pure POCO for Clean Architecture, compatible with Native AOT.
/// </summary>
/// <param name="ProductID">The unique identifier for the product.</param>
public class Product(int ProductID)
{
    public int ProductID { get; } = ProductID;
    
    public required string Name { get; set; }
    
    public required string SKU { get; set; }
    
    public string? Brand { get; set; }

    public decimal Price
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Price), "Price cannot be negative.");
            field = value;
        }
    }

    public int Stock
    {
        get => field;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(Stock), "Stock cannot be negative.");
            field = value;
        }
    }
}
```

### SaleDetail.cs
Esta clase representa una línea de venta. Es clave que `UnitPrice` capture el precio del producto en el momento de la venta para mantener la integridad histórica de los datos.

**`src/Core/Entities/SaleDetail.cs`**
```csharp
namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents a single line item within a sale transaction.
/// It captures the product and price at the moment of the sale.
/// </summary>
/// <param name="Product">The product being sold.</param>
public class SaleDetail(Product Product)
{
    public Product Product { get; } = Product;
    
    /// <summary>
    /// The price of the product at the time of sale, preserved for historical accuracy.
    /// </summary>
    public decimal UnitPrice { get; } = Product.Price;
    
    public int Quantity { get; set; }

    /// <summary>
    /// Calculated total for this detail line (UnitPrice * Quantity).
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
```

### Sale.cs
`Sale` es la raíz de agregación que orquesta los detalles de la venta. Las propiedades calculadas (`TotalItems`, `TotalSale`) y el método `AddDetail` centralizan la lógica de negocio de la transacción.

**`src/Core/Entities/Sale.cs`**
```csharp
using System.Collections.ObjectModel;

namespace UTM_Market.Core.Entities;

/// <summary>
/// Represents the aggregate root for a sale transaction, containing all related details.
/// </summary>
/// <param name="SaleID">The unique identifier for the sale.</param>
/// <param name="Folio">A business-specific folio or invoice number.</param>
public class Sale(int SaleID, string Folio)
{
    public int SaleID { get; } = SaleID;

    public string Folio { get; set; } = Folio;
    
    public DateTime SaleDate { get; private set; } = DateTime.Now;
    
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    private readonly List<SaleDetail> _saleDetails = new();
    public IReadOnlyCollection<SaleDetail> SaleDetails => new ReadOnlyCollection<SaleDetail>(_saleDetails);

    /// <summary>
    /// Calculated property that sums the quantity of all items in the sale.
    /// </summary>
    public int TotalItems => _saleDetails.Sum(d => d.Quantity);

    /// <summary>
    /// Calculated property that sums the total price of all detail lines.
    /// </summary>
    public decimal TotalSale => _saleDetails.Sum(d => d.TotalDetail);

    /// <summary>
    /// Adds a product to the sale, creating a new SaleDetail line.
    /// </summary>
    /// <param name="product">The product to add.</param>
    /// <param name="quantity">The quantity of the product.</param>
    public void AddDetail(Product product, int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be positive.");
        }

        var detail = new SaleDetail(product)
        {
            Quantity = quantity
        };
        _saleDetails.Add(detail);
    }
}
```

## 3. Reducción de Boilerplate con la Palabra Clave `field`

La característica **`field`** de C# 14 fue fundamental para implementar las validaciones de negocio en la entidad `Product` de una manera limpia y eficiente.

- **Antes de `field`**: Para validar una propiedad, era necesario declarar un campo de respaldo privado explícito (ej. `private decimal _price;`) y luego hacer referencia a él en los descriptores de acceso `get` y `set`. Esto añadía código repetitivo y desorden visual.

- **Con `field`**: La palabra clave `field` proporciona acceso directo al campo de respaldo generado automáticamente por el compilador. Como se ve en las propiedades `Price` y `Stock` de `Product`, podemos aplicar la lógica de validación (`value < 0`) y asignar el valor a `field` directamente en el `set`. Esto elimina la necesidad de declarar campos privados, resultando en un código más conciso, más legible y menos propenso a errores, alineado perfectamente con los objetivos de una arquitectura limpia y moderna.
