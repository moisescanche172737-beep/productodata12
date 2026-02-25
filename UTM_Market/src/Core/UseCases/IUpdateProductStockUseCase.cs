namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the specialized use case that updates only a product's stock level.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the use case to perform an atomic stock update.
    /// </summary>
    /// <param name="productId">The ID of the product to update.</param>
    /// <param name="newStock">The new stock quantity.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task representing the completion of the operation.</returns>
    Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default);
}
