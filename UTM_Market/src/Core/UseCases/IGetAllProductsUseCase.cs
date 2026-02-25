using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for a use case that retrieves all products.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the use case to retrieve all products.
    /// </summary>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>An asynchronous stream of <see cref="Product"/> domain objects.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken cancellationToken = default);
}
