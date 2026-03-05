using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for updating a sale status.
/// </summary>
public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository saleRepository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int id, SaleStatus newStatus, CancellationToken ct = default)
    {
        // Validation: Ensure sale exists.
        var sale = await saleRepository.GetByIdAsync(id, ct);
        if (sale is null)
        {
            throw new KeyNotFoundException($"Sale with ID {id} not found.");
        }

        // Business Rule: If already cancelled or completed, maybe transition is not allowed?
        // For now, just update.
        sale.Status = newStatus;

        return await saleRepository.UpdateAsync(sale, ct);
    }
}
