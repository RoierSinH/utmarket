using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;

namespace UtMarket.Core.Repositories;

/// <summary>
/// Contrato para la persistencia de clientes, compatible con Native AOT.
/// </summary>
public interface ICustomerRepository
{
    /// <summary>
    /// Registra un nuevo cliente en el sistema.
    /// </summary>
    Task<bool> AddAsync(Customer customer, CancellationToken ct = default);

    /// <summary>
    /// Recupera un cliente por su correo electrónico único.
    /// </summary>
    Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default);
}
