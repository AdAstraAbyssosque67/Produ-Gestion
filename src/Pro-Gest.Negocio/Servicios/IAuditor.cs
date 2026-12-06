using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Lo único que los servicios necesitan saber de la auditoría: dejar constancia de una acción.
/// Depender de esta interfaz permite probar los servicios con un auditor falso.
/// </summary>
public interface IAuditor
{
    /// <param name="usuario">Usuario que realizó la acción. Si es null se usa el de la sesión actual.</param>
    void Registrar(AccionAuditoria accion, string entidad, int? entidadId, string detalle, string? usuario = null);
}
