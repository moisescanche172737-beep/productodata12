using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int productId, int newStock, CancellationToken cancellationToken = default)
    {
        // Validation
        if (newStock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newStock), "Stock cannot be negative.");
        }
        var existingProduct = await productRepository.GetByIdAsync(productId, cancellationToken);
        if (existingProduct is null)
        {
            throw new KeyNotFoundException($"Product with ID '{productId}' not found.");
        }

        await productRepository.UpdateStockAsync(productId, newStock, cancellationToken);
    }
}
