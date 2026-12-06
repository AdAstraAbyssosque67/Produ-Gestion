using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Seguridad;

public class ServicioAutenticacionTests
{
    private const string Contrasena = "ClaveSegura1";

    private readonly RepositorioUsuariosMemoria _usuarios = new();
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioAutenticacion _servicio;

    public ServicioAutenticacionTests()
    {
        _servicio = new ServicioAutenticacion(_usuarios, _sesion, _auditor);
    }

    // Las cuentas las crea un administrador; aquí se agregan directo al repositorio.
    private void CrearUsuario(string nombre, RolUsuario rol, bool contrasenaTemporal = false)
    {
        var (hash, sal) = HasheadorContrasenas.Crear(Contrasena);
        _usuarios.Agregar(new Usuario
        {
            UserName = nombre,
            PasswordHash = hash,
            PasswordSalt = sal,
            Role = rol,
            MustChangePassword = contrasenaTemporal
        });
    }

    [Fact]
    public void IniciarSesion_CredencialesCorrectas_AbreLaSesionYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);

        var resultado = _servicio.IniciarSesion("ADMIN", Contrasena);   // Sin distinguir mayúsculas en el usuario.

        Assert.True(resultado.EsValido);
        Assert.True(_sesion.EstaAutenticado);
        Assert.True(_sesion.EsAdministrador);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.InicioSesion);
    }

    [Fact]
    public void IniciarSesion_ContrasenaIncorrecta_NoAbreLaSesionYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);

        var resultado = _servicio.IniciarSesion("admin", "ContrasenaErrada1");

        Assert.False(resultado.EsValido);
        Assert.False(_sesion.EstaAutenticado);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.InicioSesionFallido);
    }

    [Fact]
    public void IniciarSesion_UsuarioInexistente_DaElMismoErrorQueUnaContrasenaIncorrecta()
    {
        CrearUsuario("admin", RolUsuario.Administrador);

        var errorContrasena = _servicio.IniciarSesion("admin", "ContrasenaErrada1");
        var errorUsuario = _servicio.IniciarSesion("noexiste", Contrasena);

        // El mensaje no debe revelar si el usuario existe o no.
        Assert.False(errorUsuario.EsValido);
        Assert.Equal(errorContrasena.Errores, errorUsuario.Errores);
        Assert.False(_sesion.EstaAutenticado);
    }

    [Fact]
    public void IniciarSesion_UsuarioConRolUsuario_NoEsAdministrador()
    {
        CrearUsuario("ana", RolUsuario.Usuario);

        _servicio.IniciarSesion("ana", Contrasena);

        Assert.True(_sesion.EstaAutenticado);
        Assert.False(_sesion.EsAdministrador);
    }

    [Fact]
    public void IniciarSesion_CuentaConContrasenaTemporal_MarcaQueDebeCambiarla()
    {
        CrearUsuario("ana", RolUsuario.Usuario, contrasenaTemporal: true);

        _servicio.IniciarSesion("ana", Contrasena);

        Assert.True(_sesion.DebeCambiarContrasena);
    }

    [Fact]
    public void IniciarSesion_CuentaConContrasenaPropia_NoExigeCambio()
    {
        CrearUsuario("ana", RolUsuario.Usuario);

        _servicio.IniciarSesion("ana", Contrasena);

        Assert.False(_sesion.DebeCambiarContrasena);
    }

    [Fact]
    public void CerrarSesion_ConSesionAbierta_LaCierraYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        _servicio.CerrarSesion();

        Assert.False(_sesion.EstaAutenticado);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CierreSesion);
    }

    [Fact]
    public void CerrarSesion_SinSesion_NoHaceNadaNiAudita()
    {
        _servicio.CerrarSesion();

        Assert.DoesNotContain(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CierreSesion);
    }

    [Fact]
    public void CambiarContrasena_DatosValidos_ActualizaLaContrasenaYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "NuevaClave123");

        Assert.True(resultado.EsValido);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CambioContrasena);

        // La contraseña nueva funciona y la vieja ya no.
        _servicio.CerrarSesion();
        Assert.True(_servicio.IniciarSesion("admin", "NuevaClave123").EsValido);
        _servicio.CerrarSesion();
        Assert.False(_servicio.IniciarSesion("admin", Contrasena).EsValido);
    }

    [Fact]
    public void CambiarContrasena_ConContrasenaTemporal_QuitaLaObligacionDeCambiarla()
    {
        CrearUsuario("ana", RolUsuario.Usuario, contrasenaTemporal: true);
        _servicio.IniciarSesion("ana", Contrasena);
        Assert.True(_sesion.DebeCambiarContrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "NuevaClave123");

        Assert.True(resultado.EsValido);
        Assert.False(_sesion.DebeCambiarContrasena);

        // En el próximo inicio de sesión ya no se le pide cambiarla otra vez.
        _servicio.CerrarSesion();
        _servicio.IniciarSesion("ana", "NuevaClave123");
        Assert.False(_sesion.DebeCambiarContrasena);
    }

    [Fact]
    public void CambiarContrasena_ContrasenaActualIncorrecta_DevuelveErrorYNoCambiaNada()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena("ClaveEquivocada1", "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
        Assert.DoesNotContain(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CambioContrasena);
    }

    [Fact]
    public void CambiarContrasena_ConfirmacionDistinta_DevuelveError()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "OtraClave123");

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void CambiarContrasena_NuevaIgualALaActual_DevuelveError()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, Contrasena, Contrasena);

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void CambiarContrasena_SinSesion_DevuelveError()
    {
        CrearUsuario("admin", RolUsuario.Administrador);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
    }
}
