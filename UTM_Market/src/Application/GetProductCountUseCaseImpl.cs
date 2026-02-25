using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetProductCountUseCaseImpl(IProductRepository productRepository) : IGetProductCountUseCase
{
    public Task<int> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return productRepository.CountAllAsync(cancellationToken);
    }
}
