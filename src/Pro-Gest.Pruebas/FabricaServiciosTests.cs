using Pro_Gest.Negocio;
using Xunit;

namespace Pro_Gest.Pruebas;

public class FabricaServiciosTests
{
    [Fact]
    public void Crear_SiembraUnAdministradorConContrasenaTemporal()
    {
        var servicios = FabricaServicios.Crear();

        var resultado = servicios.Autenticacion.IniciarSesion(
            FabricaServicios.UsuarioAdministradorInicial,
            FabricaServicios.ContrasenaAdministradorInicial);

        Assert.True(resultado.EsValido);
        Assert.True(servicios.Sesion.EsAdministrador);
        Assert.True(servicios.Sesion.DebeCambiarContrasena);
    }

    [Fact]
    public void Crear_SoloExisteLaCuentaInicial()
    {
        var servicios = FabricaServicios.Crear();

        Assert.Single(servicios.Usuarios.Usuarios);
    }

    [Fact]
    public void Crear_SinSesionNadiePuedeCrearCuentas()
    {
        var servicios = FabricaServicios.Crear();

        var resultado = servicios.Usuarios.Crear("ana", "ClaveSegura1", "ClaveSegura1", Pro_Gest.Entidades.RolUsuario.Usuario);

        Assert.False(resultado.EsValido);
        Assert.Single(servicios.Usuarios.Usuarios);
    }

    [Fact]
    public void Crear_IncluyeLasCategoriasIniciales()
    {
        var servicios = FabricaServicios.Crear();

        Assert.Equal(4, servicios.Categorias.Categorias.Count);
    }
}
