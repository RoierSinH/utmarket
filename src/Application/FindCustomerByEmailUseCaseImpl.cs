using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementación concreta de la búsqueda de clientes.
/// </summary>
public sealed class FindCustomerByEmailUseCaseImpl(ICustomerRepository customerRepository) : IFindCustomerByEmailUseCase
{
    public async Task<Customer?> ExecuteAsync(string email, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email)) return null;
        return await customerRepository.GetByEmailAsync(email, ct);
    }
}
