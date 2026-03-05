namespace UtMarket.Core.Entities;

/// <summary>
/// Estatus de la transacción de venta.
/// </summary>
public enum SaleStatus : byte
{
    Pendiente = 1,
    Completada = 2,
    Cancelada = 3
}
