using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Validacion;

public class ValidadorProductoTests
{
    private static readonly string[] NombresCategorias = { "Electrónica", "Hogar", "Ropa", "Alimentos" };

    private readonly ValidadorProducto _validador = new(Datos.CategoriasConDatos(NombresCategorias));

    // Producto válido base: cada prueba cambia solo el campo que quiere probar.
    private static Producto CrearProductoValido() => Datos.ProductoValido();

    [Fact]
    public void Validar_ProductoValido_NoTieneErrores()
    {
        var resultado = _validador.Validar(CrearProductoValido());

        Assert.True(resultado.EsValido);
        Assert.Empty(resultado.Errores);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validar_NombreVacio_DevuelveUnError(string? nombre)
    {
        var producto = CrearProductoValido();
        producto.Name = nombre!;

        var resultado = _validador.Validar(producto);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validar_PrecioCeroONegativo_DevuelveUnError(int precio)
    {
        var producto = CrearProductoValido();
        producto.Price = precio;

        var resultado = _validador.Validar(producto);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_PrecioMinimoPositivo_EsValido()
    {
        var producto = CrearProductoValido();
        producto.Price = 0.01m;   // Valor límite: el menor precio aceptable.

        Assert.True(_validador.Validar(producto).EsValido);
    }

    [Fact]
    public void Validar_StockCero_EsValido()
    {
        var producto = CrearProductoValido();
        producto.Stock = 0;   // Valor límite: cero está permitido.

        Assert.True(_validador.Validar(producto).EsValido);
    }

    [Fact]
    public void Validar_StockNegativo_DevuelveUnError()
    {
        var producto = CrearProductoValido();
        producto.Stock = -1;

        var resultado = _validador.Validar(producto);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Juguetes")]   // No está entre las categorías registradas.
    [InlineData("hogar")]      // Distinta capitalización: se rechaza a propósito.
    public void Validar_CategoriaVaciaOInexistente_DevuelveUnError(string? categoria)
    {
        var producto = CrearProductoValido();
        producto.Category = categoria!;

        var resultado = _validador.Validar(producto);

        Assert.False(resultado.EsValido);
        Assert.Single(resultado.Errores);
    }

    [Fact]
    public void Validar_TodasLasCategoriasRegistradas_SonValidas()
    {
        foreach (var categoria in NombresCategorias)
        {
            var producto = CrearProductoValido();
            producto.Category = categoria;

            Assert.True(_validador.Validar(producto).EsValido, $"Categoría rechazada: {categoria}");
        }
    }

    [Fact]
    public void Validar_VariasReglasIncumplidas_ReportaTodosLosErrores()
    {
        var producto = new Producto { Name = "", Price = 0, Stock = -5, Category = "Inexistente" };

        var resultado = _validador.Validar(producto);

        Assert.Equal(4, resultado.Errores.Count);
    }

    [Fact]
    public void Validar_ProductoNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _validador.Validar(null!));
    }
}
