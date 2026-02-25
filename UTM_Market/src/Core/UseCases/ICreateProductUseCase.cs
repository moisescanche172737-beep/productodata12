namespace UTM_Market.Core.UseCases;

/// <summary>
/// Defines the contract for the use case that creates a new product.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the use case to create and persist a new product.
    /// </summary>
    /// <param name="input">The data for the new product.</param>
    /// <param name="cancellationToken">A token to manage cancellation.</param>
    /// <returns>A task representing the completion of the operation.</returns>
    Task ExecuteAsync(CreateProductInput input, CancellationToken cancellationToken = default);
}
