using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class GetAllCustomersUseCaseImpl(ICustomerRepository customerRepository) : IGetAllCustomersUseCase
{
    public IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        return customerRepository.GetAllAsync(cancellationToken);
    }
}
