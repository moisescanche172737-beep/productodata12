using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for a use case that finds products based on filter criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes the use case to find products matching the provided filter.
    /// </summary>
    /// <param name="filter">The criteria used to filter products.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>An asynchronous stream of matching <see cref="Product"/> domain objects.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default);
}
