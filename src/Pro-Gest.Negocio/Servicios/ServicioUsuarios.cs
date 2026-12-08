using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

// 
// Gestión de usuarios y roles. Es la ÚNICA forma de crear cuentas y solo un administrador puede usarla:
// la regla vive aquí (y no solo en el menú) para que ninguna pantalla pueda saltársela.
// Un administrador puede ver los datos de las cuentas (nombre, rol, fechas) y restablecer una contraseña,
// pero nunca leerla: solo se guarda su hash.
// 
public class ServicioUsuarios
{
    private const string EntidadAuditada = "Usuario";

    private readonly IRepositorioUsuarios _usuarios;
    private readonly SesionUsuario _sesion;
    private readonly IAuditor _auditor;
    private readonly TimeProvider _reloj;

    public ServicioUsuarios(
        IRepositorioUsuarios usuarios,
        SesionUsuario sesion,
        IAuditor auditor,
        TimeProvider? reloj = null)
    {
        ArgumentNullException.ThrowIfNull(usuarios);
        ArgumentNullException.ThrowIfNull(sesion);
        ArgumentNullException.ThrowIfNull(auditor);

        _usuarios = usuarios;
        _sesion = sesion;
        _auditor = auditor;
        _reloj = reloj ?? TimeProvider.System;
    }

    // Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.
    public BindingList<Usuario> Usuarios => _usuarios.Items;

    // Crea una cuenta con el nombre, la contraseña y el rol que decide el administrador.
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
            CreatedAt = Ahora()
        });

        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, creado.Id, $"Usuario '{nombre}' con rol {rol}");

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

        // Sin cambio de rol no hay nada que hacer (tampoco es un error).
        if (usuario.Role == nuevoRol)
            return ResultadoValidacion.Exitoso();

        // Evita que un administrador se quite a sí mismo el acceso.
        if (_sesion.UsuarioActual?.Id == id)
            return ResultadoValidacion.Fallido("No puede cambiar su propio rol.");

        var anterior = usuario.Role;
        usuario.Role = nuevoRol;
        _usuarios.Actualizar(usuario);

        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, id,
            $"Usuario '{usuario.UserName}': rol {anterior} → {nuevoRol}");

        return ResultadoValidacion.Exitoso();
    }

    // 
    // Pone una contraseña nueva a la cuenta de OTRO usuario (por ejemplo, si la olvidó).
    // Para la contraseña propia se usa "Cambiar contraseña", que pide la actual.
    // 
    public ResultadoValidacion RestablecerContrasena(int id, string nueva, string confirmacion)
    {
        var sinPermiso = ExigirAdministrador();
        if (sinPermiso is not null)
            return sinPermiso;

        var usuario = _usuarios.ObtenerPorId(id);
        if (usuario is null)
            return ResultadoValidacion.Fallido("El usuario ya no existe.");

        if (_sesion.UsuarioActual?.Id == id)
        {
            return ResultadoValidacion.Fallido(
                "Para cambiar su propia contraseña use «Cambiar contraseña» en el menú de su cuenta.");
        }

        var errores = ReglasCredenciales.ValidarContrasenaNueva(nueva, confirmacion);
        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        var (hash, sal) = HasheadorContrasenas.Crear(nueva);
        usuario.PasswordHash = hash;
        usuario.PasswordSalt = sal;
        usuario.PasswordChangedAt = Ahora();
        _usuarios.Actualizar(usuario);

        // En la auditoría consta el restablecimiento, nunca la contraseña.
        _auditor.Registrar(AccionAuditoria.CambioContrasena, EntidadAuditada, id,
            $"Contraseña de '{usuario.UserName}' restablecida por un administrador");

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

    private DateTime Ahora() => _reloj.GetLocalNow().DateTime;

    private ResultadoValidacion? ExigirAdministrador() =>
        _sesion.EsAdministrador
            ? null
            : ResultadoValidacion.Fallido("Solo un administrador puede gestionar usuarios.");
}
