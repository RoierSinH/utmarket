using System;
using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.UseCases;

namespace UtMarket.Application.UI;

public static class CustomerConsoleUI
{
    public static async Task RegisterCustomer(IRegisterCustomerUseCase useCase, CancellationToken ct)
    {
        Console.WriteLine("\n--- Registrar Nuevo Cliente ---");
        
        Console.Write("Nombre Completo: ");
        string name = Console.ReadLine() ?? string.Empty;
        
        Console.Write("Correo Electrónico: ");
        string email = Console.ReadLine() ?? string.Empty;

        try
        {
            var customer = new Customer(0, name, email);
            bool success = await useCase.ExecuteAsync(customer, ct);
            if (success)
                Console.WriteLine("\n¡Cliente registrado con éxito!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    public static async Task FindCustomer(IFindCustomerByEmailUseCase useCase, CancellationToken ct)
    {
        Console.Write("\nIngrese el correo del cliente: ");
        string email = Console.ReadLine() ?? string.Empty;

        var customer = await useCase.ExecuteAsync(email, ct);
        if (customer is null)
        {
            Console.WriteLine("Cliente no encontrado.");
            return;
        }

        Console.WriteLine("\n--- Información del Cliente ---");
        Console.WriteLine($"ID:     {customer.CustomerId}");
        Console.WriteLine($"Nombre: {customer.FullName}");
        Console.WriteLine($"Email:  {customer.Email}");
        Console.WriteLine($"Estado: {(customer.IsActive ? "Activo" : "Inactivo")}");
    }
}
