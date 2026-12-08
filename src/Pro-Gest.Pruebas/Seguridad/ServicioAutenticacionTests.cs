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
    private void CrearUsuario(string nombre, RolUsuario rol)
    {
        var (hash, sal) = HasheadorContrasenas.Crear(Contrasena);
        _usuarios.Agregar(new Usuario
        {
            UserName = nombre,
            PasswordHash = hash,
            PasswordSalt = sal,
            Role = rol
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
    public void IniciarSesion_CredencialesCorrectas_AnotaElUltimoAcceso()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        Assert.Null(_usuarios.ObtenerPorNombre("admin")!.LastLoginAt);

        _servicio.IniciarSesion("admin", Contrasena);

        Assert.NotNull(_usuarios.ObtenerPorNombre("admin")!.LastLoginAt);
    }

    [Fact]
    public void IniciarSesion_ContrasenaIncorrecta_NoAbreLaSesionYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);

        var resultado = _servicio.IniciarSesion("admin", "ContrasenaErrada1");

        Assert.False(resultado.EsValido);
        Assert.False(_sesion.EstaAutenticado);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.InicioSesionFallido);
        Assert.Null(_usuarios.ObtenerPorNombre("admin")!.LastLoginAt);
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

    // ----- Cambiar la propia contraseña -----

    [Fact]
    public void CambiarContrasena_DatosValidos_ActualizaLaContrasenaYLoAudita()
    {
        CrearUsuario("admin", RolUsuario.Administrador);
        _servicio.IniciarSesion("admin", Contrasena);

        var resultado = _servicio.CambiarContrasena(Contrasena, "NuevaClave123", "NuevaClave123");

        Assert.True(resultado.EsValido);
        Assert.NotNull(_usuarios.ObtenerPorNombre("admin")!.PasswordChangedAt);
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

    // ----- Cambiar el propio nombre de usuario -----

    [Fact]
    public void CambiarNombreUsuario_DatosValidos_CambiaElNombreActualizaLaSesionYLoAudita()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        var resultado = _servicio.CambiarNombreUsuario("ana.perez", Contrasena);

        Assert.True(resultado.EsValido);
        Assert.Equal("ana.perez", _sesion.NombreUsuarioActual);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);

        // El nombre nuevo sirve para entrar y el viejo ya no existe.
        _servicio.CerrarSesion();
        Assert.True(_servicio.IniciarSesion("ana.perez", Contrasena).EsValido);
        _servicio.CerrarSesion();
        Assert.False(_servicio.IniciarSesion("ana", Contrasena).EsValido);
    }

    [Fact]
    public void CambiarNombreUsuario_ConservaElRolYLaContrasena()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        _servicio.CambiarNombreUsuario("ana.perez", Contrasena);

        var usuario = _usuarios.ObtenerPorNombre("ana.perez")!;
        Assert.Equal(RolUsuario.Usuario, usuario.Role);
        Assert.True(HasheadorContrasenas.Verificar(Contrasena, usuario.PasswordHash, usuario.PasswordSalt));
    }

    [Fact]
    public void CambiarNombreUsuario_ContrasenaIncorrecta_DevuelveErrorYNoCambiaNada()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        var resultado = _servicio.CambiarNombreUsuario("ana.perez", "ClaveEquivocada1");

        Assert.False(resultado.EsValido);
        Assert.Equal("ana", _sesion.NombreUsuarioActual);
    }

    [Fact]
    public void CambiarNombreUsuario_NombreDeOtroUsuario_DevuelveError()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        CrearUsuario("luis", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        var resultado = _servicio.CambiarNombreUsuario("LUIS", Contrasena);

        Assert.False(resultado.EsValido);
        Assert.Equal("ana", _sesion.NombreUsuarioActual);
    }

    [Fact]
    public void CambiarNombreUsuario_MismoNombre_DevuelveError()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        Assert.False(_servicio.CambiarNombreUsuario("ana", Contrasena).EsValido);
    }

    [Fact]
    public void CambiarNombreUsuario_SoloCambiaLasMayusculas_EsValido()
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        // No choca consigo mismo: es el mismo usuario.
        Assert.True(_servicio.CambiarNombreUsuario("Ana", Contrasena).EsValido);
    }

    [Theory]
    [InlineData("ab")]                      // Muy corto.
    [InlineData("usuario con espacios")]
    [InlineData("nombre!")]
    public void CambiarNombreUsuario_NombreInvalido_DevuelveError(string nombre)
    {
        CrearUsuario("ana", RolUsuario.Usuario);
        _servicio.IniciarSesion("ana", Contrasena);

        Assert.False(_servicio.CambiarNombreUsuario(nombre, Contrasena).EsValido);
    }

    [Fact]
    public void CambiarNombreUsuario_SinSesion_DevuelveError()
    {
        CrearUsuario("ana", RolUsuario.Usuario);

        Assert.False(_servicio.CambiarNombreUsuario("ana.perez", Contrasena).EsValido);
    }
}
