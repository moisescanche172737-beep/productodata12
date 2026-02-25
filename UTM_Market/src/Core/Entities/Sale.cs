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
