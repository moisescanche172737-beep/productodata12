using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetAllSalesUseCaseImpl(ISaleRepository saleRepository) : IGetAllSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return saleRepository.GetAllAsync(cancellationToken);
    }
}
