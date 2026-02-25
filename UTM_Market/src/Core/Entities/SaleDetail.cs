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
