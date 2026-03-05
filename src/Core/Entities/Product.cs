namespace UtMarket.Core.Entities;

/// <summary>
/// Representa un producto en el dominio puro de la aplicación.
/// </summary>
/// <param name="productID">Identificador único.</param>
/// <param name="name">Nombre comercial del producto.</param>
/// <param name="sku">Código de barras / SKU único.</param>
public sealed class Product(int productID, string name, string sku)
{
    public int ProductID { get; init; } = productID;
    public string Name { get; set; } = name;
    public string SKU { get; init; } = sku;
    public string? Brand { get; set; }

    /// <summary>
    /// Precio de venta al público. No permite valores negativos.
    /// </summary>
    public decimal Price
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Cantidad disponible en almacén. No permite valores negativos.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
