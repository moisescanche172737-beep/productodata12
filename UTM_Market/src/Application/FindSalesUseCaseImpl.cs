using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class FindSalesUseCaseImpl(ISaleRepository saleRepository) : IFindSalesUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default)
    {
        return saleRepository.FindAsync(filter, cancellationToken);
    }
}
