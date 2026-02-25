using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that fetches all sales.
/// </summary>
public interface IGetAllSalesUseCase
{
    /// <summary>
    /// Executes the use case to retrieve all sales.
    /// </summary>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>An asynchronous stream of <see cref="Sale"/> domain objects.</returns>
    IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default);
}
