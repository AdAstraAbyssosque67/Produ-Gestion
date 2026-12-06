using Pro_Gest.Negocio.Seguridad;
using Xunit;

namespace Pro_Gest.Pruebas.Seguridad;

public class ReglasCredencialesTests
{
    [Theory]
    [InlineData("admin")]
    [InlineData("ana.perez")]
    [InlineData("luis_01")]
    [InlineData("a-b")]
    public void ValidarNombreUsuario_NombreValido_NoDevuelveErrores(string nombre)
    {
        Assert.Empty(ReglasCredenciales.ValidarNombreUsuario(nombre));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]                       // Muy corto.
    [InlineData("usuario con espacios")]
    [InlineData("nombre!")]
    public void ValidarNombreUsuario_NombreInvalido_DevuelveUnError(string? nombre)
    {
        Assert.Single(ReglasCredenciales.ValidarNombreUsuario(nombre));
    }

    [Fact]
    public void ValidarNombreUsuario_NombreDemasiadoLargo_DevuelveUnError()
    {
        var nombre = new string('a', ReglasCredenciales.LongitudMaximaUsuario + 1);

        Assert.Single(ReglasCredenciales.ValidarNombreUsuario(nombre));
    }

    [Fact]
    public void ValidarContrasenaNueva_ContrasenaValida_NoDevuelveErrores()
    {
        Assert.Empty(ReglasCredenciales.ValidarContrasenaNueva("ClaveSegura1", "ClaveSegura1"));
    }

    [Fact]
    public void ValidarContrasenaNueva_LongitudMinima_EsValida()
    {
        var contrasena = new string('a', ReglasCredenciales.LongitudMinimaContrasena);

        Assert.Empty(ReglasCredenciales.ValidarContrasenaNueva(contrasena, contrasena));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1234567")]   // Un carácter menos que el mínimo.
    public void ValidarContrasenaNueva_ContrasenaCorta_DevuelveUnError(string? contrasena)
    {
        Assert.Single(ReglasCredenciales.ValidarContrasenaNueva(contrasena, contrasena));
    }

    [Fact]
    public void ValidarContrasenaNueva_ConfirmacionDistinta_DevuelveUnError()
    {
        Assert.Single(ReglasCredenciales.ValidarContrasenaNueva("ClaveSegura1", "OtraClave123"));
    }
}
