using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int productId, CancellationToken cancellationToken = default)
    {
        return productRepository.GetByIdAsync(productId, cancellationToken);
    }
}
