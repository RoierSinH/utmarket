namespace UtMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo exacto de la tabla [dbo].[DetalleVenta].
/// </summary>
/// <param name="detalleID">PK: ID único del detalle.</param>
/// <param name="ventaID">FK: Relación con tabla Venta.</param>
/// <param name="productoID">FK: Relación con tabla Producto.</param>
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; init; } = detalleID;
    public int VentaID { get; init; } = ventaID;
    public int ProductoID { get; init; } = productoID;
    
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal TotalDetalle { get; set; }
}
