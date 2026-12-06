namespace Pro_Gest.Entidades;

/// <summary>
/// Una línea de una orden: un producto y la cantidad vendida.
/// Guarda una copia del nombre y del precio del producto en el momento de la venta,
/// para que cambiar el producto después no altere las ventas antiguas.
/// </summary>
public class LineaOrden
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Subtotal => Quantity * UnitPrice;
}
