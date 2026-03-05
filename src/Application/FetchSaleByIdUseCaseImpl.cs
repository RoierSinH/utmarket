using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Core.UseCases;

namespace UtMarket.Application;

/// <summary>
/// Implementation for fetching a sale by ID.
/// </summary>
public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository saleRepository) : IFetchSaleByIdUseCase
{
    public async Task<Sale?> ExecuteAsync(int id, CancellationToken ct = default)
    {
        if (id <= 0) return null;
        return await saleRepository.GetByIdAsync(id, ct);
    }
}
