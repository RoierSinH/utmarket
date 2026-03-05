namespace UtMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo exacto de la tabla [dbo].[Producto].
/// Optimizada para Native AOT y acceso directo vía SqlDataReader.
/// </summary>
/// <param name="productoID">PK: ID único del producto.</param>
/// <param name="sku">Unique: Código de barras (EAN-13).</param>
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; init; } = productoID;
    public string SKU { get; init; } = sku;
    
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    /// <summary>
    /// Refleja la restricción CHECK [Precio] >= 0 de SQL.
    /// </summary>
    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    /// <summary>
    /// Refleja la restricción CHECK [Stock] >= 0 de SQL.
    /// </summary>
    public int Stock
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
