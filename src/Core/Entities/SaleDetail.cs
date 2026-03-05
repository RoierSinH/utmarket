namespace UtMarket.Core.Entities;

/// <summary>
/// Representa el detalle de una línea de venta, capturando el precio histórico del momento.
/// </summary>
/// <param name="product">Producto asociado.</param>
/// <param name="quantity">Cantidad vendida.</param>
public sealed class SaleDetail(Product product, int quantity)
{
    public int DetalleID { get; init; }
    
    /// <summary>
    /// Referencia al producto en el momento de la venta.
    /// </summary>
    public Product Product { get; init; } = product;

    /// <summary>
    /// Cantidad de unidades vendidas.
    /// </summary>
    public int Quantity { get; init; } = quantity > 0 ? quantity : 1;

    /// <summary>
    /// Precio unitario capturado del producto al momento de crear el detalle.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;

    /// <summary>
    /// Cálculo del subtotal de la línea de venta.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;
}
