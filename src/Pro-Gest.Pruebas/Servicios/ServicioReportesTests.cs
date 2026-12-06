using Pro_Gest.AccesoDatos.Memoria;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Servicios;
using Pro_Gest.Pruebas.Soporte;
using Xunit;

namespace Pro_Gest.Pruebas.Servicios;

public class ServicioReportesTests
{
    private readonly RepositorioOrdenesMemoria _ordenes = new();
    private readonly RepositorioProductosMemoria _productos = new();
    private readonly SesionUsuario _sesion = new();
    private readonly ServicioConfiguracion _configuracion;
    private readonly ServicioReportes _servicio;

    public ServicioReportesTests()
    {
        _configuracion = new ServicioConfiguracion(new AuditorFalso(), _sesion);
        _servicio = new ServicioReportes(_ordenes, _productos, _configuracion);
        _sesion.Iniciar(new Usuario { Id = 1, UserName = "admin", Role = RolUsuario.Administrador });
    }

    // Agrega una orden de una sola línea cuyo total es precio x cantidad.
    private void AgregarOrden(DateTime fecha, EstadoOrden estado, decimal precio, int cantidad = 1)
    {
        _ordenes.Agregar(new OrdenVenta
        {
            Timestamp = fecha,
            CustomerId = 1,
            CustomerName = "Ana",
            Status = estado,
            Lines = { new LineaOrden { ProductId = 1, ProductName = "Laptop", Quantity = cantidad, UnitPrice = precio } }
        });
    }

    private void AgregarProducto(string nombre, string categoria, int stock, decimal precio = 10m)
    {
        _productos.Agregar(new Producto { Name = nombre, Category = categoria, Stock = stock, Price = precio });
    }

    [Fact]
    public void VentasPorPeriodo_SoloCuentaLasCompletadasDentroDelPeriodo()
    {
        AgregarOrden(new DateTime(2026, 12, 1, 9, 0, 0), EstadoOrden.Completada, 100m);
        AgregarOrden(new DateTime(2026, 12, 1, 15, 0, 0), EstadoOrden.Completada, 50m);
        AgregarOrden(new DateTime(2026, 12, 2, 10, 0, 0), EstadoOrden.Anulada, 999m);      // Anulada: no cuenta.
        AgregarOrden(new DateTime(2026, 12, 10, 10, 0, 0), EstadoOrden.Completada, 30m);   // Fuera del período.

        var resumen = _servicio.VentasPorPeriodo(new DateTime(2026, 12, 1), new DateTime(2026, 12, 5));

        Assert.Equal(2, resumen.Ordenes);
        Assert.Equal(150m, resumen.Total);
        var dia = Assert.Single(resumen.Dias);
        Assert.Equal(new DateTime(2026, 12, 1), dia.Fecha);
        Assert.Equal(2, dia.Ordenes);
    }

    [Fact]
    public void VentasPorPeriodo_IncluyeLosDosExtremosCompletos()
    {
        AgregarOrden(new DateTime(2026, 12, 1, 0, 0, 0), EstadoOrden.Completada, 10m);     // Primer instante del primer día.
        AgregarOrden(new DateTime(2026, 12, 5, 23, 59, 0), EstadoOrden.Completada, 20m);   // Último minuto del último día.

        var resumen = _servicio.VentasPorPeriodo(new DateTime(2026, 12, 1), new DateTime(2026, 12, 5));

        Assert.Equal(2, resumen.Ordenes);
        Assert.Equal(30m, resumen.Total);
    }

    [Fact]
    public void VentasPorPeriodo_AgrupaPorDiaEnOrdenCronologico()
    {
        AgregarOrden(new DateTime(2026, 12, 3, 9, 0, 0), EstadoOrden.Completada, 30m);
        AgregarOrden(new DateTime(2026, 12, 1, 9, 0, 0), EstadoOrden.Completada, 10m);
        AgregarOrden(new DateTime(2026, 12, 3, 12, 0, 0), EstadoOrden.Completada, 5m);

        var resumen = _servicio.VentasPorPeriodo(new DateTime(2026, 12, 1), new DateTime(2026, 12, 31));

        Assert.Equal(2, resumen.Dias.Count);
        Assert.Equal(new DateTime(2026, 12, 1), resumen.Dias[0].Fecha);
        Assert.Equal(10m, resumen.Dias[0].Total);
        Assert.Equal(new DateTime(2026, 12, 3), resumen.Dias[1].Fecha);
        Assert.Equal(35m, resumen.Dias[1].Total);
    }

