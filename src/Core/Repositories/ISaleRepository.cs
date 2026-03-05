using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.Repositories;

/// <summary>
/// Contrato de repositorio puro para la raíz del agregado Sale.
/// Diseñado para streaming de datos asíncronos y optimización Native AOT.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Recupera todas las ventas del sistema mediante un flujo de datos asíncrono.
    /// El consumidor puede procesar cada venta conforme llega, sin cargar la colección completa en memoria.
    /// </summary>
    /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
    /// <returns>Flujo asíncrono de objetos de dominio Sale.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca una venta por su identificador único de base de datos.
    /// </summary>
    /// <param name="id">Identificador interno de la venta.</param>
    /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
    /// <returns>El objeto de dominio Sale si existe; de lo contrario, null.</returns>
    Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Realiza una búsqueda avanzada de ventas basada en criterios de filtrado.
    /// </summary>
    /// <param name="filter">Objeto de criterios inmutable.</param>
    /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
    /// <returns>Flujo asíncrono de ventas que coinciden con los criterios.</returns>
    IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra una nueva transacción de venta en el sistema, incluyendo sus detalles de forma atómica.
    /// </summary>
    /// <param name="sale">Objeto de dominio Sale a persistir.</param>
    /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
    /// <returns>La instancia persistida de Sale con su SaleID y folios generados.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza el estado o la información de una venta existente.
    /// </summary>
    /// <param name="sale">Objeto de dominio Sale con los cambios.</param>
    /// <param name="cancellationToken">Token de cancelación cooperativa.</param>
    /// <returns>True si la actualización fue exitosa.</returns>
    Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default);
}
