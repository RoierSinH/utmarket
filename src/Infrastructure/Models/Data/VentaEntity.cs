using System;

namespace UtMarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo exacto de la tabla [dbo].[Venta].
/// </summary>
/// <param name="ventaID">PK: ID único de la venta.</param>
/// <param name="folio">Unique: Identificador comercial.</param>
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; init; } = ventaID;
    public string Folio { get; init; } = folio;
    
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }
    
    /// <summary>
    /// Estatus de la venta (1: Pendiente, 2: Completada, 3: Cancelada).
    /// </summary>
    public byte Estatus
    {
        get => field;
        set => field = (value >= 1 && value <= 3) ? value : (byte)1;
    }
}
