namespace Core.Repositories;

using System.Threading;
using System.Threading.Tasks;
using Core.Entities;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken);
    Task<Customer?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}