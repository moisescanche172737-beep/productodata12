namespace UTM_Market.Core.UseCases;

/// <summary>
/// Represents the input data for updating an existing customer.
/// Properties are nullable as updates may be partial.
/// </summary>
public record UpdateCustomerInput
{
    public string? FullName { get; init; }
    public string? Email { get; init; }
    public bool? IsActive { get; init; }
}
