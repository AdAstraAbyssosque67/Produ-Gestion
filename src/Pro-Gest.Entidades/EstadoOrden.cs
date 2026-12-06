namespace Pro_Gest.Entidades;

/// <summary>Estado de una orden de venta.</summary>
public enum EstadoOrden
{
    /// <summary>La venta se realizó y el stock fue descontado.</summary>
    Completada,

    /// <summary>La venta se anuló y el stock fue devuelto.</summary>
    Anulada
}
