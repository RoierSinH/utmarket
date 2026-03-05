using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de búsqueda de clientes por email.
/// </summary>
public interface IFindCustomerByEmailUseCase
{
    /// <summary>
    /// Ejecuta la búsqueda de un cliente.
    /// </summary>
    Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default);
}
