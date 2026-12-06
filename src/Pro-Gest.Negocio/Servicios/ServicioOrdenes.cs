using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Órdenes de venta. Al registrar una orden se descuenta el stock de los productos;
/// al anularla se devuelve. Todo se valida antes de tocar nada, así una orden
/// nunca queda a medias.
/// </summary>
public class ServicioOrdenes
{
    private const string EntidadAuditada = "Orden";

    private readonly IRepositorioOrdenes _ordenes;
    private readonly IRepositorioProductos _productos;
    private readonly IRepositorioClientes _clientes;
    private readonly SesionUsuario _sesion;
    private readonly IAuditor _auditor;
    private readonly TimeProvider _reloj;

    public ServicioOrdenes(
        IRepositorioOrdenes ordenes,
        IRepositorioProductos productos,
        IRepositorioClientes clientes,
        SesionUsuario sesion,
        IAuditor auditor,
        TimeProvider? reloj = null)
    {
        ArgumentNullException.ThrowIfNull(ordenes);
        ArgumentNullException.ThrowIfNull(productos);
        ArgumentNullException.ThrowIfNull(clientes);
        ArgumentNullException.ThrowIfNull(sesion);
        ArgumentNullException.ThrowIfNull(auditor);

        _ordenes = ordenes;
        _productos = productos;
        _clientes = clientes;
        _sesion = sesion;
        _auditor = auditor;
        _reloj = reloj ?? TimeProvider.System;
    }

    /// <summary>Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.</summary>
    public BindingList<OrdenVenta> Ordenes => _ordenes.Items;

    /// <summary>
    /// Registra una orden. De cada línea solo se usan ProductId y Quantity:
    /// el nombre y el precio se copian del producto en este momento.
    /// </summary>
    public ResultadoValidacion Registrar(int clienteId, IReadOnlyCollection<LineaOrden> lineas)
    {
        ArgumentNullException.ThrowIfNull(lineas);

        var errores = new List<string>();

        var cliente = _clientes.ObtenerPorId(clienteId);
        if (cliente is null)
            errores.Add("Debe elegir un cliente existente.");

        if (lineas.Count == 0)
            errores.Add("La orden debe tener al menos un producto.");

        if (lineas.Any(l => l.Quantity <= 0))
            errores.Add("La cantidad de cada producto debe ser mayor a cero.");

        var lineasFinales = new List<LineaOrden>();
        var productosConStockNuevo = new List<Producto>();

        if (errores.Count == 0)
        {
            // Dos líneas del mismo producto suman sus cantidades para comprobar el stock.
            var cantidades = lineas
                .GroupBy(l => l.ProductId)
                .ToDictionary(g => g.Key, g => g.Sum(l => l.Quantity));

            foreach (var (productoId, cantidad) in cantidades)
            {
                var producto = _productos.ObtenerPorId(productoId);
                if (producto is null)
                {
                    errores.Add("Uno de los productos ya no existe.");
                    continue;
                }

                if (cantidad > producto.Stock)
                {
                    errores.Add($"Stock insuficiente de '{producto.Name}': hay {producto.Stock} y se piden {cantidad}.");
                    continue;
                }

                lineasFinales.Add(new LineaOrden
                {
                    ProductId = producto.Id,
                    ProductName = producto.Name,
                    Quantity = cantidad,
                    UnitPrice = producto.Price
                });

                producto.Stock -= cantidad;
                productosConStockNuevo.Add(producto);
            }
        }

        if (errores.Count > 0 || cliente is null)
            return new ResultadoValidacion(errores);

        // Ya está todo validado: ahora sí se aplican los cambios.
        foreach (var producto in productosConStockNuevo)
            _productos.Actualizar(producto);

        var orden = _ordenes.Agregar(new OrdenVenta
        {
            Timestamp = _reloj.GetLocalNow().DateTime,
            CustomerId = cliente.Id,
            CustomerName = cliente.Name,
            Status = EstadoOrden.Completada,
            Lines = lineasFinales
        });

        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, orden.Id,
            $"Cliente {orden.CustomerName} | {orden.Lines.Count} línea(s) | total {orden.Total:N2}");

        return ResultadoValidacion.Exitoso();
    }

    /// <summary>
    /// Anula una orden y devuelve el stock. Solo un administrador puede hacerlo;
    /// los demás usuarios deben pedir la autorización (ServicioAutorizaciones).
    /// </summary>
    public ResultadoValidacion Anular(int ordenId, string motivo)
    {
        if (!_sesion.EsAdministrador)
            return ResultadoValidacion.Fallido("Solo un administrador puede anular órdenes. Solicite la autorización.");

        var orden = _ordenes.ObtenerPorId(ordenId);
        if (orden is null)
            return ResultadoValidacion.Fallido("La orden ya no existe.");

        if (orden.Status == EstadoOrden.Anulada)
            return ResultadoValidacion.Fallido("La orden ya está anulada.");

        foreach (var linea in orden.Lines)
        {
            // Un producto con órdenes no se puede eliminar (ServicioProductos), así que siempre existe.
            var producto = _productos.ObtenerPorId(linea.ProductId);
            if (producto is null)
                continue;

            producto.Stock += linea.Quantity;
            _productos.Actualizar(producto);
        }

        orden.Status = EstadoOrden.Anulada;
        _ordenes.Actualizar(orden);

        string detalle = string.IsNullOrWhiteSpace(motivo) ? "Sin motivo indicado" : motivo.Trim();
        _auditor.Registrar(AccionAuditoria.Anulacion, EntidadAuditada, orden.Id, $"Orden anulada. {detalle}");

        return ResultadoValidacion.Exitoso();
    }
}
