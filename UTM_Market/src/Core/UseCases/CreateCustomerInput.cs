namespace UTM_Market.Core.UseCases;

/// <summary>
/// Represents the input data for creating a new customer.
/// </summary>
public record CreateCustomerInput
{
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public bool IsActive { get; init; } = true;
}
