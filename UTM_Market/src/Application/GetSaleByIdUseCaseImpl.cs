using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetSaleByIdUseCaseImpl(ISaleRepository saleRepository) : IGetSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default)
    {
        return saleRepository.GetByIdAsync(saleId, cancellationToken);
    }
}
