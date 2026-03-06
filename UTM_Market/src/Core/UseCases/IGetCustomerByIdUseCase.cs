using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

public interface IGetCustomerByIdUseCase
{
    Task<Customer?> ExecuteAsync(int customerId, CancellationToken cancellationToken = default);
}
