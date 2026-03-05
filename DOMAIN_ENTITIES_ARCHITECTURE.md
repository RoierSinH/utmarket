# Reporte de Arquitectura de Entidades de Dominio - UTM Market

## 1. Definición de Estatus de Venta (`SaleStatus.cs`)
El estatus se define mediante un enumerador de tipo `byte` para optimizar el almacenamiento y la transferencia de datos.

```csharp
public enum SaleStatus : byte
{
    Pendiente = 1,
    Completada = 2,
    Cancelada = 3
}
```

## 2. Código Fuente de las Entidades Puras

### Entidad `Product.cs`
Implementa validaciones de negocio en el `set` para asegurar que el precio y el stock no sean negativos, utilizando la nueva palabra clave `field`.

```csharp
public sealed class Product(int productID, string name, string sku)
{
    public int ProductID { get; init; } = productID;
    public string Name { get; set; } = name;
    public string SKU { get; init; } = sku;
    public string? Brand { get; set; }

    public decimal Price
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

### Entidad `SaleDetail.cs`
Captura el precio histórico al momento de la creación de la línea de venta, garantizando la integridad de los registros financieros ante futuros cambios de precios en el catálogo.

```csharp
public sealed class SaleDetail(Product product, int quantity)
{
    public int DetalleID { get; init; }
    public Product Product { get; init; } = product;
    public int Quantity { get; init; } = quantity > 0 ? quantity : 1;
    public decimal UnitPrice { get; init; } = product.Price;
    public decimal TotalDetail => UnitPrice * Quantity;
}
```

### Entidad `Sale.cs`
Agregador de dominio que gestiona la relación 1:N con los detalles y expone propiedades calculadas mediante miembros con cuerpo de expresión.

```csharp
public sealed class Sale(string folio)
{
    public int SaleID { get; init; }
    public string Folio { get; init; } = folio;
    public DateTime SaleDate { get; init; } = DateTime.Now;
    public SaleStatus Status { get; set; } = SaleStatus.Pendiente;
    public List<SaleDetail> Details { get; } = [];
    public int TotalItems => Details.Sum(d => d.Quantity);
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);
}
```

## 3. Beneficios de Modernización (.NET 10 + C# 14)

### Reducción de Boilerplate con `field`
La palabra clave `field` de C# 14 permite implementar validaciones en los accesores (get/set) de forma directa, eliminando la necesidad de declarar manualmente campos privados de respaldo (backing fields). Esto no solo hace el código más limpio y legible, sino que también reduce la posibilidad de errores al referenciar el campo incorrecto.

### Compatibilidad con Native AOT
Al diseñar estas entidades como **POCOs (Plain Old CLR Objects)** puros:
1.  **Sin Reflexión:** Se evita el uso de atributos y metadatos dinámicos, lo que permite al compilador AOT realizar una poda (trimming) agresiva del binario.
2.  **Rendimiento Predictivo:** El uso de `Primary Constructors` e inmutabilidad parcial (`init`) favorece la optimización del runtime en el manejo de memoria.
3.  **Cero Dependencias:** La pureza del dominio asegura que estas clases puedan ser compartidas o migradas sin arrastrar dependencias pesadas de infraestructura o persistencia.
