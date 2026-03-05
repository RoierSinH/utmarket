using System.Data;
using Microsoft.Data.SqlClient;

namespace UtMarket.Infrastructure.Persistence;

/// <summary>
/// Implementación de factoría de conexiones para SQL Server utilizando Microsoft.Data.SqlClient.
/// Optimizado para Native AOT y C# 14.
/// </summary>
public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    /// <summary>
    /// Cadena de conexión con validación en tiempo de asignación (C# 14 field keyword).
    /// </summary>
    public string ConnectionString 
    { 
        get => field; 
        init => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("La cadena de conexión no puede ser nula o vacía.") 
            : value; 
    }

    /// <summary>
    /// Inicializa la factoría con la cadena de conexión requerida.
    /// </summary>
    public SqlConnectionFactory(string connectionString)
    {
        ConnectionString = connectionString;
    }

    /// <summary>
    /// Crea una nueva conexión a SQL Server.
    /// </summary>
    public IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
}
