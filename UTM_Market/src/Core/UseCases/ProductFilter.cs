namespace UTM_Market.Core.UseCases;

/// <summary>
/// A data transfer object representing the criteria for filtering products.
/// This object is used by the application layer and passed to the core use cases.
/// </summary>
/// <param name="SKU">An optional SKU to filter by.</param>
/// <param name="Brand">An optional brand to filter by.</param>
public record ProductFilter(string? SKU, string? Brand);
