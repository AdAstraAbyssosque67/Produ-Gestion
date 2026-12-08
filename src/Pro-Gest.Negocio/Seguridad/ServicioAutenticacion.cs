using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Seguridad;

// 
// Inicio y cierre de sesión, y cambios que un usuario hace en su PROPIA cuenta
// (contraseña y nombre de usuario). No crea cuentas: eso lo hace solo un administrador
// desde ServicioUsuarios.
// 
public class ServicioAutenticacion
{
    public const int LongitudMinimaContrasena = ReglasCredenciales.LongitudMinimaContrasena;

    private const string EntidadAuditada = "Usuario";

    // Mensaje único para usuario inexistente y contraseña incorrecta:
    // quien intenta entrar no debe poder averiguar qué usuarios existen.
    private const string MensajeCredencialesInvalidas = "Usuario o contraseña incorrectos.";

    private readonly IRepositorioUsuarios _usuarios;
    private readonly SesionUsuario _sesion;
    private readonly IAuditor _auditor;
    private readonly TimeProvider _reloj;

    // Credencial ficticia: se verifica cuando el usuario no existe, para que la respuesta
    // tarde lo mismo que con un usuario real. Se calcula solo la primera vez que hace falta.
    private readonly Lazy<(string Hash, string Sal)> _credencialFicticia =
        new(() => HasheadorContrasenas.Crear(Guid.NewGuid().ToString()));

    public ServicioAutenticacion(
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

    public ResultadoValidacion IniciarSesion(string usuario, string contrasena)
    {
        string nombre = (usuario ?? string.Empty).Trim();
        var encontrado = _usuarios.ObtenerPorNombre(nombre);

        bool correcto = VerificarCredenciales(encontrado, contrasena ?? string.Empty);

        if (!correcto || encontrado is null)
        {
            _auditor.Registrar(AccionAuditoria.InicioSesionFallido, EntidadAuditada, encontrado?.Id,
                $"Intento fallido con el usuario '{Truncar(nombre, 50)}'",
                nombre.Length == 0 ? "(sin nombre)" : Truncar(nombre, 50));

            return ResultadoValidacion.Fallido(MensajeCredencialesInvalidas);
        }

        // Queda anotado cuándo entró por última vez (lo puede consultar un administrador).
        encontrado.LastLoginAt = Ahora();
        _usuarios.Actualizar(encontrado);

        _sesion.Iniciar(encontrado);
        _auditor.Registrar(AccionAuditoria.InicioSesion, EntidadAuditada, encontrado.Id, "Inicio de sesión correcto");

        return ResultadoValidacion.Exitoso();
    }

    // Cambia la contraseña del usuario que tiene la sesión abierta.
    public ResultadoValidacion CambiarContrasena(string actual, string nueva, string confirmacion)
    {
        var enSesion = _sesion.UsuarioActual;
        if (enSesion is null)
            return ResultadoValidacion.Fallido("Debe iniciar sesión para cambiar la contraseña.");

        var usuario = _usuarios.ObtenerPorId(enSesion.Id);
        if (usuario is null)
            return ResultadoValidacion.Fallido("El usuario ya no existe.");

        if (!HasheadorContrasenas.Verificar(actual ?? string.Empty, usuario.PasswordHash, usuario.PasswordSalt))
            return ResultadoValidacion.Fallido("La contraseña actual es incorrecta.");

        var errores = ReglasCredenciales.ValidarContrasenaNueva(nueva, confirmacion);
        if (errores.Count == 0 && nueva == actual)
            errores.Add("La nueva contraseña debe ser distinta de la actual.");

        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        var (hash, sal) = HasheadorContrasenas.Crear(nueva);
        usuario.PasswordHash = hash;
        usuario.PasswordSalt = sal;
        usuario.PasswordChangedAt = Ahora();
        _usuarios.Actualizar(usuario);

        // En la auditoría solo consta que se cambió, nunca la contraseña.
        _auditor.Registrar(AccionAuditoria.CambioContrasena, EntidadAuditada, usuario.Id, "Contraseña cambiada");

        return ResultadoValidacion.Exitoso();
    }

    // 
    // Cambia el nombre de usuario de quien tiene la sesión abierta. Pide la contraseña actual
    // para confirmar que es el dueño de la cuenta.
    // 
    public ResultadoValidacion CambiarNombreUsuario(string nuevoNombre, string contrasenaActual)
    {
        var enSesion = _sesion.UsuarioActual;
        if (enSesion is null)
            return ResultadoValidacion.Fallido("Debe iniciar sesión para cambiar el nombre de usuario.");

        var usuario = _usuarios.ObtenerPorId(enSesion.Id);
        if (usuario is null)
            return ResultadoValidacion.Fallido("El usuario ya no existe.");

        if (!HasheadorContrasenas.Verificar(contrasenaActual ?? string.Empty, usuario.PasswordHash, usuario.PasswordSalt))
            return ResultadoValidacion.Fallido("La contraseña actual es incorrecta.");

        var errores = ReglasCredenciales.ValidarNombreUsuario(nuevoNombre);
        string nombre = (nuevoNombre ?? string.Empty).Trim();

        if (errores.Count == 0)
        {
            if (string.Equals(usuario.UserName, nombre, StringComparison.Ordinal))
            {
                errores.Add("El nuevo nombre es igual al actual.");
            }
            else
            {
                var otro = _usuarios.ObtenerPorNombre(nombre);
                if (otro is not null && otro.Id != usuario.Id)
                    errores.Add($"Ya existe un usuario llamado '{nombre}'.");
            }
        }

        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        string anterior = usuario.UserName;
        usuario.UserName = nombre;
        _usuarios.Actualizar(usuario);
        _sesion.ActualizarNombre(nombre);

        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, usuario.Id,
            $"Nombre de usuario: '{anterior}' → '{nombre}'");

        return ResultadoValidacion.Exitoso();
    }

    // Cierra la sesión y lo deja en la auditoría. No hace nada si no hay sesión abierta.
    public void CerrarSesion()
    {
        var actual = _sesion.UsuarioActual;
        if (actual is null)
            return;

        _auditor.Registrar(AccionAuditoria.CierreSesion, EntidadAuditada, actual.Id, "Cierre de sesión");
        _sesion.Cerrar();
    }

    private bool VerificarCredenciales(Usuario? usuario, string contrasena)
    {
        if (usuario is null)
        {
            // Se hace el mismo trabajo de hash aunque el usuario no exista.
            var ficticia = _credencialFicticia.Value;
            HasheadorContrasenas.Verificar(contrasena, ficticia.Hash, ficticia.Sal);
            return false;
        }

        return HasheadorContrasenas.Verificar(contrasena, usuario.PasswordHash, usuario.PasswordSalt);
    }

    private DateTime Ahora() => _reloj.GetLocalNow().DateTime;

    private static string Truncar(string texto, int maximo) =>
        texto.Length <= maximo ? texto : texto[..maximo];
}
