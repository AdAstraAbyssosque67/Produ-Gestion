using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Xunit;

namespace Pro_Gest.Pruebas;

public class FabricaServiciosTests
{
    private static ContenedorServicios CrearYEntrarComoAdministrador()
    {
        var servicios = FabricaServicios.Crear();

        servicios.Autenticacion.IniciarSesion(
            FabricaServicios.UsuarioAdministradorInicial,
            FabricaServicios.ContrasenaAdministradorInicial);

        return servicios;
    }

    [Fact]
    public void Crear_SiembraUnAdministradorQueEntraSinCambiarNada()
    {
        var servicios = FabricaServicios.Crear();

        var resultado = servicios.Autenticacion.IniciarSesion(
            FabricaServicios.UsuarioAdministradorInicial,
            FabricaServicios.ContrasenaAdministradorInicial);

        Assert.True(resultado.EsValido);
        Assert.True(servicios.Sesion.EsAdministrador);
    }

    [Fact]
    public void Crear_SoloExisteLaCuentaDelAdministrador()
    {
        var servicios = FabricaServicios.Crear();

        var cuenta = Assert.Single(servicios.Usuarios.Usuarios);
        Assert.Equal(RolUsuario.Administrador, cuenta.Role);
        Assert.NotEqual(default, cuenta.CreatedAt);
    }

    [Fact]
    public void Crear_SinSesionNadiePuedeCrearCuentas()
    {
        var servicios = FabricaServicios.Crear();

        var resultado = servicios.Usuarios.Crear("ana", "ClaveSegura1", "ClaveSegura1", RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Single(servicios.Usuarios.Usuarios);
    }

    [Fact]
    public void Administrador_PuedeCrearOtraCuentaConSuPropiaContrasena()
    {
        var servicios = CrearYEntrarComoAdministrador();

        var creacion = servicios.Usuarios.Crear("ana", "ClaveDeAna1", "ClaveDeAna1", RolUsuario.Usuario);
        servicios.Autenticacion.CerrarSesion();
        var acceso = servicios.Autenticacion.IniciarSesion("ana", "ClaveDeAna1");

        Assert.True(creacion.EsValido);
        Assert.True(acceso.EsValido);
        Assert.False(servicios.Sesion.EsAdministrador);
    }

    [Fact]
    public void UsuarioSinRolDeAdministrador_NoPuedeCrearCuentas()
    {
        var servicios = CrearYEntrarComoAdministrador();
        servicios.Usuarios.Crear("ana", "ClaveDeAna1", "ClaveDeAna1", RolUsuario.Usuario);
        servicios.Autenticacion.CerrarSesion();
        servicios.Autenticacion.IniciarSesion("ana", "ClaveDeAna1");

        var resultado = servicios.Usuarios.Crear("luis", "ClaveDeLuis1", "ClaveDeLuis1", RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Equal(2, servicios.Usuarios.Usuarios.Count);
    }

    [Fact]
    public void Crear_IncluyeLasCategoriasIniciales()
    {
        var servicios = FabricaServicios.Crear();

        Assert.Equal(4, servicios.Categorias.Categorias.Count);
    }
}
