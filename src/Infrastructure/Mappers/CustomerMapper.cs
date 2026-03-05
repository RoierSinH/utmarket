using System;
using UtMarket.Core.Entities;
using UtMarket.Infrastructure.Models.Data;

namespace UtMarket.Infrastructure.Mappers;

/// <summary>
/// Static mapper for Customer domain and data models.
/// Optimized for Native AOT.
/// </summary>
public static class CustomerMapper
{
    public static Customer ToDomain(this CustomerEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new Customer(entity.CustomerID, entity.FullName, entity.Email)
        {
            IsActive = entity.IsActive
        };
    }

    public static CustomerEntity ToEntity(this Customer domain)
    {
        ArgumentNullException.ThrowIfNull(domain);
        return new CustomerEntity(domain.CustomerId, domain.FullName, domain.Email)
        {
            IsActive = domain.IsActive
        };
    }
}
