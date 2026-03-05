using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.Repositories;

/// <summary>
/// Contrato para la gestión de persistencia de productos en el dominio.
/// Diseñado para streaming de datos y compatibilidad con Native AOT.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos de dominio.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Recupera un producto por su código SKU.
    /// </summary>
    /// <param name="sku">Código único EAN-13.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);

    /// <summary>
    /// Realiza una búsqueda filtrada basada en criterios específicos.
    /// </summary>
    /// <param name="filter">Objeto con los criterios de filtrado.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos que coinciden con el filtro.</returns>
    IAsyncEnumerable<Product> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Objeto de dominio a persistir.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si la operación fue exitosa.</returns>
    Task<bool> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información de un producto existente.
    /// </summary>
    /// <param name="product">Objeto de dominio con los cambios.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si el producto fue actualizado.</returns>
    Task<bool> UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// </summary>
    /// <param name="id">ID del producto.</param>
    /// <param name="newQuantity">Nueva cantidad disponible.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>True si el stock fue actualizado.</returns>
    Task<bool> UpdateStockAsync(int id, int newQuantity, CancellationToken ct = default);

    /// <summary>
    /// Recupera productos cuyo stock es inferior o igual al umbral especificado.
    /// </summary>
    IAsyncEnumerable<Product> GetLowStockAsync(int threshold, CancellationToken ct = default);
}

/// <summary>
/// Objeto de criterios para el filtrado de productos.
/// Evita el uso de Expressions genéricas para garantizar compatibilidad con Trimming/AOT.
/// </summary>
/// <param name="Name">Filtro por nombre (búsqueda parcial).</param>
/// <param name="Brand">Filtro por marca exacta.</param>
/// <param name="MinPrice">Precio mínimo sugerido.</param>
/// <param name="MaxPrice">Precio máximo sugerido.</param>
public sealed record ProductFilter(
    string? Name = null, 
    string? Brand = null, 
    decimal? MinPrice = null, 
    decimal? MaxPrice = null);
