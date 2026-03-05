using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UtMarket.Core.Entities;
using UtMarket.Core.UseCases;

namespace UtMarket.Application.UI;

public static class SaleConsoleUI
{
    public static async Task RegisterSale(
        ICreateSaleUseCase createSaleUseCase,
        IGetProductByIdUseCase getProductByIdUseCase,
        CancellationToken ct)
    {
        Console.WriteLine("\n--- Nueva Transacción de Venta ---");
        
        // El folio podría ser autogenerado, aquí lo pedimos para demostración
        Console.Write("Ingrese Folio de Venta (ej. V-001): ");
        string folio = Console.ReadLine() ?? $"V-{Guid.NewGuid().ToString()[..8]}";

        var sale = new Sale(folio);
        bool adding = true;

        while (adding)
        {
            Console.Write("\nIngrese ID del Producto para agregar: ");
            if (!int.TryParse(Console.ReadLine(), out int productId))
            {
                Console.WriteLine("ID inválido.");
                continue;
            }

            var product = await getProductByIdUseCase.ExecuteAsync(productId, ct);
            if (product is null)
            {
                Console.WriteLine("Producto no encontrado.");
                continue;
            }

            Console.WriteLine($"Producto: {product.Name} | Precio: {product.Price:C} | Stock disponible: {product.Stock}");
            Console.Write("Cantidad: ");
            if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
            {
                Console.WriteLine("Cantidad inválida.");
                continue;
            }

            if (quantity > product.Stock)
            {
                Console.WriteLine("¡Error! Stock insuficiente.");
                continue;
            }

            var detail = new SaleDetail(product, quantity);
            sale.Details.Add(detail);
            Console.WriteLine("Producto agregado al carrito.");

            Console.Write("¿Agregar otro producto? (S/N): ");
            adding = Console.ReadLine()?.Trim().ToUpper() == "S";
        }

        if (sale.Details.Count == 0)
        {
            Console.WriteLine("No se agregaron productos. Operación cancelada.");
            return;
        }

        Console.WriteLine($"\nTotal de Artículos: {sale.TotalItems}");
        Console.WriteLine($"Total a Pagar:      {sale.TotalSale:C}");
        Console.Write("¿Confirmar Venta? (S/N): ");
        if (Console.ReadLine()?.Trim().ToUpper() != "S")
        {
            Console.WriteLine("Venta cancelada.");
            return;
        }

        try
        {
            var result = await createSaleUseCase.ExecuteAsync(sale, ct);
            Console.WriteLine($"\n¡Venta registrada con éxito! Folio: {result.Folio}");
            Console.WriteLine("El stock ha sido actualizado automáticamente.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al procesar la venta: {ex.Message}");
        }
    }
}
