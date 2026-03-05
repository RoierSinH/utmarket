using System.Data;

namespace UtMarket.Infrastructure.Persistence;

/// <summary>
/// Contrato para la creación de conexiones a la base de datos de forma desacoplada.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea una nueva instancia de la conexión a la base de datos.
    /// </summary>
    /// <returns>Instancia de IDbConnection abierta o lista para abrir.</returns>
    IDbConnection CreateConnection();
}
