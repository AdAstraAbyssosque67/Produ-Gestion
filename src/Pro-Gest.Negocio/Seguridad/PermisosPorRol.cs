using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Seguridad;

/// <summary>
/// Tabla única de qué puede hacer cada rol. Para dar o quitar acceso a un rol,
/// o para crear un rol nuevo, solo hay que cambiar esta tabla.
/// </summary>
public static class PermisosPorRol
{
    private static readonly Dictionary<RolUsuario, HashSet<Permiso>> Tabla = new()
    {
        // El administrador entra a todo.
        [RolUsuario.Administrador] = new HashSet<Permiso>(Enum.GetValues<Permiso>()),

        // El usuario opera el negocio, pero no administra el sistema ni ve la auditoría.
        [RolUsuario.Usuario] = new HashSet<Permiso>
        {
            Permiso.VerPanel,
            Permiso.GestionarOrdenes,
            Permiso.GestionarClientes,
            Permiso.GestionarProductos,
            Permiso.GestionarCategorias,
            Permiso.VerAutorizaciones,
            Permiso.VerReportes
        }
    };

    public static bool Tiene(RolUsuario rol, Permiso permiso) =>
        Tabla.TryGetValue(rol, out var permisos) && permisos.Contains(permiso);
}
