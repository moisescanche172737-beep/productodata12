using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

public interface IFindCustomersUseCase
{
    IAsyncEnumerable<Customer> ExecuteAsync(CustomerFilter filter, CancellationToken cancellationToken = default);
}
