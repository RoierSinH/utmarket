using System;
using System.Collections.Generic;
using System.Linq;
using UtMarket.Core.Entities;
using UtMarket.Infrastructure.Models.Data;

namespace UtMarket.Infrastructure.Mappers;

/// <summary>
/// Mapeador estático de alto rendimiento para transacciones de venta.
/// Optimizado para .NET 10 y Native AOT mediante métodos de extensión.
/// </summary>
public static class SaleMapper
{
    #region To Domain

    /// <summary>
    /// Convierte una entidad de persistencia a un objeto de dominio puro.
    /// </summary>
    /// <param name="entity">Entidad de encabezado de venta.</param>
    /// <param name="details">Opcional: Colección de detalles de la venta.</param>
    /// <param name="products">Diccionario de productos para resolver referencias de dominio en los detalles.</param>
    public static Sale ToDomain(
        this VentaEntity entity, 
        IEnumerable<DetalleVentaEntity>? details = null,
        IDictionary<int, Product>? products = null)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var domain = new Sale(entity.Folio)
        {
            SaleID = entity.VentaID,
            SaleDate = entity.FechaVenta,
            Status = (SaleStatus)entity.Estatus
        };

        if (details is not null && products is not null)
        {
            foreach (var detailEntity in details)
            {
                if (products.TryGetValue(detailEntity.ProductoID, out var product))
                {
                    domain.Details.Add(detailEntity.ToDomain(product));
                }
            }
        }

        return domain;
    }

    /// <summary>
    /// Convierte un detalle de persistencia a dominio.
    /// </summary>
    public static SaleDetail ToDomain(this DetalleVentaEntity entity, Product product)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(product);

        return new SaleDetail(product, entity.Cantidad)
        {
            DetalleID = entity.DetalleID,
            UnitPrice = entity.PrecioUnitario
        };
    }

    #endregion

    #region To Entity

    /// <summary>
    /// Convierte un objeto de dominio de venta a su representación de persistencia.
    /// </summary>
    public static VentaEntity ToEntity(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new VentaEntity(domain.SaleID, domain.Folio)
        {
            FechaVenta = domain.SaleDate,
            Estatus = (byte)domain.Status,
            TotalArticulos = domain.TotalItems,
            TotalVenta = domain.TotalSale
        };
    }

    /// <summary>
    /// Convierte un detalle de dominio a su representación de persistencia.
    /// </summary>
    /// <param name="domain">Detalle de dominio.</param>
    /// <param name="ventaID">Identificador de la venta padre.</param>
    public static DetalleVentaEntity ToEntity(this SaleDetail domain, int ventaID)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new DetalleVentaEntity(domain.DetalleID, ventaID, domain.Product.ProductID)
        {
            PrecioUnitario = domain.UnitPrice,
            Cantidad = domain.Quantity,
            TotalDetalle = domain.TotalDetail
        };
    }

    /// <summary>
    /// Convierte todos los detalles de una venta de dominio a una lista de entidades.
    /// </summary>
    public static IEnumerable<DetalleVentaEntity> ToEntities(this Sale domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        // Uso de yield return para eficiencia en el consumo de memoria
        foreach (var detail in domain.Details)
        {
            yield return detail.ToEntity(domain.SaleID);
        }
    }

    #endregion
}
