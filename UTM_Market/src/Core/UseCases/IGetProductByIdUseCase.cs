using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for a use case that retrieves a single product by its ID.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the use case to find a product by its unique identifier.
    /// </summary>
    /// <param name="productId">The ID of the product to retrieve.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task resulting in the <see cref="Product"/> if found; otherwise, null.</returns>
    Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken = default);
}
