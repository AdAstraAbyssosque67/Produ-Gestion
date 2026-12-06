using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

public class RepositorioSolicitudesMemoria : RepositorioMemoriaBase<SolicitudAnulacion>, IRepositorioSolicitudes
{
    protected override SolicitudAnulacion Clonar(SolicitudAnulacion origen) => new()
    {
        Id = origen.Id,
        OrderId = origen.OrderId,
        RequestedBy = origen.RequestedBy,
        RequestedAt = origen.RequestedAt,
        Reason = origen.Reason,
        Status = origen.Status,
        ResolvedBy = origen.ResolvedBy,
        ResolvedAt = origen.ResolvedAt
    };
}
