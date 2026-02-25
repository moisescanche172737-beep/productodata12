using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that fetches a single sale by its ID.
/// </summary>
public interface IGetSaleByIdUseCase
{
    /// <summary>
    /// Executes the use case to find a sale by its unique identifier.
    /// </summary>
    /// <param name="saleId">The ID of the sale to retrieve.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task resulting in the <see cref="Sale"/> if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default);
}
