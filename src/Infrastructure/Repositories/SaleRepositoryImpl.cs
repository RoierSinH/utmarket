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
/// Implementación del repositorio de ventas optimizada para Native AOT.
/// Utiliza mapeo manual y estrategias para evitar el problema N+1.
/// </summary>
/// <param name="connectionFactory">Factoría de conexiones inyectada mediante constructor primario.</param>
public sealed class SaleRepositoryImpl(IDbConnectionFactory connectionFactory) : ISaleRepository
{
    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        // Estrategia: Cargar encabezados y detalles en una sola pasada o mediante JOIN
        // Para streaming eficiente de agregados complejos, usaremos un JOIN ordenado por VentaID
        const string sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                   dv.DetalleID, dv.ProductoID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle,
                   p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM [dbo].[Venta] v
            LEFT JOIN [dbo].[DetalleVenta] dv ON v.VentaID = dv.VentaID
            LEFT JOIN [dbo].[Producto] p ON dv.ProductoID = p.ProductoID
            ORDER BY v.VentaID";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? currentSale = null;
        int? lastSaleId = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            int saleId = reader.GetInt32(0);

            if (saleId != lastSaleId)
            {
                if (currentSale != null)
                {
                    yield return currentSale;
                }

                var ventaEntity = MapVentaEntity(reader);
                currentSale = ventaEntity.ToDomain();
                lastSaleId = saleId;
            }

