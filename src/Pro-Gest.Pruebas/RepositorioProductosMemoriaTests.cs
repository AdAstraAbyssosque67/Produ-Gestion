// src/Pro-Gest.Pruebas/RepositorioProductosMemoriaTests.cs
using System.ComponentModel;
using Pro_Gest.AccesoDatos;
using Pro_Gest.Entidades;
using Xunit;

namespace Pro_Gest.Pruebas;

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

        Assert.Single(_repositorio.Productos);
    }

    [Fact]
    public void Agregar_GuardaUnaCopiaIndependienteDelOriginal()
    {
        var original = CrearProducto();

        var guardado = _repositorio.Agregar(original);
        original.Name = "Modificado después";

        Assert.NotSame(original, guardado);
        Assert.Equal("Laptop", guardado.Name);
    }

    [Fact]
    public void Agregar_NoReutilizaIdsTrasQuitarElUltimo()
    {
        var primero = _repositorio.Agregar(CrearProducto("A"));
        _repositorio.Productos.Remove(primero);

        var segundo = _repositorio.Agregar(CrearProducto("B"));

        Assert.Equal(2, segundo.Id);   // Con Count + 1 sería 1: duplicado.
    }

    [Fact]
    public void Agregar_NotificaElCambioALaLista()
    {
        ListChangedType? tipo = null;
        _repositorio.Productos.ListChanged += (_, e) => tipo = e.ListChangedType;

        _repositorio.Agregar(CrearProducto());

        Assert.Equal(ListChangedType.ItemAdded, tipo);
    }

    [Fact]
    public void Agregar_ProductoNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _repositorio.Agregar(null!));
    }
}