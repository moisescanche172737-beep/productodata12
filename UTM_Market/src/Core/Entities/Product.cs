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
