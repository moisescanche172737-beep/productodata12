namespace UTM_Market.Core.UseCases;

/// <summary>
/// Represents a single item within a sale creation request.
/// </summary>
public record SaleItemInput(int ProductId, int Quantity);

/// <summary>
/// Defines the input data required for the create sale use case. This DTO
/// decouples the use case from the presentation layer and the full domain aggregate.
/// </summary>
public record CreateSaleInput(IReadOnlyList<SaleItemInput> Items)
{
    // Using C# 14 collection expressions for an empty list.
    public static readonly CreateSaleInput Empty = new([]);
}
