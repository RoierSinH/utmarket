using System;

namespace UtMarket.Core.Entities;

/// <summary>
/// Domain-level criteria for filtering sales transactions.
/// Implemented as a record to ensure immutability and AOT compatibility.
/// </summary>
/// <param name="Folio">Commercial identifier (partial match).</param>
/// <param name="Status">Transaction status to filter by.</param>
/// <param name="StartDate">Start of the date range.</param>
/// <param name="EndDate">End of the date range.</param>
public sealed record SaleFilter(
    string? Folio = null,
    SaleStatus? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null)
{
    // C# 14 'field' keyword for validation logic in primary constructors/init-only properties
    public DateTime? StartDate { get; init; } = StartDate;
    public DateTime? EndDate 
    { 
        get => field; 
        init => field = (value < StartDate) ? StartDate : value; 
    }
}
