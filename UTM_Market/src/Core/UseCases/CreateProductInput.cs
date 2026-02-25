namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the input data required for the create product use case.
/// This prevents the use case from being coupled to the full Product domain object,
/// which may contain read-only properties like the ID.
/// </summary>
public record CreateProductInput(
    string Name,
    string SKU,
    decimal Price,
    int Stock,
    string? Brand = null);
