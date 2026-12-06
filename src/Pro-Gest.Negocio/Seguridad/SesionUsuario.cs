using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Seguridad;

/// <summary>
/// Usuario que tiene la sesión abierta. Se crea una sola vez y se comparte entre servicios
/// (en lugar de una variable estática global, que dificultaría las pruebas).
/// </summary>
public class SesionUsuario
{
    // Nombre que se registra en la auditoría cuando no hay nadie con sesión abierta.
    private const string UsuarioDelSistema = "sistema";

    public Usuario? UsuarioActual { get; private set; }

    public bool EstaAutenticado => UsuarioActual is not null;

    public bool EsAdministrador => UsuarioActual?.Role == RolUsuario.Administrador;

    /// <summary>True si el usuario entró con una contraseña temporal y debe cambiarla.</summary>
    public bool DebeCambiarContrasena => UsuarioActual?.MustChangePassword == true;

    public string NombreUsuarioActual => UsuarioActual?.UserName ?? UsuarioDelSistema;

    /// <summary>Indica si el rol de quien tiene la sesión puede entrar a una sección.</summary>
    public bool TienePermiso(Permiso permiso) =>
        UsuarioActual is not null && PermisosPorRol.Tiene(UsuarioActual.Role, permiso);

    public void Iniciar(Usuario usuario)
    {
        ArgumentNullException.ThrowIfNull(usuario);

        // Se guarda una copia sin hash ni sal: la sesión no necesita los secretos.
        UsuarioActual = new Usuario
        {
            Id = usuario.Id,
            UserName = usuario.UserName,
            Role = usuario.Role,
            MustChangePassword = usuario.MustChangePassword
        };
    }

    /// <summary>Se llama cuando el usuario ya cambió su contraseña temporal.</summary>
    public void ContrasenaCambiada()
    {
        if (UsuarioActual is not null)
            UsuarioActual.MustChangePassword = false;
    }

    public void Cerrar() => UsuarioActual = null;
}
