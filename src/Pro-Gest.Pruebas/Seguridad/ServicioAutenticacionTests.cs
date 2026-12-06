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

    private void CrearAdministrador() =>
        Assert.True(_servicio.CrearAdministradorInicial("admin", Contrasena, Contrasena).EsValido);

    [Fact]
    public void HayUsuarios_AlPrincipioEsFalse()
    {
        Assert.False(_servicio.HayUsuarios);
    }

    [Fact]
    public void CrearAdministradorInicial_DatosValidos_CreaAdministradorConContrasenaHasheada()
    {
        var resultado = _servicio.CrearAdministradorInicial("admin", Contrasena, Contrasena);

        Assert.True(resultado.EsValido);
        Assert.True(_servicio.HayUsuarios);

        var usuario = Assert.Single(_usuarios.Items);
        Assert.Equal(RolUsuario.Administrador, usuario.Role);
        Assert.NotEqual(Contrasena, usuario.PasswordHash);
        Assert.False(string.IsNullOrEmpty(usuario.PasswordSalt));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1234567")]   // Un carácter menos que el mínimo.
    public void CrearAdministradorInicial_ContrasenaCorta_DevuelveError(string contrasena)
    {
        var resultado = _servicio.CrearAdministradorInicial("admin", contrasena, contrasena);

        Assert.False(resultado.EsValido);
        Assert.False(_servicio.HayUsuarios);
    }

    [Fact]
    public void CrearAdministradorInicial_ConfirmacionDistinta_DevuelveError()
    {
        var resultado = _servicio.CrearAdministradorInicial("admin", Contrasena, "OtraClave123");

        Assert.False(resultado.EsValido);
        Assert.False(_servicio.HayUsuarios);
    }

    [Theory]
    [InlineData("ab")]                      // Muy corto.
    [InlineData("usuario con espacios")]
    [InlineData("nombre!")]
    public void CrearAdministradorInicial_NombreDeUsuarioInvalido_DevuelveError(string nombre)
    {
        var resultado = _servicio.CrearAdministradorInicial(nombre, Contrasena, Contrasena);

        Assert.False(resultado.EsValido);
        Assert.False(_servicio.HayUsuarios);
    }

    [Fact]
    public void CrearAdministradorInicial_YaExisteUnUsuario_DevuelveError()
    {
        CrearAdministrador();

        var resultado = _servicio.CrearAdministradorInicial("otro", Contrasena, Contrasena);

        Assert.False(resultado.EsValido);
        Assert.Single(_usuarios.Items);
    }

    [Fact]
    public void IniciarSesion_CredencialesCorrectas_AbreLaSesionYLoAudita()
    {
        CrearAdministrador();

        var resultado = _servicio.IniciarSesion("ADMIN", Contrasena);   // Sin distinguir mayúsculas en el usuario.

        Assert.True(resultado.EsValido);
        Assert.True(_sesion.EstaAutenticado);
        Assert.True(_sesion.EsAdministrador);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.InicioSesion);
    }

    [Fact]
    public void IniciarSesion_ContrasenaIncorrecta_NoAbreLaSesionYLoAudita()
    {
        CrearAdministrador();

        var resultado = _servicio.IniciarSesion("admin", "ContrasenaErrada1");

        Assert.False(resultado.EsValido);
        Assert.False(_sesion.EstaAutenticado);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.InicioSesionFallido);
    }

    [Fact]
    public void IniciarSesion_UsuarioInexistente_DaElMismoErrorQueUnaContrasenaIncorrecta()
    {
        CrearAdministrador();

        var errorContrasena = _servicio.IniciarSesion("admin", "ContrasenaErrada1");
        var errorUsuario = _servicio.IniciarSesion("noexiste", Contrasena);

        // El mensaje no debe revelar si el usuario existe o no.
        Assert.False(errorUsuario.EsValido);
        Assert.Equal(errorContrasena.Errores, errorUsuario.Errores);
        Assert.False(_sesion.EstaAutenticado);
    }

    [Fact]
    public void CerrarSesion_ConSesionAbierta_LaCierraYLoAudita()
    {
        CrearAdministrador();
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
        CrearAdministrador();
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
    public void CambiarContrasena_ContrasenaActualIncorrecta_DevuelveErrorYNoCambiaNada()
    {
        CrearAdministrador();
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena("ClaveEquivocada1", "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
        Assert.DoesNotContain(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CambioContrasena);
    }

    [Fact]
    public void CambiarContrasena_ConfirmacionDistinta_DevuelveError()
    {
        CrearAdministrador();
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "OtraClave123");

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void CambiarContrasena_NuevaIgualALaActual_DevuelveError()
    {
        CrearAdministrador();
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, Contrasena, Contrasena);

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void CambiarContrasena_SinSesion_DevuelveError()
    {
        CrearAdministrador();

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
    }
}
