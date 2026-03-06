using System.Threading;
using System.Threading.Tasks;

namespace UTM_Market.Core.UseCases;

public interface IUpdateCustomerUseCase
{
    Task ExecuteAsync(int customerId, UpdateCustomerInput input, CancellationToken cancellationToken = default);
}
