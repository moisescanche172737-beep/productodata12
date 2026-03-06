using System.Threading;
using System.Threading.Tasks;
using UTM_Market.Core.Entities;

namespace UTM_Market.Core.UseCases;

public interface IGetCustomerByEmailUseCase
{
    Task<Customer?> ExecuteAsync(string email, CancellationToken cancellationToken = default);
}
