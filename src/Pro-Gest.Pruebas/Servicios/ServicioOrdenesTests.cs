using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioOrdenesTests
{
    private readonly RepositorioProductosMemoria _productos = new();
    private readonly RepositorioClientesMemoria _clientes = new();
    private readonly RepositorioOrdenesMemoria _repositorioOrdenes = new();
    private readonly SesionUsuario _sesion = new();
    private readonly AuditorFalso _auditor = new();
    private readonly ServicioOrdenes _servicio;

    public ServicioOrdenesTests()
    {
        _servicio = new ServicioOrdenes(_repositorioOrdenes, _productos, _clientes, _sesion, _auditor);

        _clientes.Agregar(Datos.ClienteValido());              // Cliente 1.
        _productos.Agregar(Datos.ProductoValido("Laptop"));    // Producto 1: stock 5, precio 999.99.
        _productos.Agregar(Datos.ProductoValido("Mouse"));     // Producto 2: stock 5, precio 999.99.
    }

    private static LineaOrden Linea(int productoId, int cantidad) =>
        new() { ProductId = productoId, Quantity = cantidad };

    private void IniciarSesion(RolUsuario rol) =>
        _sesion.Iniciar(new Usuario { Id = 10, UserName = "usuario", Role = rol });

    private int StockDe(int productoId) => _productos.ObtenerPorId(productoId)!.Stock;

    [Fact]
    public void Registrar_OrdenValida_LaGuardaDescuentaElStockYLaAudita()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, 2) });

        Assert.True(resultado.EsValido);

        var orden = Assert.Single(_servicio.Ordenes);
        Assert.Equal(EstadoOrden.Completada, orden.Status);
        Assert.Equal(1, orden.CustomerId);
        Assert.Equal("Ana Pérez", orden.CustomerName);
        Assert.Equal(3, StockDe(1));   // 5 - 2

        var llamada = Assert.Single(_auditor.Llamadas);
        Assert.Equal(AccionAuditoria.Alta, llamada.Accion);
    }

    [Fact]
    public void Registrar_VariasLineas_SumaElTotalYDescuentaCadaProducto()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, 2), Linea(2, 1) });

        Assert.True(resultado.EsValido);
        var orden = Assert.Single(_servicio.Ordenes);
        Assert.Equal(2, orden.Lines.Count);
        Assert.Equal(2999.97m, orden.Total);   // 3 x 999.99
        Assert.Equal(3, StockDe(1));
        Assert.Equal(4, StockDe(2));
    }

    [Fact]
    public void Registrar_CopiaElNombreYElPrecioDelProductoEnESaFecha()
    {
        _servicio.Registrar(1, new[] { Linea(1, 1) });

        // El precio del producto cambia después de la venta.
        var producto = _productos.ObtenerPorId(1)!;
        producto.Price = 1m;
        _productos.Actualizar(producto);

        var linea = Assert.Single(_servicio.Ordenes[0].Lines);
        Assert.Equal("Laptop", linea.ProductName);
        Assert.Equal(999.99m, linea.UnitPrice);
    }

    [Fact]
    public void Registrar_StockInsuficiente_NoGuardaNiDescuentaNiAudita()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, 6) });

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
        Assert.Equal(5, StockDe(1));
        Assert.Empty(_auditor.Llamadas);
    }

    [Fact]
    public void Registrar_MismoProductoEnDosLineas_SumaLasCantidadesParaValidarElStock()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, 3), Linea(1, 3) });   // 6 > 5

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
        Assert.Equal(5, StockDe(1));
    }

    [Fact]
    public void Registrar_UnaLineaSinStockYOtraValida_NoDescuentaNada()
    {
        // La orden no queda a medias: si una línea falla, ninguna se aplica.
        var resultado = _servicio.Registrar(1, new[] { Linea(2, 1), Linea(1, 99) });

        Assert.False(resultado.EsValido);
        Assert.Equal(5, StockDe(2));
        Assert.Empty(_servicio.Ordenes);
    }

    [Fact]
    public void Registrar_SinLineas_DevuelveError()
    {
        var resultado = _servicio.Registrar(1, Array.Empty<LineaOrden>());

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
    }

    [Fact]
    public void Registrar_ClienteInexistente_DevuelveError()
    {
        var resultado = _servicio.Registrar(99, new[] { Linea(1, 1) });

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
        Assert.Equal(5, StockDe(1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Registrar_CantidadCeroONegativa_DevuelveError(int cantidad)
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, cantidad) });

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
    }

    [Fact]
    public void Registrar_ProductoInexistente_DevuelveError()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(99, 1) });

        Assert.False(resultado.EsValido);
        Assert.Empty(_servicio.Ordenes);
    }

    [Fact]
    public void Registrar_StockExactamenteIgualALaCantidad_EsValido()
    {
        var resultado = _servicio.Registrar(1, new[] { Linea(1, 5) });   // Valor límite.

        Assert.True(resultado.EsValido);
        Assert.Equal(0, StockDe(1));
    }

    [Fact]
    public void Registrar_LineasNull_LanzaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _servicio.Registrar(1, null!));
    }

    [Fact]
    public void Anular_ComoAdministrador_DevuelveElStockYMarcaLaOrdenComoAnulada()
    {
        _servicio.Registrar(1, new[] { Linea(1, 2) });
        IniciarSesion(RolUsuario.Administrador);

        var resultado = _servicio.Anular(1, "Error de digitación");

        Assert.True(resultado.EsValido);
        Assert.Equal(EstadoOrden.Anulada, _servicio.Ordenes[0].Status);
        Assert.Equal(5, StockDe(1));
        Assert.Contains(_auditor.Llamadas, l => l.Accion == AccionAuditoria.Anulacion);
    }

    [Fact]
    public void Anular_SinSerAdministrador_DevuelveErrorYNoCambiaNada()
    {
        _servicio.Registrar(1, new[] { Linea(1, 2) });
        IniciarSesion(RolUsuario.Usuario);

        var resultado = _servicio.Anular(1, "motivo");

        Assert.False(resultado.EsValido);
        Assert.Equal(EstadoOrden.Completada, _servicio.Ordenes[0].Status);
        Assert.Equal(3, StockDe(1));
    }

    [Fact]
    public void Anular_OrdenYaAnulada_DevuelveErrorYNoDevuelveElStockDosVeces()
    {
        _servicio.Registrar(1, new[] { Linea(1, 2) });
        IniciarSesion(RolUsuario.Administrador);
        _servicio.Anular(1, "motivo");

        var resultado = _servicio.Anular(1, "otra vez");

        Assert.False(resultado.EsValido);
        Assert.Equal(5, StockDe(1));
    }

    [Fact]
    public void Anular_OrdenInexistente_DevuelveError()
    {
        IniciarSesion(RolUsuario.Administrador);

        Assert.False(_servicio.Anular(99, "motivo").EsValido);
    }
}
