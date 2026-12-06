using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Validacion;

public class ValidadorClienteTests
{
    private readonly RepositorioClientesMemoria _repositorio = new();
    private readonly ValidadorCliente _validador;

    public ValidadorClienteTests()
    {
        _repositorio.Agregar(Datos.ClienteValido("Ana Pérez", "DOC-001"));   // Queda con Id 1.
        _validador = new ValidadorCliente(_repositorio);
    }

    [Fact]
    public void Validar_ClienteValido_NoTieneErrores()
    {
        var resultado = _validador.Validar(Datos.ClienteValido("Luis Gómez", "DOC-002"));

        Assert.True(resultado.EsValido);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_NombreVacio_DevuelveUnError(string? nombre)
    {
        var cliente = Datos.ClienteValido("x", "DOC-002");
        cliente.Name = nombre!;

        var resultado = _validador.Validar(cliente);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_DocumentoVacio_DevuelveUnError(string? documento)
    {
        var cliente = Datos.ClienteValido("Luis Gómez", "x");
        cliente.Document = documento!;

        var resultado = _validador.Validar(cliente);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_DocumentoDuplicado_DevuelveUnError()
    {
        var resultado = _validador.Validar(Datos.ClienteValido("Luis Gómez", "doc-001"));

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_EditarConservandoElDocumento_NoChocaConsigoMismo()
    {
        var cliente = Datos.ClienteValido("Ana P. Pérez", "DOC-001");
        cliente.Id = 1;

        Assert.True(_validador.Validar(cliente).EsValido);
    }

    [Theory]
    [InlineData("sin-arroba")]
    [InlineData("a@b")]
    [InlineData("a b@c.com")]
    [InlineData("@c.com")]
    [InlineData("x@.com")]
    [InlineData("x@y@z.com")]
    public void Validar_CorreoConFormatoInvalido_DevuelveUnError(string correo)
    {
        var cliente = Datos.ClienteValido("Luis Gómez", "DOC-002");
        cliente.Email = correo;

        var resultado = _validador.Validar(cliente);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_CorreoYTelefonoVacios_EsValido()
    {
        var cliente = Datos.ClienteValido("Luis Gómez", "DOC-002");
        cliente.Email = "";
        cliente.Phone = "";

        Assert.True(_validador.Validar(cliente).EsValido);
    }

    [Fact]
    public void Validar_ClienteNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _validador.Validar(null!));
    }
}
