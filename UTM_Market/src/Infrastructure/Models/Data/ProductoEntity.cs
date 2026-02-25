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
