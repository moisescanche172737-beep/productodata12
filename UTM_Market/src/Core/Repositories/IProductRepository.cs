using UTM_Market.Core.Entities;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for a repository that manages Product data.
/// This interface is part of the Core domain and is completely persistence-ignorant.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Retrieves a single product by its unique identifier.
    /// </summary>
    /// <param name="productId">The unique identifier of the product.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    /// A task that represents the asynchronous operation. The task result contains the
    /// <see cref="Product"/> if found; otherwise, null.
    /// </returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all products, streaming them asynchronously.
    /// This method is optimized for low memory usage when dealing with large datasets.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An asynchronous stream of <see cref="Product"/> objects.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds products based on optional filter criteria.
    /// </summary>
    /// <param name="skuFilter">An optional SKU to filter by.</param>
    /// <param name="brandFilter">An optional brand to filter by.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An asynchronous stream of matching <see cref="Product"/> objects.</returns>
    IAsyncEnumerable<Product> FindAsync(string? skuFilter, string? brandFilter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new product to the persistence layer.
    /// </summary>
    /// <param name="product">The <see cref="Product"/> domain object to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task AddAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product in the persistence layer.
    /// </summary>
    /// <param name="product">The <see cref="Product"/> domain object to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs a partial, atomic update on a product's stock level.
    /// This is more efficient than retrieving the entire object, modifying it, and saving it back.
    /// </summary>
    /// <param name="productId">The ID of the product to update.</param>
    /// <param name="newStock">The new stock quantity.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateStockAsync(int productId, int newStock, CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts the total number of products in the persistence layer.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task that results in the total count of products.</returns>
    Task<int> CountAllAsync(CancellationToken cancellationToken = default);
}
