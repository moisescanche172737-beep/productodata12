using System.Threading;
using System.Threading.Tasks;

namespace UTM_Market.Core.UseCases;

public interface IUpdateCustomerStatusUseCase
{
    Task ExecuteAsync(int customerId, bool isActive, CancellationToken cancellationToken = default);
}
