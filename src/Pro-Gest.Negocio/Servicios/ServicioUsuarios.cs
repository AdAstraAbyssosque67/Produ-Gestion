using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Gestión de usuarios y roles. Es la ÚNICA forma de crear cuentas y solo un administrador puede usarla:
/// la regla vive aquí (y no solo en el menú) para que ninguna pantalla pueda saltársela.
/// </summary>
public class ServicioUsuarios
{
    private const string EntidadAuditada = "Usuario";

    private readonly IRepositorioUsuarios _usuarios;
    private readonly SesionUsuario _sesion;
    private readonly IAuditor _auditor;

    public ServicioUsuarios(IRepositorioUsuarios usuarios, SesionUsuario sesion, IAuditor auditor)
    {
        ArgumentNullException.ThrowIfNull(usuarios);
        ArgumentNullException.ThrowIfNull(sesion);
        ArgumentNullException.ThrowIfNull(auditor);

        _usuarios = usuarios;
        _sesion = sesion;
        _auditor = auditor;
    }

    /// <summary>Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.</summary>
    public BindingList<Usuario> Usuarios => _usuarios.Items;

    /// <summary>
    /// Crea una cuenta con una contraseña temporal: el usuario deberá cambiarla la primera vez que entre.
    /// </summary>
    public ResultadoValidacion Crear(string nombreUsuario, string contrasena, string confirmacion, RolUsuario rol)
    {
        var sinPermiso = ExigirAdministrador();
        if (sinPermiso is not null)
            return sinPermiso;

        var errores = ReglasCredenciales.ValidarNombreUsuario(nombreUsuario);
        errores.AddRange(ReglasCredenciales.ValidarContrasenaNueva(contrasena, confirmacion));

        string nombre = (nombreUsuario ?? string.Empty).Trim();
        if (errores.Count == 0 && _usuarios.ObtenerPorNombre(nombre) is not null)
            errores.Add($"Ya existe un usuario llamado '{nombre}'.");

        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        var (hash, sal) = HasheadorContrasenas.Crear(contrasena);
        var creado = _usuarios.Agregar(new Usuario
        {
            UserName = nombre,
            PasswordHash = hash,
            PasswordSalt = sal,
            Role = rol,
            MustChangePassword = true
        });

        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, creado.Id,
            $"Usuario '{nombre}' con rol {rol} (contraseña temporal)");

        return ResultadoValidacion.Exitoso();
    }

    public ResultadoValidacion CambiarRol(int id, RolUsuario nuevoRol)
    {
        var sinPermiso = ExigirAdministrador();
        if (sinPermiso is not null)
            return sinPermiso;

        var usuario = _usuarios.ObtenerPorId(id);
        if (usuario is null)
            return ResultadoValidacion.Fallido("El usuario ya no existe.");

        // Evita que un administrador se quite a sí mismo el acceso.
        if (_sesion.UsuarioActual?.Id == id)
            return ResultadoValidacion.Fallido("No puede cambiar su propio rol.");

        if (usuario.Role == nuevoRol)
            return ResultadoValidacion.Exitoso();

        var anterior = usuario.Role;
        usuario.Role = nuevoRol;
        _usuarios.Actualizar(usuario);

        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, id,
            $"Usuario '{usuario.UserName}': rol {anterior} → {nuevoRol}");

        return ResultadoValidacion.Exitoso();
    }

    public ResultadoValidacion Eliminar(int id)
    {
        var sinPermiso = ExigirAdministrador();
        if (sinPermiso is not null)
            return sinPermiso;

        var usuario = _usuarios.ObtenerPorId(id);
        if (usuario is null)
            return ResultadoValidacion.Fallido("El usuario ya no existe.");

        // Como quien elimina es administrador y no puede eliminarse a sí mismo,
        // siempre queda al menos un administrador.
        if (_sesion.UsuarioActual?.Id == id)
            return ResultadoValidacion.Fallido("No puede eliminar su propio usuario.");

        _usuarios.Eliminar(id);
        _auditor.Registrar(AccionAuditoria.Baja, EntidadAuditada, id, $"Usuario '{usuario.UserName}'");

        return ResultadoValidacion.Exitoso();
    }

    private ResultadoValidacion? ExigirAdministrador() =>
        _sesion.EsAdministrador
            ? null
            : ResultadoValidacion.Fallido("Solo un administrador puede gestionar usuarios.");
}
