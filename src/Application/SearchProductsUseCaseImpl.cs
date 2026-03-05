using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for searching products with filters.
/// </summary>
public sealed class SearchProductsUseCaseImpl(IProductRepository productRepository) : ISearchProductsUseCase
{
    public IAsyncEnumerable<Product> ExecuteAsync(ProductFilter filter, CancellationToken ct = default)
    {
        // Domain rule: If filter is null, return all products or empty based on preference.
        // Here we just delegate to the repository.
        return productRepository.FindAsync(filter, ct);
    }
}
