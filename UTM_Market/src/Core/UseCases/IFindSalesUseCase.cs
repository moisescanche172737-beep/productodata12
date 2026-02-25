using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that finds sales based on filter criteria.
/// </summary>
public interface IFindSalesUseCase
{
    /// <summary>
    /// Executes the use case to find sales matching the provided filter.
    /// </summary>
    /// <param name="filter">The criteria used to filter sales.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>An asynchronous stream of matching <see cref="Sale"/> domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
