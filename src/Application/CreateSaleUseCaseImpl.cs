using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for creating a new sale transaction.
/// </summary>
public sealed class CreateSaleUseCaseImpl(ISaleRepository saleRepository, IProductRepository productRepository) : ICreateSaleUseCase
{
    public async Task<Sale> ExecuteAsync(Sale sale, CancellationToken ct = default)
    {
        // Business Validation:
        // 1. Ensure at least one item.
        if (sale.Details.Count == 0)
        {
            throw new InvalidOperationException("A sale must contain at least one item.");
        }

        // 2. Validate product existence and stock availability.
        foreach (var detail in sale.Details)
        {
            var product = await productRepository.GetByIdAsync(detail.Product.ProductID, ct);
            if (product is null)
            {
                throw new KeyNotFoundException($"Product with ID {detail.Product.ProductID} no longer exists.");
            }

            if (product.Stock < detail.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for product '{product.Name}'. Available: {product.Stock}, Requested: {detail.Quantity}");
            }
        }

        // 3. Persist the sale.
        var createdSale = await saleRepository.AddAsync(sale, ct);

        // 4. Update stock for each product.
        foreach (var detail in sale.Details)
        {
            await productRepository.UpdateStockAsync(detail.Product.ProductID, detail.Product.Stock - detail.Quantity, ct);
        }

        return createdSale;
    }
}
