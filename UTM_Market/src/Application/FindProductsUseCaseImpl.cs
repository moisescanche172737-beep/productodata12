using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class FindProductsUseCaseImpl(IProductRepository productRepository) : IFindProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken cancellationToken = default)
    {
        // This is a simple pass-through. In a real app, you might add logging, caching, etc.
        // Note the mismatch from my architectural suggestion: the repository takes primitives.
        // This implementation adapts the DTO to the current repository signature.
        return productRepository.FindAsync(filter.SKU, filter.Brand, cancellationToken);
    }
}
