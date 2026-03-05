using System.Collections.Generic;
using System.Threading;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for fetching sales by filter.
/// </summary>
public sealed class FetchSalesByFilterUseCaseImpl(ISaleRepository saleRepository) : IFetchSalesByFilterUseCase
{
    public IAsyncEnumerable<Sale> ExecuteAsync(SaleFilter filter, CancellationToken ct = default)
    {
        return saleRepository.FindAsync(filter, ct);
    }
}
