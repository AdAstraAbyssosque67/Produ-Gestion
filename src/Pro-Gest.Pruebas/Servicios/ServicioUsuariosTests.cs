using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioUsuariosTests
{
    private const string Contrasena = "ClaveSegura1";

    private readonly RepositorioUsuariosMemoria _repositorio = new();
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioUsuarios _servicio;

    public ServicioUsuariosTests()
    {
        _servicio = new ServicioUsuarios(_repositorio, _sesion, _auditor);

        // Hay un administrador (Id 1) con la sesión abierta.
        var admin = _repositorio.Agregar(new Usuario { UserName = "admin", Role = RolUsuario.Administrador });
        _sesion.Iniciar(admin);
    }

    [Fact]
    public void Crear_DatosValidos_CreaElUsuarioConContrasenaHasheadaYLoAudita()
    {
        var resultado = _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);

        Assert.True(resultado.EsValido);
        var ana = _repositorio.ObtenerPorNombre("ana");
        Assert.NotNull(ana);
        Assert.Equal(RolUsuario.Usuario, ana!.Role);
        Assert.NotEqual(Contrasena, ana.PasswordHash);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Alta);
    }

    [Fact]
    public void Crear_SinSerAdministrador_DevuelveError()
    {
        _sesion.Iniciar(new Usuario { Id = 5, UserName = "luis", Role = RolUsuario.Usuario });

        var resultado = _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    public void Crear_NombreDuplicadoSinDistinguirMayusculas_DevuelveError()
    {
        var resultado = _servicio.Crear("ADMIN", Contrasena, Contrasena, RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    public void Crear_ContrasenaCorta_DevuelveError()
    {
        var resultado = _servicio.Crear("ana", "corta", "corta", RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    public void CambiarRol_OtroUsuario_CambiaElRolYLoAudita()
    {
        _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);
        var ana = _repositorio.ObtenerPorNombre("ana")!;

        var resultado = _servicio.CambiarRol(ana.Id, RolUsuario.Administrador);

        Assert.True(resultado.EsValido);
        Assert.Equal(RolUsuario.Administrador, _repositorio.ObtenerPorId(ana.Id)!.Role);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }

    [Fact]
    public void CambiarRol_ElPropioUsuario_DevuelveError()
    {
        var resultado = _servicio.CambiarRol(1, RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Equal(RolUsuario.Administrador, _repositorio.ObtenerPorId(1)!.Role);
    }

    [Fact]
    public void CambiarRol_UsuarioInexistente_DevuelveError()
    {
        Assert.False(_servicio.CambiarRol(99, RolUsuario.Usuario).EsValido);
    }

    [Fact]
    public void Eliminar_OtroUsuario_LoQuitaYLoAudita()
    {
        _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);
        var ana = _repositorio.ObtenerPorNombre("ana")!;

        var resultado = _servicio.Eliminar(ana.Id);

        Assert.True(resultado.EsValido);
        Assert.Null(_repositorio.ObtenerPorNombre("ana"));
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Baja);
    }

    [Fact]
    public void Eliminar_ElPropioUsuario_DevuelveError()
    {
        var resultado = _servicio.Eliminar(1);

        Assert.False(resultado.EsValido);
        Assert.Single(_repositorio.Items);
    }

    [Fact]
    public void Eliminar_SinSerAdministrador_DevuelveError()
    {
        _servicio.Crear("ana", Contrasena, Contrasena, RolUsuario.Usuario);
        var ana = _repositorio.ObtenerPorNombre("ana")!;
        _sesion.Iniciar(ana);   // Ahora quien tiene la sesión no es administrador.

        var resultado = _servicio.Eliminar(1);

        Assert.False(resultado.EsValido);
        Assert.Equal(2, _repositorio.Items.Count);
    }
}
