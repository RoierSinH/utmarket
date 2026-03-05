using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.UseCases;

namespace UtMarket.Application.UI;

/// <summary>
/// Clase de soporte para la lógica de UI de consola relacionada con productos.
/// Encapsula la complejidad de captura de entrada y validación.
/// </summary>
public static class ProductConsoleUI
{
    public static async Task ShowAllProducts(IGetAllProductsUseCase useCase, CancellationToken ct)
    {
        Console.WriteLine("\n--- Catálogo de Productos ---");
        Console.WriteLine($"{"ID",-5} | {"Nombre",-30} | {"SKU",-15} | {"Precio",-10} | {"Stock",-5}");
        Console.WriteLine(new string('-', 75));

        await foreach (var p in useCase.ExecuteAsync(ct))
        {
            Console.WriteLine($"{p.ProductID,-5} | {p.Name,-30} | {p.SKU,-15} | {p.Price,10:C} | {p.Stock,5}");
        }
        Console.WriteLine(new string('-', 75));
    }

    public static async Task ShowProductById(IGetProductByIdUseCase useCase, CancellationToken ct)
    {
        Console.Write("\nIngrese el ID del producto: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Error: ID inválido. Por favor ingrese un número.");
            return;
        }

        var p = await useCase.ExecuteAsync(id, ct);
        if (p is null)
        {
            Console.WriteLine($"Producto con ID {id} no encontrado.");
            return;
        }

        Console.WriteLine("\n--- Detalles del Producto ---");
        Console.WriteLine($"ID:      {p.ProductID}");
        Console.WriteLine($"Nombre:  {p.Name}");
        Console.WriteLine($"SKU:     {p.SKU}");
        Console.WriteLine($"Marca:   {p.Brand ?? "N/A"}");
        Console.WriteLine($"Precio:  {p.Price:C}");
        Console.WriteLine($"Stock:   {p.Stock}");
    }

    public static async Task RegisterProduct(ICreateProductUseCase useCase, CancellationToken ct)
    {
        Console.WriteLine("\n--- Registrar Nuevo Producto ---");

        Console.Write("Nombre: ");
        string name = Console.ReadLine() ?? string.Empty;
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.Write("El nombre no puede estar vacío. Ingrese Nombre: ");
            name = Console.ReadLine() ?? string.Empty;
        }

        Console.Write("SKU (EAN-13): ");
        string sku = Console.ReadLine() ?? string.Empty;
        while (string.IsNullOrWhiteSpace(sku))
        {
            Console.Write("El SKU no puede estar vacío. Ingrese SKU: ");
            sku = Console.ReadLine() ?? string.Empty;
        }

        Console.Write("Marca (Opcional): ");
        string? brand = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(brand)) brand = null;

        decimal price = ReadDecimal("Precio: ");
        int stock = ReadInt("Stock Inicial: ");

        var product = new Product(0, name, sku)
        {
            Brand = brand,
            Price = price,
            Stock = stock
        };

        try
        {
            bool success = await useCase.ExecuteAsync(product, ct);
            if (success)
                Console.WriteLine("\n¡Producto registrado con éxito!");
            else
                Console.WriteLine("\nError al registrar el producto.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError: {ex.Message}");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        decimal val;
        while (!decimal.TryParse(Console.ReadLine(), out val) || val < 0)
        {
            Console.Write("Precio inválido. Ingrese un decimal no negativo: ");
        }
        return val;
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int val;
        while (!int.TryParse(Console.ReadLine(), out val) || val < 0)
        {
            Console.Write("Stock inválido. Ingrese un entero no negativo: ");
        }
        return val;
    }
}