            if (!reader.IsDBNull(6)) // Si hay detalle
            {
                var detalleEntity = MapDetalleVentaEntity(reader);
                var productEntity = MapProductoEntity(reader);
                var product = productEntity.ToDomain();
                
                currentSale!.Details.Add(detalleEntity.ToDomain(product));
            }
        }

        if (currentSale != null)
        {
            yield return currentSale;
        }
    }

    public async Task<Sale?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                   dv.DetalleID, dv.ProductoID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle,
                   p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM [dbo].[Venta] v
            LEFT JOIN [dbo].[DetalleVenta] dv ON v.VentaID = dv.VentaID
            LEFT JOIN [dbo].[Producto] p ON dv.ProductoID = p.ProductoID
            WHERE v.VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? sale = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            if (sale == null)
            {
                var ventaEntity = MapVentaEntity(reader);
                sale = ventaEntity.ToDomain();
            }

            if (!reader.IsDBNull(6))
            {
                var detalleEntity = MapDetalleVentaEntity(reader);
                var productEntity = MapProductoEntity(reader);
                var product = productEntity.ToDomain();
                
                sale.Details.Add(detalleEntity.ToDomain(product));
            }
        }

        return sale;
    }

    public async IAsyncEnumerable<Sale> FindAsync(SaleFilter filter, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        var sql = @"
            SELECT v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                   dv.DetalleID, dv.ProductoID, dv.PrecioUnitario, dv.Cantidad, dv.TotalDetalle,
                   p.Nombre, p.SKU, p.Marca, p.Precio, p.Stock
            FROM [dbo].[Venta] v
            LEFT JOIN [dbo].[DetalleVenta] dv ON v.VentaID = dv.VentaID
            LEFT JOIN [dbo].[Producto] p ON dv.ProductoID = p.ProductoID
            WHERE 1=1";

        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Folio))
        {
            sql += " AND v.Folio LIKE @folio";
            command.Parameters.AddWithValue("@folio", $"%{filter.Folio}%");
        }

        if (filter.Status.HasValue)
        {
            sql += " AND v.Estatus = @status";
            command.Parameters.AddWithValue("@status", (byte)filter.Status.Value);
        }

        if (filter.StartDate.HasValue)
        {
            sql += " AND v.FechaVenta >= @startDate";
            command.Parameters.AddWithValue("@startDate", filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            sql += " AND v.FechaVenta <= @endDate";
            command.Parameters.AddWithValue("@endDate", filter.EndDate.Value);
        }

        sql += " ORDER BY v.VentaID";
        command.CommandText = sql;

        using var reader = await command.ExecuteReaderAsync(cancellationToken);

        Sale? currentSale = null;
        int? lastSaleId = null;

        while (await reader.ReadAsync(cancellationToken))
        {
            int saleId = reader.GetInt32(0);

            if (saleId != lastSaleId)
            {
                if (currentSale != null)
                {
                    yield return currentSale;
                }

                var ventaEntity = MapVentaEntity(reader);
                currentSale = ventaEntity.ToDomain();
                lastSaleId = saleId;
            }

            if (!reader.IsDBNull(6))
            {
                var detalleEntity = MapDetalleVentaEntity(reader);
                var productEntity = MapProductoEntity(reader);
                var product = productEntity.ToDomain();
                
                currentSale!.Details.Add(detalleEntity.ToDomain(product));
            }
        }

        if (currentSale != null)
        {
            yield return currentSale;
        }
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                INSERT INTO [dbo].[Venta] (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                OUTPUT INSERTED.VentaID
                VALUES (@folio, @fecha, @totalArt, @totalVenta, @estatus)";

            var ventaEntity = sale.ToEntity();
            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            cmdVenta.Parameters.AddWithValue("@folio", ventaEntity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", ventaEntity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@totalArt", ventaEntity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@totalVenta", ventaEntity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", ventaEntity.Estatus);

            int ventaId = (int)await cmdVenta.ExecuteScalarAsync(cancellationToken);

            const string sqlDetalle = @"
                INSERT INTO [dbo].[DetalleVenta] (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle)
                VALUES (@ventaId, @prodId, @precio, @cantidad, @totalDet)";

            foreach (var detail in sale.Details)
            {
                var detEntity = detail.ToEntity(ventaId);
                using var cmdDet = new SqlCommand(sqlDetalle, connection, transaction);
                cmdDet.Parameters.AddWithValue("@ventaId", ventaId);
                cmdDet.Parameters.AddWithValue("@prodId", detEntity.ProductoID);
                cmdDet.Parameters.AddWithValue("@precio", detEntity.PrecioUnitario);
                cmdDet.Parameters.AddWithValue("@cantidad", detEntity.Cantidad);
                cmdDet.Parameters.AddWithValue("@totalDet", detEntity.TotalDetalle);
                await cmdDet.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            
            // Retornar el objeto con su nuevo ID (podríamos recargarlo o simplemente asignar el ID)
            // Para simplicidad y rendimiento, asignamos el ID.
            var result = new Sale(sale.Folio)
            {
                SaleID = ventaId,
                SaleDate = sale.SaleDate,
                Status = sale.Status
            };
            foreach(var d in sale.Details) result.Details.Add(d);
            
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        using var connection = (SqlConnection)connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        
        const string sql = @"
            UPDATE [dbo].[Venta]
            SET Estatus = @estatus
            WHERE VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", sale.SaleID);
        command.Parameters.AddWithValue("@estatus", (byte)sale.Status);

        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    #region Manual Mapping Methods

    private static VentaEntity MapVentaEntity(SqlDataReader reader)
    {
        return new VentaEntity(reader.GetInt32(0), reader.GetString(1))
        {
            FechaVenta = reader.GetDateTime(2),
            TotalArticulos = reader.GetInt32(3),
            TotalVenta = reader.GetDecimal(4),
            Estatus = reader.GetByte(5)
        };
    }

    private static DetalleVentaEntity MapDetalleVentaEntity(SqlDataReader reader)
    {
        return new DetalleVentaEntity(reader.GetInt32(6), reader.GetInt32(0), reader.GetInt32(7))
        {
            PrecioUnitario = reader.GetDecimal(8),
            Cantidad = reader.GetInt32(9),
            TotalDetalle = reader.GetDecimal(10)
        };
    }

    private static ProductoEntity MapProductoEntity(SqlDataReader reader)
    {
        // 11: Nombre, 12: SKU, 13: Marca, 14: Precio, 15: Stock
        return new ProductoEntity(reader.GetInt32(7), reader.GetString(12))
        {
            Nombre = reader.GetString(11),
            Marca = reader.IsDBNull(13) ? null : reader.GetString(13),
            Precio = reader.GetDecimal(14),
            Stock = reader.GetInt32(15)
        };
    }

    #endregion
}
