using System.ComponentModel;
using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Xunit;

namespace Pro_Gest.Pruebas.Memoria;

public class RepositorioProductosMemoriaTests
{
    private readonly RepositorioProductosMemoria _repositorio = new();

    private static Producto CrearProducto(string nombre = "Laptop") => new()
    {
        Name = nombre,
        Price = 10m,
        Stock = 1,
        Category = "Hogar"
    };

    [Fact]
    public void Agregar_AsignaIdsConsecutivos()
    {
        var primero = _repositorio.Agregar(CrearProducto("A"));
        var segundo = _repositorio.Agregar(CrearProducto("B"));

        Assert.Equal(1, primero.Id);
        Assert.Equal(2, segundo.Id);
    }

    [Fact]
    public void Agregar_AgregaElProductoALaLista()
    {
        _repositorio.Agregar(CrearProducto());

        Assert.Single(_repositorio.Items);
    }

    [Fact]
    public void Agregar_GuardaUnaCopiaIndependienteDelOriginal()
    {
        var original = CrearProducto();

        var guardado = _repositorio.Agregar(original);
        original.Name = "Modificado después";

        Assert.NotSame(original, guardado);
        Assert.Equal("Laptop", _repositorio.Items[0].Name);
    }

    [Fact]
    public void Agregar_NoReutilizaIdsTrasEliminarElUltimo()
    {
        var primero = _repositorio.Agregar(CrearProducto("A"));
        _repositorio.Eliminar(primero.Id);

        var segundo = _repositorio.Agregar(CrearProducto("B"));

        Assert.Equal(2, segundo.Id);   // Con Count + 1 sería 1: duplicado.
    }

    [Fact]
    public void Agregar_NotificaElCambioALaLista()
    {
        ListChangedType? tipo = null;
        _repositorio.Items.ListChanged += (_, e) => tipo = e.ListChangedType;

        _repositorio.Agregar(CrearProducto());

        Assert.Equal(ListChangedType.ItemAdded, tipo);
    }

    [Fact]
    public void Agregar_ProductoNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _repositorio.Agregar(null!));
    }

    [Fact]
    public void Actualizar_ReemplazaLosDatosYNotificaElCambio()
    {
        var guardado = _repositorio.Agregar(CrearProducto("A"));
        ListChangedType? tipo = null;
        _repositorio.Items.ListChanged += (_, e) => tipo = e.ListChangedType;

        guardado.Name = "Nuevo nombre";
        bool actualizado = _repositorio.Actualizar(guardado);

        Assert.True(actualizado);
        Assert.Equal("Nuevo nombre", _repositorio.Items[0].Name);
        Assert.Equal(ListChangedType.ItemChanged, tipo);
    }

    [Fact]
    public void Actualizar_IdInexistente_DevuelveFalse()
    {
        var producto = CrearProducto();
        producto.Id = 99;

        Assert.False(_repositorio.Actualizar(producto));
    }

    [Fact]
    public void Eliminar_QuitaElProducto()
    {
        var guardado = _repositorio.Agregar(CrearProducto());

        Assert.True(_repositorio.Eliminar(guardado.Id));
        Assert.Empty(_repositorio.Items);
    }

    [Fact]
    public void Eliminar_IdInexistente_DevuelveFalse()
    {
        Assert.False(_repositorio.Eliminar(99));
    }

    [Fact]
    public void ObtenerPorId_DevuelveUnaCopiaQueNoAlteraElAlmacen()
    {
        var guardado = _repositorio.Agregar(CrearProducto());

        var copia = _repositorio.ObtenerPorId(guardado.Id);
        Assert.NotNull(copia);
        copia!.Name = "Cambiado fuera del repositorio";

        Assert.Equal("Laptop", _repositorio.Items[0].Name);
    }

    [Fact]
    public void ObtenerPorId_IdInexistente_DevuelveNull()
    {
        Assert.Null(_repositorio.ObtenerPorId(99));
    }
}
