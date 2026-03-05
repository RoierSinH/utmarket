using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UtMarket.Core.Repositories;
using UtMarket.Infrastructure.Persistence;
using UtMarket.Infrastructure.Repositories;

namespace UtMarket.Infrastructure;

/// <summary>
/// Contiene bloques de extensión para configurar la infraestructura en el sistema.
/// Implementado mediante las nuevas capacidades sintácticas de C# 14.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    /// Registra los servicios de persistencia de datos en el IServiceCollection.
    /// </summary>
    /// <param name="services">Colección de servicios del Host.</param>
    /// <param name="configuration">Acceso a la configuración jerárquica.</param>
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Obtener la cadena de conexión desde UserSecrets o appsettings
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("La cadena de conexión 'DefaultConnection' no fue encontrada.");

        // 2. Registrar la factoría como Singleton para gestión eficiente de cadenas
        var factory = new SqlConnectionFactory(connectionString);
        services.AddSingleton<IDbConnectionFactory>(factory);

        // 3. Registro de Repositorios optimizados para Native AOT
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<ICustomerRepository, CustomerRepositoryImpl>();

        return services;
    }
}
