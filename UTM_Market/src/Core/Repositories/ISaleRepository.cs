using UTM_Market.Core.Entities;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for a repository that manages <see cref="Sale"/> aggregate roots.
/// This interface is designed for high-performance scenarios and Native AOT compatibility.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves a single sale by its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the sale.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="Sale"/> if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all sales as an asynchronous stream.
    /// This method is designed to be memory-efficient, processing sales one by one without loading the entire collection into memory.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An asynchronous stream of <see cref="Sale"/> objects.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Finds sales that match the specified filter criteria.
    /// </summary>
    /// <param name="filter">The criteria to apply to the search.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An asynchronous stream of <see cref="Sale"/> objects that match the filter.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new sale to the persistence store.
    /// </summary>
    /// <param name="sale">The <see cref="Sale"/> object to add. It should not have a generated ID yet.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the persisted <see cref="Sale"/> with its new identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing sale in the persistence store.
    /// This operation should update the entire aggregate.
    /// </summary>
    /// <param name="sale">The <see cref="Sale"/> object to update.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
