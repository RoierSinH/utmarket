using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementación concreta del registro de clientes.
/// </summary>
public sealed class RegisterCustomerUseCaseImpl(ICustomerRepository customerRepository) : IRegisterCustomerUseCase
{
    public async Task<bool> ExecuteAsync(Customer customer, CancellationToken ct = default)
    {
        // Regla de negocio: El email debe ser único a nivel global.
        var existing = await customerRepository.GetByEmailAsync(customer.Email, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException($"Customer with email '{customer.Email}' already exists.");
        }

        return await customerRepository.AddAsync(customer, ct);
    }
}
