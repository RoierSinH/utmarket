using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for updating an existing product.
/// </summary>
public sealed class UpdateProductUseCaseImpl(IProductRepository productRepository) : IUpdateProductUseCase
{
    public async Task<bool> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        // Validation: Ensure product exists.
        var existing = await productRepository.GetByIdAsync(product.ProductID, ct);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Product with ID {product.ProductID} not found.");
        }

        return await productRepository.UpdateAsync(product, ct);
    }
}
