using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

public interface ICreateCustomerUseCase
{
    Task<Customer> ExecuteAsync(CreateCustomerInput input, CancellationToken cancellationToken = default);
}
