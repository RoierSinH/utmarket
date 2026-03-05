using System.Data;
using Microsoft.Data.SqlClient;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Infrastructure.Mappers;
using UtMarket.Infrastructure.Models.Data;
using UtMarket.Infrastructure.Persistence;

namespace UtMarket.Infrastructure.Repositories;

/// <summary>
/// Implementación de persistencia para Clientes usando ADO.NET puro.
/// Optimizado para Native AOT.
/// </summary>
public sealed class CustomerRepositoryImpl(IDbConnectionFactory connectionFactory) : ICustomerRepository
{
    public async Task<bool> AddAsync(Customer customer, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            INSERT INTO [dbo].[Cliente] (FullName, Email, IsActive)
            VALUES (@name, @email, @active)";

        using var command = new SqlCommand(sql, connection);
        var entity = customer.ToEntity();
        
        command.Parameters.AddWithValue("@name", entity.FullName);
        command.Parameters.AddWithValue("@email", entity.Email);
        command.Parameters.AddWithValue("@active", entity.IsActive);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<Customer?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT CustomerID, FullName, Email, IsActive FROM [dbo].[Cliente] WHERE Email = @email";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);
        using var reader = await command.ExecuteReaderAsync(ct);

        if (await reader.ReadAsync(ct))
        {
            var entity = new CustomerEntity(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2)
            )
            {
                IsActive = reader.GetBoolean(3)
            };
            return entity.ToDomain();
        }

        return null;
    }
}
