using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the specialized use case that updates only a sale's status.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the use case to perform an atomic status update.
    /// </summary>
    /// <param name="saleId">The ID of the sale to update.</param>
    /// <param name="newStatus">The new status for the sale.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task representing the completion of the operation.</returns>
    Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default);
}
