namespace Pro_Gest.Entidades;

// Tipo de acción que queda registrada en la auditoría.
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
