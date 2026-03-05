using System.Collections.Generic;
using System.Linq;

namespace UtMarket.Core.Entities;

/// <summary>
/// Representa el encabezado de una transacción de venta.
/// </summary>
/// <param name="folio">Identificador comercial único.</param>
public sealed class Sale(string folio)
{
    public int SaleID { get; init; }
    public string Folio { get; init; } = folio;
    
    /// <summary>
    /// Fecha de la transacción, inicializada automáticamente en el momento de la creación.
    /// </summary>
    public DateTime SaleDate { get; init; } = DateTime.Now;

    /// <summary>
    /// Estatus actual de la venta.
    /// </summary>
    public SaleStatus Status { get; set; } = SaleStatus.Pendiente;

    /// <summary>
    /// Colección de líneas de venta asociadas.
    /// </summary>
    public List<SaleDetail> Details { get; } = [];

    /// <summary>
    /// Total de unidades vendidas en la transacción.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Suma total monetaria de la venta calculada dinámicamente.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
