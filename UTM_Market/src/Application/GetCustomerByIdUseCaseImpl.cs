using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetCustomerByIdUseCaseImpl(ICustomerRepository customerRepository) : IGetCustomerByIdUseCase
{
    public Task<Customer?> ExecuteAsync(int customerId, CancellationToken cancellationToken = default)
    {
        return customerRepository.GetByIdAsync(customerId, cancellationToken);
    }
}
