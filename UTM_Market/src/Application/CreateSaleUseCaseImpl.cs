using UTM_Market.Core.Entities;
using UTM_Market.Core.Repositories;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Application;

internal sealed class CreateSaleUseCaseImpl(ISaleRepository saleRepository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(CreateSaleInput input, CancellationToken cancellationToken = default)
    {
        if (input.Items.Count == 0)
        {
            throw new InvalidOperationException("Cannot create a sale with no items.");
        }

        // --- Lack of Atomicity Warning ---
        // This logic is NOT ATOMIC. If UpdateStockAsync succeeds but AddAsync fails,
        // the stock will be incorrect. This requires a Unit of Work pattern to fix.

        var sale = new Sale(0, $"SALE-{Guid.NewGuid().ToString().ToUpperInvariant()[..8]}");
        var productsToUpdateStock = new List<(int ProductId, int NewStock)>();

        foreach (var item in input.Items)
        {
            var product = await productRepository.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product with ID '{item.ProductId}' not found.");
            }
            if (product.Stock < item.Quantity)
            {
                throw new InvalidOperationException($"Not enough stock for product '{product.Name}'. Requested: {item.Quantity}, Available: {product.Stock}.");
            }
            
            sale.AddDetail(product, item.Quantity);
            productsToUpdateStock.Add((product.ProductID, product.Stock - item.Quantity));
        }

        // Persist the sale
        var createdSale = await saleRepository.AddAsync(sale, cancellationToken);

        // Update stock for all products
        foreach (var (productId, newStock) in productsToUpdateStock)
        {
            await productRepository.UpdateStockAsync(productId, newStock, cancellationToken);
        }

        return createdSale;
    }
}
