using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for creating a new product.
/// </summary>
public sealed class CreateProductUseCaseImpl(IProductRepository productRepository) : ICreateProductUseCase
{
    public async Task<bool> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        // Validation: Ensure SKU is not already in use.
        var existing = await productRepository.GetBySkuAsync(product.SKU, ct);
        if (existing is not null)
        {
            throw new InvalidOperationException($"Product with SKU '{product.SKU}' already exists.");
        }

        return await productRepository.AddAsync(product, ct);
    }
}
