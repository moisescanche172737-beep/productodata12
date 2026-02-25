using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository saleRepository) : IUpdateSaleStatusUseCase
{
    public async Task ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default)
    {
        // --- Inefficiency Warning ---
        // This performs a full read-modify-write cycle for a single field update.
        // A specialized repository method would be far more efficient.

        var sale = await saleRepository.GetByIdAsync(saleId, cancellationToken);
        if (sale is null)
        {
            throw new KeyNotFoundException($"Sale with ID '{saleId}' not found.");
        }

        sale.Status = newStatus;

        await saleRepository.UpdateAsync(sale, cancellationToken);
    }
}
