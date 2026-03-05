using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for updating product stock.
/// </summary>
public sealed class UpdateProductStockUseCaseImpl(IProductRepository productRepository) : IUpdateProductStockUseCase
{
    public async Task<bool> ExecuteAsync(int id, int newQuantity, CancellationToken ct = default)
    {
        if (newQuantity < 0)
        {
            throw new ArgumentException("Stock quantity cannot be negative.", nameof(newQuantity));
        }

        // Validation: Ensure product exists.
        var existing = await productRepository.GetByIdAsync(id, ct);
        if (existing is null)
        {
            throw new KeyNotFoundException($"Product with ID {id} not found.");
        }

        return await productRepository.UpdateStockAsync(id, newQuantity, ct);
    }
}
