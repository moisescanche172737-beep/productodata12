using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that updates an existing product.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the use case to update an entire product.
    /// </summary>
    /// <param name="productToUpdate">The domain object with the updated values.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task representing the completion of the operation.</returns>
    Task ExecuteAsync(Product productToUpdate, CancellationToken cancellationToken = default);
}
