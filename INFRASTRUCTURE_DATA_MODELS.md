# Reporte de Arquitectura de Persistencia - UTM Market (Infrastructure Layer)

## 1. Código Fuente de las Entidades de Infraestructura
Se han generado las entidades parciales que replican exactamente el esquema DDL de SQL Server 2022, utilizando las innovaciones sintácticas de C# 14.

### Entidad `ProductoEntity.cs`
Implementa la lógica de validación de negocio duplicada a nivel de aplicación para mayor seguridad e integridad de datos.

```csharp
public partial class ProductoEntity(int productoID, string sku)
{
    public int ProductoID { get; init; } = productoID;
    public string SKU { get; init; } = sku;
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }

    public int Stock
    {
        get => field;
        set => field = value < 0 ? 0 : value;
    }
}
```

### Entidad `VentaEntity.cs`
Captura los datos del encabezado de la venta con validación estricta del estatus.

```csharp
public partial class VentaEntity(int ventaID, string folio)
{
    public int VentaID { get; init; } = ventaID;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public int TotalArticulos { get; set; }
    public decimal TotalVenta { get; set; }
    public byte Estatus
    {
        get => field;
        set => field = (value >= 1 && value <= 3) ? value : (byte)1;
    }
}
```

### Entidad `DetalleVentaEntity.cs`
Modelo ligero para la persistencia de las líneas de detalle.

```csharp
public partial class DetalleVentaEntity(int detalleID, int ventaID, int productoID)
{
    public int DetalleID { get; init; } = detalleID;
    public int VentaID { get; init; } = ventaID;
    public int ProductoID { get; init; } = productoID;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal TotalDetalle { get; set; }
}
```

## 2. Nota Técnica: Ventajas del Mapeo Manual en .NET 10 para Native AOT

En el contexto de aplicaciones de consola de alto rendimiento y microservicios ultra-ligeros con .NET 10, el mapeo manual (vía `SqlDataReader`) ofrece beneficios críticos:

1.  **Compatibilidad Total con Trimming:** Los ORMs dinámicos como Entity Framework (en modo dinámico) o Dapper tradicional dependen fuertemente de la reflexión en tiempo de ejecución. Esto impide que el compilador AOT elimine código no utilizado, inflando el binario. El uso de POCOs puros y mapeo manual permite un **Trimming agresivo**, resultando en binarios significativamente más pequeños.
2.  **Rendimiento en Rutas Calientes:** Al eliminar la capa de abstracción y reflexión, el mapeo de registros de base de datos a objetos de C# se convierte en una operación casi de costo cero, optimizando el uso de CPU y reduciendo las pausas del recolector de basura (GC).
3.  **Transparencia Arquitectónica:** Las clases parciales permiten separar el modelo de datos de la lógica de mapeo estático, facilitando la mantenibilidad sin comprometer la pureza del objeto.
4.  **Uso de C# 14 `field`:** El uso de la palabra clave `field` reduce el ruido sintáctico al implementar validaciones en setters, manteniendo la legibilidad de un auto-property mientras se tiene el control total de un backing field manual.
