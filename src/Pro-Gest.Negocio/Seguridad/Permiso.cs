namespace Pro_Gest.Negocio.Seguridad;

/// <summary>
/// Permiso para entrar a una sección del sistema. Cada sección del menú exige uno;
/// qué permisos tiene cada rol se define en PermisosPorRol.
/// </summary>
public enum Permiso
{
    VerPanel,
    GestionarOrdenes,
    GestionarClientes,
    GestionarProductos,
    GestionarCategorias,
    VerAutorizaciones,
    VerReportes,
    VerAuditoria,
    GestionarUsuarios,
    GestionarConfiguracion
}
