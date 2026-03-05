using System;
using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementación del caso de uso de alertas de bajo inventario.
/// </summary>
public sealed class LowStockAlertUseCaseImpl(IProductRepository productRepository) : ILowStockAlertUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken ct = default)
    {
        if (threshold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "The stock threshold cannot be negative.");
        }

        return productRepository.GetLowStockAsync(threshold, ct);
    }
}
