using UTM_Market.Core.Entities;
using UTM_Market.Core.UseCases;

namespace UTM_Market.Core.Repositories;

/// <summary>
/// Defines the contract for repository operations related to the Customer entity.
/// This interface is part of the Core domain and must not have any infrastructure dependencies.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Retrieves a customer by their unique identifier.
    /// </summary>
    /// <param name="customerId">The unique ID of the customer.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the customer if found; otherwise, null.</returns>
    Task<Customer?> GetByIdAsync(int customerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a customer by their unique email address.
    /// </summary>
    /// <param name="email">The unique email of the customer.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the customer if found; otherwise, null.</returns>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all customers as an asynchronous stream. Ideal for processing large datasets without high memory usage.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An asynchronous stream of customers.</returns>
    IAsyncEnumerable<Customer> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds customers based on a set of filter criteria.
    /// </summary>
    /// <param name="filter">The criteria to filter customers by.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>An asynchronous stream of customers that match the filter criteria.</returns>
    IAsyncEnumerable<Customer> FindAsync(CustomerFilter filter, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Adds a new customer to the repository and returns the entity with its generated identity.
    /// </summary>
    /// <param name="customer">The customer domain object to add.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the newly created customer with its database-generated ID.</returns>
    Task<Customer> AddAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing customer in the repository.
    /// </summary>
    /// <param name="customer">The customer domain object with updated information.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Atomically updates the active status of a customer.
    /// </summary>
    /// <param name="customerId">The ID of the customer to update.</param>
    /// <param name="isActive">The new active status.</param>
    /// <param name="cancellationToken">A token to cancel the asynchronous operation.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task UpdateStatusAsync(int customerId, bool isActive, CancellationToken cancellationToken = default);
}
