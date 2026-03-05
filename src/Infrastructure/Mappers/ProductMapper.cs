using UtMarket.Core.Entities;
using UtMarket.Infrastructure.Models.Data;

namespace UtMarket.Infrastructure.Mappers;

/// <summary>
/// Proporciona métodos de mapeo estáticos y eficientes para la entidad Producto.
/// Implementado mediante bloques de extensión de C# 14 para máxima compatibilidad con Native AOT.
/// </summary>
public static class ProductMapper
{
    /// <summary>
    /// Transforma una entidad de persistencia (ProductoEntity) al modelo de negocio (Product).
    /// </summary>
    /// <param name="entity">Entidad de base de datos proveniente de la infraestructura.</param>
    /// <returns>Objeto de dominio puro con lógica de negocio encapsulada.</returns>
    /// <exception cref="ArgumentNullException">Se lanza si la entidad es nula.</exception>
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        // Mapeo manual sin reflexión para optimizar Trimming y rendimiento AOT.
        // Traducción de términos: ProductoID -> ProductID, Nombre -> Name, Marca -> Brand, Precio -> Price.
        return new Product(entity.ProductoID, entity.Nombre, entity.SKU)
        {
            Brand = entity.Marca,
            Price = entity.Precio,
            Stock = entity.Stock
        };
    }

    /// <summary>
    /// Transforma un objeto de dominio (Product) a su representación de persistencia (ProductoEntity).
    /// </summary>
    /// <param name="domain">Objeto de negocio puro.</param>
    /// <returns>Entidad de datos lista para ser procesada por el motor de base de datos.</returns>
    /// <exception cref="ArgumentNullException">Se lanza si el objeto de dominio es nulo.</exception>
    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Mapeo manual estático.
        return new ProductoEntity(domain.ProductID, domain.SKU)
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
