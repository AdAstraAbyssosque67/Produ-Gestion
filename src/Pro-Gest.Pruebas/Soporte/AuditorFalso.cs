using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;

namespace Pro_Gest.Pruebas.Soporte;

/// <summary>
/// Auditor de pruebas: en vez de guardar en un repositorio, anota las llamadas que recibe
/// para poder comprobar qué acciones dejó registradas un servicio.
/// </summary>
internal sealed class AuditorFalso : IAuditor
{
    public List<(AccionAuditoria Accion, string Entidad, int? EntidadId, string Detalle, string? Usuario)> Llamadas { get; } = new();

    public void Registrar(AccionAuditoria accion, string entidad, int? entidadId, string detalle, string? usuario = null)
    {
        Llamadas.Add((accion, entidad, entidadId, detalle, usuario));
    }
}
