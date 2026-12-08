namespace Pro_Gest.Entidades;

// Estado de una orden de venta.
public enum EstadoOrden
{
    // La venta se realizó y el stock fue descontado.
    Completada,

    // La venta se anuló y el stock fue devuelto.
    Anulada
}
