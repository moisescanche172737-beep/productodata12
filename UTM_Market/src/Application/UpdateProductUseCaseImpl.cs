using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product productToUpdate, CancellationToken cancellationToken = default)
    {
        // Validation: Ensure product exists before updating
        var existingProduct = await productRepository.GetByIdAsync(productToUpdate.ProductID, cancellationToken);
        if (existingProduct is null)
        {
            throw new KeyNotFoundException($"Product with ID '{productToUpdate.ProductID}' not found.");
        }

        await productRepository.UpdateAsync(productToUpdate, cancellationToken);
    }
}
