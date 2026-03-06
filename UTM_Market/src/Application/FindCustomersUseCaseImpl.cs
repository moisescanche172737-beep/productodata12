using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class FindCustomersUseCaseImpl(ICustomerRepository customerRepository) : IFindCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CustomerFilter filter, CancellationToken cancellationToken = default)
    {
        return customerRepository.FindAsync(filter, cancellationToken);
    }
}
