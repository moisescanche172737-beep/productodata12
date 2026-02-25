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
