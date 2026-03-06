using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class UpdateCustomerStatusUseCaseImpl(ICustomerRepository customerRepository) : IUpdateCustomerStatusUseCase
{
    public Task ExecuteAsync(int customerId, bool isActive, CancellationToken cancellationToken = default)
    {
        // Add validation? e.g., check if customer exists first. For now, direct call.
        return customerRepository.UpdateStatusAsync(customerId, isActive, cancellationToken);
    }
}
