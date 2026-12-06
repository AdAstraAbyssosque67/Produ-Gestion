namespace Pro_Gest.Entidades;

/// <summary>Tipo de acción que queda registrada en la auditoría.</summary>
public enum AccionAuditoria
{
    Alta,
    Modificacion,
    Baja,
    InicioSesion,
    InicioSesionFallido,
    CierreSesion,
    CambioContrasena,
    Anulacion,
    Autorizacion
}
