using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provides static extension methods for mapping between Customer domain and data entities.
/// This approach is 100% static, avoiding reflection and ensuring Native AOT compatibility.
/// </summary>
public static class CustomerMapper
{
    /// <summary>
    /// Maps a CustomerEntity (persistence layer) to a Customer (domain layer) object.
    /// </summary>
    /// <param name="entity">The customer entity from the database.</param>
    /// <returns>A new Customer domain object.</returns>
    public static Customer ToDomain(this CustomerEntity entity)
    {
        return new Customer
        {
            CustomerId = entity.CustomerId,
            FullName = entity.FullName,
            Email = entity.Email,
            IsActive = entity.IsActive
        };
    }

    /// <summary>
    /// Maps a Customer (domain layer) to a CustomerEntity (persistence layer) object.
    /// </summary>
    /// <param name="domain">The customer domain object.</param>
    /// <returns>A new CustomerEntity for persistence.</returns>
    public static CustomerEntity ToEntity(this Customer domain)
    {
        return new CustomerEntity
        {
            CustomerId = domain.CustomerId,
            FullName = domain.FullName,
            Email = domain.Email,
            IsActive = domain.IsActive
        };
    }
}
