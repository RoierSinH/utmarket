using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using UtMarket.Core.Entities;
using UtMarket.Core.Repositories;
using UtMarket.Infrastructure.Mappers;
using UtMarket.Infrastructure.Models.Data;
using UtMarket.Infrastructure.Persistence;

namespace UtMarket.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de productos optimizada para Native AOT.
/// Utiliza SqlDataReader para mapeo manual, evitando la reflexión de Dapper.
/// </summary>
/// <param name="connectionFactory">Factoría de conexiones inyectada mediante constructor primario.</param>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM [dbo].[Producto]";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM [dbo].[Producto] WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = await command.ExecuteReaderAsync(ct);

        if (await reader.ReadAsync(ct))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM [dbo].[Producto] WHERE SKU = @sku";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@sku", sku);
        using var reader = await command.ExecuteReaderAsync(ct);

        if (await reader.ReadAsync(ct))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async IAsyncEnumerable<Product> FindAsync(ProductFilter filter, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM [dbo].[Producto] WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql += " AND Nombre LIKE @name";
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.Brand))
        {
            sql += " AND Marca = @brand";
            command.Parameters.AddWithValue("@brand", filter.Brand);
        }

        if (filter.MinPrice.HasValue)
        {
            sql += " AND Precio >= @minPrice";
            command.Parameters.AddWithValue("@minPrice", filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            sql += " AND Precio <= @maxPrice";
            command.Parameters.AddWithValue("@maxPrice", filter.MaxPrice.Value);
        }

        command.CommandText = sql;
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<bool> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            INSERT INTO [dbo].[Producto] (Nombre, SKU, Marca, Precio, Stock)
            VALUES (@nombre, @sku, @marca, @precio, @stock)";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();
        
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            UPDATE [dbo].[Producto]
            SET Nombre = @nombre,
                Marca = @marca,
                Precio = @precio,
                Stock = @stock
            WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async Task<bool> UpdateStockAsync(int id, int newQuantity, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "UPDATE [dbo].[Producto] SET Stock = @stock WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@stock", newQuantity);

        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    public async IAsyncEnumerable<Product> GetLowStockAsync(int threshold, [EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock 
            FROM [dbo].[Producto] 
            WHERE Stock <= @threshold";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@threshold", threshold);
        
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    /// <summary>
    /// Mapeo manual optimizado de SqlDataReader a ProductoEntity.
    /// Evita el uso de reflexión en tiempo de ejecución para compatibilidad total con Native AOT.
    /// </summary>
    private static ProductoEntity MapToEntity(SqlDataReader reader)
    {
        // El orden de las columnas debe coincidir con el SELECT del método llamador.
        // 0: ProductoID, 1: Nombre, 2: SKU, 3: Marca, 4: Precio, 5: Stock
        return new ProductoEntity(
            reader.GetInt32(0),  // ProductoID
            reader.GetString(2)   // SKU
        )
        {
            Nombre = reader.GetString(1),
            Marca = reader.IsDBNull(3) ? null : reader.GetString(3),
            Precio = reader.GetDecimal(4),
            Stock = reader.GetInt32(5)
        };
    }
}