    [Fact]
    public void VentasPorPeriodo_SinVentas_DevuelveCeros()
    {
        var resumen = _servicio.VentasPorPeriodo(new DateTime(2026, 12, 1), new DateTime(2026, 12, 5));

        Assert.Empty(resumen.Dias);
        Assert.Equal(0, resumen.Ordenes);
        Assert.Equal(0m, resumen.Total);
    }

    [Fact]
    public void VentasPorPeriodo_FechaInicialPosteriorALaFinal_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => _servicio.VentasPorPeriodo(new DateTime(2026, 12, 5), new DateTime(2026, 12, 1)));
    }

    [Fact]
    public void ValidarPeriodo_FechaInicialPosteriorALaFinal_DevuelveError()
    {
        Assert.False(_servicio.ValidarPeriodo(new DateTime(2026, 12, 5), new DateTime(2026, 12, 1)).EsValido);
    }

    [Fact]
    public void ValidarPeriodo_MismoDia_EsValido()
    {
        Assert.True(_servicio.ValidarPeriodo(new DateTime(2026, 12, 1), new DateTime(2026, 12, 1)).EsValido);
    }

    [Fact]
    public void ProductosConPocoStock_UsaElUmbralPredeterminadoYOrdenaPorStock()
    {
        AgregarProducto("Normal", "Hogar", 6);   // Por encima del umbral (5): no aparece.
        AgregarProducto("Justo", "Hogar", 5);    // Igual al umbral: aparece.
        AgregarProducto("Agotado", "Hogar", 0);

        var productos = _servicio.ProductosConPocoStock();

        Assert.Equal(new[] { "Agotado", "Justo" }, productos.Select(p => p.Name));
    }

    [Fact]
    public void ProductosConPocoStock_SigueElUmbralDeLaConfiguracion()
    {
        AgregarProducto("Medio", "Hogar", 8);
        Assert.Empty(_servicio.ProductosConPocoStock());

        _configuracion.Guardar("Mi Tienda", 10);

        Assert.Single(_servicio.ProductosConPocoStock());
    }

    [Fact]
    public void ProductosConPocoStock_DevuelveCopias()
    {
        AgregarProducto("Agotado", "Hogar", 0);

        var copia = _servicio.ProductosConPocoStock()[0];
        copia.Name = "Cambiado fuera del servicio";

        Assert.Equal("Agotado", _productos.Items[0].Name);
    }

    [Fact]
    public void ValorInventario_AgrupaPorCategoriaYSumaPrecioPorStock()
    {
        AgregarProducto("A", "Hogar", stock: 2, precio: 10m);   // 20
        AgregarProducto("B", "Hogar", stock: 3, precio: 5m);    // 15
        AgregarProducto("C", "Ropa", stock: 4, precio: 25m);    // 100

        var resumen = _servicio.ValorInventario();

        Assert.Equal(2, resumen.Categorias.Count);

        var hogar = resumen.Categorias.Single(c => c.Categoria == "Hogar");
        Assert.Equal(2, hogar.Productos);
        Assert.Equal(5, hogar.Unidades);
        Assert.Equal(35m, hogar.Valor);

        Assert.Equal(9, resumen.Unidades);
        Assert.Equal(135m, resumen.Valor);
    }

    [Fact]
    public void ValorInventario_SinProductos_DevuelveCeros()
    {
        var resumen = _servicio.ValorInventario();

        Assert.Empty(resumen.Categorias);
        Assert.Equal(0, resumen.Unidades);
        Assert.Equal(0m, resumen.Valor);
    }
}
