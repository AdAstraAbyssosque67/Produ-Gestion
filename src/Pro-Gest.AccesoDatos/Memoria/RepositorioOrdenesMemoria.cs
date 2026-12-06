using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioOrdenesMemoria : RepositorioMemoriaBase<OrdenVenta>, IRepositorioOrdenes
{
    // Copia profunda: también se copian las líneas, para que nadie modifique las del almacén.
    protected override OrdenVenta Clonar(OrdenVenta origen) => new()
    {
        Id = origen.Id,
        Timestamp = origen.Timestamp,
        CustomerId = origen.CustomerId,
        CustomerName = origen.CustomerName,
        Status = origen.Status,
        Lines = origen.Lines.Select(l => new LineaOrden
        {
            ProductId = l.ProductId,
            ProductName = l.ProductName,
            Quantity = l.Quantity,
            UnitPrice = l.UnitPrice
        }).ToList()
    };
}
