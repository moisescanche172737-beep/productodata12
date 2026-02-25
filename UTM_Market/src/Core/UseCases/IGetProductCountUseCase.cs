namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for a use case that retrieves the total count of products.
/// </summary>
public interface IGetProductCountUseCase
{
    /// <summary>
    /// Executes the use case to get the total number of products.
    /// </summary>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task resulting in the total count of products.</returns>
    Task<int> ExecuteAsync(CancellationToken cancellationToken = default);
}
