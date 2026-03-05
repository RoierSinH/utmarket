using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using UtMarket.Infrastructure;
using UtMarket.Infrastructure.Persistence;
using UtMarket.Application;
using UtMarket.Application.UI;
using UtMarket.Core.UseCases;

// --- Configuración del Host ---
var builder = Host.CreateApplicationBuilder(args);

// 1. Cargar Secretos de Usuario explícitamente en entorno de Desarrollo
if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddUserSecrets<Program>();
}

// 2. Registro de capas siguiendo Arquitectura Limpia
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddApplication();

using var host = builder.Build();

// --- Interfaz de Consola Interactiva ---
Console.Clear();
Console.WriteLine($"""
    **********************************************************
    *               UTM MARKET CLI - v1.0                    *
    *        Entorno: {builder.Environment.EnvironmentName,-15}               *
    **********************************************************
    """);

bool exit = false;
using var cts = new CancellationTokenSource();

while (!exit)
{
    Console.WriteLine("""

    --- MENÚ PRINCIPAL ---
    1. Ver todos los productos
    2. Buscar producto por ID
    3. Registrar nuevo producto
    4. Consultar ventas por fecha
    5. Registrar Cliente
    6. Consultar Cliente por Email
    7. Registrar una Venta
    8. Salir
    """);
    Console.Write("\nSeleccione una opción: ");

    string? choice = Console.ReadLine();

    // Crear un scope manual para la resolución de servicios Scoped
    using var scope = host.Services.CreateScope();
    
    try
    {
        switch (choice)
        {
            case "1":
                var getAllUseCase = scope.ServiceProvider.GetRequiredService<IGetAllProductsUseCase>();
                await ProductConsoleUI.ShowAllProducts(getAllUseCase, cts.Token);
                break;
            
            case "2":
                var getByIdUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();
                await ProductConsoleUI.ShowProductById(getByIdUseCase, cts.Token);
                break;
            
            case "3":
                var createUseCase = scope.ServiceProvider.GetRequiredService<ICreateProductUseCase>();
                await ProductConsoleUI.RegisterProduct(createUseCase, cts.Token);
                break;

            case "4":
                var fetchSalesUseCase = scope.ServiceProvider.GetRequiredService<IFetchSalesByFilterUseCase>();
                Console.Write("Ingrese Fecha de Inicio (aaaa-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime startDate)) break;
                Console.Write("Ingrese Fecha de Fin (aaaa-mm-dd): ");
                if (!DateTime.TryParse(Console.ReadLine(), out DateTime endDate)) break;
                
                var filter = new UtMarket.Core.Entities.SaleFilter(StartDate: startDate, EndDate: endDate);
                await foreach (var sale in fetchSalesUseCase.ExecuteAsync(filter, cts.Token))
                {
                    Console.WriteLine($"{sale.Folio,-15} | {sale.SaleDate,-20:yyyy-MM-dd HH:mm} | {sale.TotalSale,15:C}");
                }
                break;
            
            case "5":
                var regCustomerUseCase = scope.ServiceProvider.GetRequiredService<IRegisterCustomerUseCase>();
                await CustomerConsoleUI.RegisterCustomer(regCustomerUseCase, cts.Token);
                break;

            case "6":
                var findCustomerUseCase = scope.ServiceProvider.GetRequiredService<IFindCustomerByEmailUseCase>();
                await CustomerConsoleUI.FindCustomer(findCustomerUseCase, cts.Token);
                break;

            case "7":
                var createSaleUseCase = scope.ServiceProvider.GetRequiredService<ICreateSaleUseCase>();
                var getProdByIdUseCase = scope.ServiceProvider.GetRequiredService<IGetProductByIdUseCase>();
                await SaleConsoleUI.RegisterSale(createSaleUseCase, getProdByIdUseCase, cts.Token);
                break;

            case "8":
                exit = true;
                Console.WriteLine("Saliendo de la aplicación. ¡Adiós!");
                break;
            
            default:
                Console.WriteLine("Opción inválida. Por favor, intente de nuevo.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[ERROR] {ex.Message}");
    }

    if (!exit)
    {
        Console.WriteLine("\nPresione cualquier tecla para volver al menú...");
        Console.ReadKey();
    }
}
