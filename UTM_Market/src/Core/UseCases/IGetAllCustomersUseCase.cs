using System.Collections.Generic;
using System.Threading;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

public interface IGetAllCustomersUseCase
{
    IAsyncEnumerable<Customer> ExecuteAsync(CancellationToken cancellationToken = default);
}
