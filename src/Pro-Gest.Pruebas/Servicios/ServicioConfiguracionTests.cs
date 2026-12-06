using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioConfiguracionTests
{
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioConfiguracion _servicio;

    public ServicioConfiguracionTests()
    {
        _servicio = new ServicioConfiguracion(_auditor, _sesion);
        _sesion.Iniciar(new Usuario { Id = 1, UserName = "admin", Role = RolUsuario.Administrador });
    }

    [Fact]
    public void ValoresIniciales_SonLosPredeterminados()
    {
        Assert.Equal(ServicioConfiguracion.NombreNegocioPredeterminado, _servicio.NombreNegocio);
        Assert.Equal(ServicioConfiguracion.UmbralStockBajoPredeterminado, _servicio.UmbralStockBajo);
    }

    [Fact]
    public void Guardar_DatosValidos_CambiaLosValoresLosAudita()
    {
        var resultado = _servicio.Guardar("  Mi Tienda  ", 10);

        Assert.True(resultado.EsValido);
        Assert.Equal("Mi Tienda", _servicio.NombreNegocio);
        Assert.Equal(10, _servicio.UmbralStockBajo);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }

    [Fact]
    public void Guardar_DatosValidos_DisparaElEventoCambio()
    {
        bool disparado = false;
        _servicio.Cambio += (_, _) => disparado = true;

        _servicio.Guardar("Mi Tienda", 10);

        Assert.True(disparado);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Guardar_NombreVacio_DevuelveErrorYNoCambiaNada(string nombre)
    {
        var resultado = _servicio.Guardar(nombre, 10);

        Assert.False(resultado.EsValido);
        Assert.Equal(ServicioConfiguracion.NombreNegocioPredeterminado, _servicio.NombreNegocio);
    }

    [Fact]
    public void Guardar_NombreDemasiadoLargo_DevuelveError()
    {
        var nombre = new string('a', ServicioConfiguracion.LongitudMaximaNombre + 1);

        Assert.False(_servicio.Guardar(nombre, 10).EsValido);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(ServicioConfiguracion.UmbralMaximo + 1)]
    public void Guardar_UmbralFueraDeRango_DevuelveError(int umbral)
    {
        var resultado = _servicio.Guardar("Mi Tienda", umbral);

        Assert.False(resultado.EsValido);
        Assert.Equal(ServicioConfiguracion.UmbralStockBajoPredeterminado, _servicio.UmbralStockBajo);
    }

    [Fact]
    public void Guardar_UmbralCero_EsValido()
    {
        Assert.True(_servicio.Guardar("Mi Tienda", 0).EsValido);   // Valor límite.
    }

    [Fact]
    public void Guardar_SinSerAdministrador_DevuelveErrorYNoCambiaNada()
    {
        _sesion.Iniciar(new Usuario { Id = 2, UserName = "luis", Role = RolUsuario.Usuario });

        var resultado = _servicio.Guardar("Mi Tienda", 10);

        Assert.False(resultado.EsValido);
        Assert.Equal(ServicioConfiguracion.NombreNegocioPredeterminado, _servicio.NombreNegocio);
    }
}
