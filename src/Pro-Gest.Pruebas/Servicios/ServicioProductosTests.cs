using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Negocio.Validacion;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioProductosTests
{
    private readonly RepositorioOrdenesMemoria _ordenes = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioProductos _servicio;

    public ServicioProductosTests()
    {
        var categorias = Datos.CategoriasConDatos("Electrónica", "Hogar");
        _servicio = new ServicioProductos(
            new RepositorioProductosMemoria(), new ValidadorProducto(categorias), _ordenes, _auditor);
    }

    [Fact]
    public void Registrar_ProductoValido_LoGuardaConIdYLoAudita()
    {
        var resultado = _servicio.Registrar(Datos.ProductoValido());

        Assert.True(resultado.EsValido);
        var guardado = Assert.Single(_servicio.Productos);
        Assert.Equal(1, guardado.Id);

        var llamada = Assert.Single(_auditor.Llamadas);
        Assert.Equal(AccionAuditoria.Alta, llamada.Accion);
        Assert.Equal(1, llamada.EntidadId);
    }

    [Fact]
    public void Registrar_ProductoInvalido_NoLoGuardaNiLoAudita()
    {
        var invalido = Datos.ProductoValido();
        invalido.Price = 0;

        var resultado = _servicio.Registrar(invalido);

        Assert.False(resultado.EsValido);
        Assert.NotEmpty(resultado.Errores);
        Assert.Empty(_servicio.Productos);
        Assert.Empty(_auditor.Llamadas);
    }

    [Fact]
    public void Registrar_NombreConEspacios_GuardaElNombreSinEspaciosSobrantes()
    {
        _servicio.Registrar(Datos.ProductoValido("  Laptop  "));

        Assert.Equal("Laptop", _servicio.Productos[0].Name);
    }

    [Fact]
    public void Registrar_DosProductosValidos_TienenIdsDistintos()
    {
        _servicio.Registrar(Datos.ProductoValido("A"));
        _servicio.Registrar(Datos.ProductoValido("B"));

        Assert.Equal(2, _servicio.Productos.Select(p => p.Id).Distinct().Count());
    }

    [Fact]
    public void Registrar_ProductoNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _servicio.Registrar(null!));
    }

    [Fact]
    public void Actualizar_DatosValidos_CambiaElProductoYLoAudita()
    {
        _servicio.Registrar(Datos.ProductoValido("Laptop"));
        var cambio = Datos.ProductoValido("Laptop Pro", "Hogar");
        cambio.Id = 1;

        var resultado = _servicio.Actualizar(cambio);

        Assert.True(resultado.EsValido);
        Assert.Equal("Laptop Pro", _servicio.Productos[0].Name);
        Assert.Equal("Hogar", _servicio.Productos[0].Category);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }

    [Fact]
    public void Actualizar_DatosInvalidos_NoCambiaNada()
    {
        _servicio.Registrar(Datos.ProductoValido("Laptop"));
        var cambio = Datos.ProductoValido("Laptop Pro");
        cambio.Id = 1;
        cambio.Stock = -1;

        var resultado = _servicio.Actualizar(cambio);

        Assert.False(resultado.EsValido);
        Assert.Equal("Laptop", _servicio.Productos[0].Name);
        Assert.DoesNotContain(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Modificacion);
    }

    [Fact]
    public void Actualizar_ProductoInexistente_DevuelveError()
    {
        var producto = Datos.ProductoValido();
        producto.Id = 99;

        var resultado = _servicio.Actualizar(producto);

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Productos);
    }

    [Fact]
    public void Eliminar_ProductoExistente_LoQuitaYLoAudita()
    {
        _servicio.Registrar(Datos.ProductoValido());

        var resultado = _servicio.Eliminar(1);

        Assert.True(resultado.EsValido);
        Assert.Empty(_servicio.Productos);
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Baja);
    }

    [Fact]
    public void Eliminar_ProductoInexistente_DevuelveError()
    {
        var resultado = _servicio.Eliminar(99);

        Assert.False(resultado.EsValido);
        Assert.Empty(_auditor.Llamadas);
    }

    [Fact]
    public void Eliminar_ProductoQueApareceEnUnaOrden_ElRechazaYNoLoElimina()
    {
        _servicio.Registrar(Datos.ProductoValido());
        _ordenes.Agregar(new OrdenVenta
        {
            Lines = { new LineaOrden { ProductId = 1, Quantity = 1 } }
        });

        var resultado = _servicio.Eliminar(1);

        Assert.False(resultado.EsValido);
        Assert.Single(_servicio.Productos);
    }
}
