using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for retrieving a product by ID.
/// </summary>
public sealed class GetProductByIdUseCaseImpl(IProductRepository productRepository) : IGetProductByIdUseCase
{
    public async Task<Product?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) return null;
        return await productRepository.GetByIdAsync(id, ct);
    }
}
