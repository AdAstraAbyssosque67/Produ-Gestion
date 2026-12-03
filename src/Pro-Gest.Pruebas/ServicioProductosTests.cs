// src/Pro-Gest.Pruebas/ServicioProductosTests.cs
using Pro_Gest.AccesoDatos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio;
using Pro_Gest.Negocio.Validacion;
using Xunit;

namespace Pro_Gest.Pruebas;

public class ServicioProductosTests
{
    private readonly ServicioProductos _servicio =
        new(new RepositorioProductosMemoria(), new ValidadorProducto());

    private static Producto CrearProductoValido(string nombre = "Laptop") => new()
    {
        Name = nombre,
        Price = 999.99m,
        Stock = 5,
        Category = "Electrónica"
    };

    [Fact]
    public void Registrar_ProductoValido_LoGuardaConId()
    {
        var resultado = _servicio.Registrar(CrearProductoValido());

        Assert.True(resultado.EsValido);
        var guardado = Assert.Single(_servicio.Productos);
        Assert.Equal(1, guardado.Id);
    }

    [Fact]
    public void Registrar_ProductoInvalido_NoLoGuardaYDevuelveErrores()
    {
        var invalido = CrearProductoValido();
        invalido.Price = 0;

        var resultado = _servicio.Registrar(invalido);

        Assert.False(resultado.EsValido);
        Assert.NotEmpty(resultado.Errores);
        Assert.Empty(_servicio.Productos);
    }

    [Fact]
    public void Registrar_DosProductosValidos_TienenIdsDistintos()
    {
        _servicio.Registrar(CrearProductoValido("A"));
        _servicio.Registrar(CrearProductoValido("B"));

        Assert.Equal(2, _servicio.Productos.Select(p => p.Id).Distinct().Count());
    }

    [Fact]
    public void Registrar_ProductoNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _servicio.Registrar(null!));
    }
}