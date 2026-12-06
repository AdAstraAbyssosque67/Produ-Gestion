using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;
using Xunit;

namespace Pro_Gest.Pruebas.Validacion;

public class ValidadorCategoriaTests
{
    private readonly RepositorioCategoriasMemoria _repositorio = new();
    private readonly ValidadorCategoria _validador;

    public ValidadorCategoriaTests()
    {
        _repositorio.Agregar(new Categoria { Name = "Hogar" });   // Queda con Id 1.
        _validador = new ValidadorCategoria(_repositorio);
    }

    [Fact]
    public void Validar_CategoriaValida_NoTieneErrores()
    {
        var resultado = _validador.Validar(new Categoria { Name = "Ropa", Description = "Prendas de vestir" });

        Assert.True(resultado.EsValido);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_NombreVacio_DevuelveUnError(string? nombre)
    {
        var resultado = _validador.Validar(new Categoria { Name = nombre! });

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_NombreDuplicadoSinDistinguirMayusculas_DevuelveUnError()
    {
        var resultado = _validador.Validar(new Categoria { Name = "HOGAR" });

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_EditarSinCambiarElNombre_NoChocaConsigoMisma()
    {
        // La categoría 1 ("Hogar") se edita y conserva su nombre: no es un duplicado.
        var resultado = _validador.Validar(new Categoria { Id = 1, Name = "hogar", Description = "Nueva descripción" });

        Assert.True(resultado.EsValido);
    }

    [Fact]
    public void Validar_NombreDemasiadoLargo_DevuelveUnError()
    {
        var nombre = new string('a', ValidadorCategoria.LongitudMaximaNombre + 1);

        var resultado = _validador.Validar(new Categoria { Name = nombre });

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_DescripcionDemasiadoLarga_DevuelveUnError()
    {
        var descripcion = new string('a', ValidadorCategoria.LongitudMaximaDescripcion + 1);

        var resultado = _validador.Validar(new Categoria { Name = "Ropa", Description = descripcion });

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_CategoriaNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _validador.Validar(null!));
    }
}
