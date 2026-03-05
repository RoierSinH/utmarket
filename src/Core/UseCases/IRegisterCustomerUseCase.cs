using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.UseCases;

/// <summary>
/// Contrato para el caso de uso de registro de clientes.
/// </summary>
public interface IRegisterCustomerUseCase
{
    /// <summary>
    /// Ejecuta la lógica de registro con validaciones de negocio.
    /// </summary>
    Task<bool> ExecuteAsync(Customer customer, CancellationToken ct = default);
}
