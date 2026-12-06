namespace Pro_Gest.Entidades;

/// <summary>Orden de venta: un cliente, una o más líneas y un total.</summary>
public class OrdenVenta : IEntidad
{
    public int Id { get; set; }

    public DateTime Timestamp { get; set; }

    public int CustomerId { get; set; }

    // Copia del nombre del cliente en el momento de la venta.
    public string CustomerName { get; set; } = string.Empty;

    public EstadoOrden Status { get; set; }

    public List<LineaOrden> Lines { get; set; } = new();

    public decimal Total => Lines.Sum(l => l.Subtotal);
}
