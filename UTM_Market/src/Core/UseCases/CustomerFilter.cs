namespace UTM_Market.Core.UseCases;

/// <summary>
/// Represents the criteria for filtering customers.
/// </summary>
public record CustomerFilter
{
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public bool? IsActive { get; init; }
}
