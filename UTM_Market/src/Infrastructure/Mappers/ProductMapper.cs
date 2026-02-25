using UTM_Market.Core.Entities;
using UTM_Market.Infrastructure.Models.Data;

namespace UTM_Market.Infrastructure.Mappers;

/// <summary>
/// Provides AOT-compatible, high-performance extension methods for mapping between
/// Product domain objects and Product data entities.
/// This static class avoids reflection and dynamic code generation.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforms a <see cref="ProductoEntity"/> from the data layer into a <see cref="Product"/> domain object.
    /// </summary>
    /// <param name="entity">The data entity to convert.</param>
    /// <returns>A new instance of the <see cref="Product"/> domain object.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the entity is null.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(entity.ProductoID)
        {
            Name = entity.Nombre,
            SKU = entity.SKU,
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforms a <see cref="Product"/> domain object into a <see cref="ProductoEntity"/> for persistence.
    /// </summary>
    /// <param name="domainObject">The domain object to convert.</param>
    /// <returns>A new instance of the <see cref="ProductoEntity"/> for the data layer.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the domain object is null.</exception>
    public static ProductoEntity ToEntity(this Product domainObject)
    {
        ArgumentNullException.ThrowIfNull(domainObject);

        return new ProductoEntity(domainObject.ProductID)
        {
            Nombre = domainObject.Name,
            SKU = domainObject.SKU,
            Marca = domainObject.Brand,
            Precio = domainObject.Price,
            Stock = domainObject.Stock
        };
    }
}
