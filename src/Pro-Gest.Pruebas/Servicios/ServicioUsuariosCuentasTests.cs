using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

// Pruebas de lo que un administrador ve y hace sobre las cuentas: datos, rol y restablecer contraseña.
public class ServicioUsuariosCuentasTests
{
    private const string Contrasena = "ClaveSegura1";

    private readonly RepositorioUsuariosMemoria _repositorio = new();
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioUsuarios _servicio;

    public ServicioUsuariosCuentasTests()
    {
        _servicio = new ServicioUsuarios(_repositorio, _sesion, _auditor);

        // Hay un administrador (Id 1) con la sesión abierta.
        var admin = _repositorio.Agregar(new Usuario { UserName = "admin", Role = RolUsuario.Administrador });
        _sesion.Iniciar(admin);
    }

    private Usuario CrearAna()
    {
        _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);
        return _repositorio.ObtenerPorNombre("ana")!;
    }

    [Fact]
    public void Crear_GuardaLaContrasenaQueElijaElAdministradorYLaFechaDeCreacion()
    {
        var ana = CrearAna();

        Assert.True(HasheadorContrasenas.Verificar(Contrasena, ana.PasswordHash, ana.PasswordSalt));
        Assert.NotEqual(default, ana.CreatedAt);
        Assert.Null(ana.LastLoginAt);
        Assert.Null(ana.PasswordChangedAt);
    }

    [Fact]
    public void RestablecerContrasena_OtroUsuario_PonelaContrasenaNuevaYLaAudita()
    {
        var ana = CrearAna();

        var resultado = _servicio.RestablecerContrasena(ana.Id, "NuevaClave123", "NuevaClave123");

        Assert.True(resultado.EsValido);

        var actualizada = _repositorio.ObtenerPorId(ana.Id)!;
        Assert.True(HasheadorContrasenas.Verificar("NuevaClave123", actualizada.PasswordHash, actualizada.PasswordSalt));
        Assert.False(HasheadorContrasenas.Verificar(Contrasena, actualizada.PasswordHash, actualizada.PasswordSalt));
        Assert.NotNull(actualizada.PasswordChangedAt);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.CambioContrasena);
    }

    [Fact]
    public void RestablecerContrasena_LaAuditoriaNoGuardaLaContrasena()
    {
        var ana = CrearAna();

        _servicio.RestablecerContrasena(ana.Id, "NuevaClave123", "NuevaClave123");

        Assert.DoesNotContain(_auditor.Llamadas, l => l.Detalle.Contains("NuevaClave123"));
    }

    [Fact]
    public void RestablecerContrasena_ElPropioUsuario_DevuelveError()
    {
        var resultado = _servicio.RestablecerContrasena(1, "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
    }

    [Theory]
    [InlineData("corta", "corta")]
    [InlineData("NuevaClave123", "OtraClave123")]
    public void RestablecerContrasena_ContrasenaInvalida_DevuelveErrorYNoCambiaNada(string nueva, string confirmacion)
    {
        var ana = CrearAna();

        var resultado = _servicio.RestablecerContrasena(ana.Id, nueva, confirmacion);

        Assert.False(resultado.EsValido);
        var actual = _repositorio.ObtenerPorId(ana.Id)!;
        Assert.True(HasheadorContrasenas.Verificar(Contrasena, actual.PasswordHash, actual.PasswordSalt));
    }

    [Fact]
    public void RestablecerContrasena_SinSerAdministrador_DevuelveError()
    {
        var ana = CrearAna();
        _sesion.Iniciar(ana);   // Ahora quien tiene la sesión no es administrador.

        var resultado = _servicio.RestablecerContrasena(1, "NuevaClave123", "NuevaClave123");

        Assert.False(resultado.EsValido);
    }

    [Fact]
    public void RestablecerContrasena_UsuarioInexistente_DevuelveError()
    {
        Assert.False(_servicio.RestablecerContrasena(99, "NuevaClave123", "NuevaClave123").EsValido);
    }

    [Fact]
    public void CambiarRol_MismoRolEnElPropioUsuario_NoEsUnError()
    {
        // Elegir su propia fila y guardar sin tocar el rol no debe fallar.
        var resultado = _servicio.CambiarRol(1, RolUsuario.Administrador);

        Assert.True(resultado.EsValido);
        Assert.Equal(RolUsuario.Administrador, _repositorio.ObtenerPorId(1)!.Role);
    }
}
