namespace Pro_Gest.Entidades;

/// <summary>
/// Solicitud de un usuario (sin rol de administrador) para anular una orden.
/// Un administrador la aprueba o la rechaza en la sección Autorizaciones.
/// </summary>
public class SolicitudAnulacion : IEntidad
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string RequestedBy { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; }

    public string Reason { get; set; } = string.Empty;

    public EstadoSolicitud Status { get; set; }

    public string ResolvedBy { get; set; } = string.Empty;

    public DateTime? ResolvedAt { get; set; }
}
