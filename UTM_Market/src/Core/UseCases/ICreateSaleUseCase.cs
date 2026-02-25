using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that creates a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the use case to create and persist a new sale.
    /// </summary>
    /// <param name="input">The data for the new sale.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task that results in the newly created <see cref="Sale"/> aggregate.</returns>
    Task<Sale> ExecuteAsync(CreateSaleInput input, CancellationToken cancellationToken = default);
}
