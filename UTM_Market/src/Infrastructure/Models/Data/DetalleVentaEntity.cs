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
