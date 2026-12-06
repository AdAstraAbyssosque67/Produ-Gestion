using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Reportes de solo lectura: ventas por período, productos con poco stock y valor del inventario.
/// Los cálculos viven aquí (y no en la pantalla) para poder probarlos.
/// </summary>
public class ServicioReportes
{
    private readonly IRepositorioOrdenes _ordenes;
    private readonly IRepositorioProductos _productos;
    private readonly ServicioConfiguracion _configuracion;

    public ServicioReportes(
        IRepositorioOrdenes ordenes,
        IRepositorioProductos productos,
        ServicioConfiguracion configuracion)
    {
        ArgumentNullException.ThrowIfNull(ordenes);
        ArgumentNullException.ThrowIfNull(productos);
        ArgumentNullException.ThrowIfNull(configuracion);

        _ordenes = ordenes;
        _productos = productos;
        _configuracion = configuracion;
    }

    public ResultadoValidacion ValidarPeriodo(DateTime desde, DateTime hasta) =>
        desde.Date > hasta.Date
            ? ResultadoValidacion.Fallido("La fecha inicial no puede ser posterior a la fecha final.")
            : ResultadoValidacion.Exitoso();

    /// <summary>Ventas completadas entre dos fechas (ambas incluidas). Las órdenes anuladas no cuentan.</summary>
    public ResumenVentas VentasPorPeriodo(DateTime desde, DateTime hasta)
    {
        if (desde.Date > hasta.Date)
            throw new ArgumentException("La fecha inicial no puede ser posterior a la fecha final.", nameof(desde));

        var completadas = _ordenes.Items
            .Where(o => o.Status == EstadoOrden.Completada
                        && o.Timestamp.Date >= desde.Date
                        && o.Timestamp.Date <= hasta.Date)
            .ToList();

        var dias = completadas
            .GroupBy(o => o.Timestamp.Date)
            .OrderBy(g => g.Key)
            .Select(g => new VentaDia(g.Key, g.Count(), g.Sum(o => o.Total)))
            .ToList();

        return new ResumenVentas(dias, completadas.Count, completadas.Sum(o => o.Total));
    }

    /// <summary>Productos cuyo stock es igual o menor al umbral de la configuración, del más escaso al menos.</summary>
    public IReadOnlyList<Producto> ProductosConPocoStock()
    {
        int umbral = _configuracion.UmbralStockBajo;

        return _productos.Items
            .Where(p => p.Stock <= umbral)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Name)
            .Select(p => new Producto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                Category = p.Category
            })
            .ToList();
    }

    /// <summary>Valor del inventario (precio por stock) agrupado por categoría.</summary>
    public ResumenInventario ValorInventario()
    {
        var categorias = _productos.Items
            .GroupBy(p => p.Category)
            .OrderBy(g => g.Key)
            .Select(g => new ValorCategoria(
                g.Key,
                g.Count(),
                g.Sum(p => p.Stock),
                g.Sum(p => p.Price * p.Stock)))
            .ToList();

        return new ResumenInventario(
            categorias,
            categorias.Sum(c => c.Unidades),
            categorias.Sum(c => c.Valor));
    }
}
