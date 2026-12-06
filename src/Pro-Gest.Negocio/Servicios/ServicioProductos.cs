using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Punto de entrada de la interfaz para los productos: valida las reglas y, si pasan,
/// guarda el cambio y deja constancia en la auditoría.
/// </summary>
public class ServicioProductos
{
    private const string EntidadAuditada = "Producto";

    private readonly IRepositorioProductos _repositorio;
    private readonly ValidadorProducto _validador;
    private readonly IRepositorioOrdenes _ordenes;
    private readonly IAuditor _auditor;

    public ServicioProductos(
        IRepositorioProductos repositorio,
        ValidadorProducto validador,
        IRepositorioOrdenes ordenes,
        IAuditor auditor)
    {
        ArgumentNullException.ThrowIfNull(repositorio);
        ArgumentNullException.ThrowIfNull(validador);
        ArgumentNullException.ThrowIfNull(ordenes);
        ArgumentNullException.ThrowIfNull(auditor);

        _repositorio = repositorio;
        _validador = validador;
        _ordenes = ordenes;
        _auditor = auditor;
    }

    /// <summary>Lista para enlazar al DataGridView. No agregar ni quitar elementos directamente.</summary>
    public BindingList<Producto> Productos => _repositorio.Items;

    public ResultadoValidacion Registrar(Producto producto)
    {
        var resultado = _validador.Validar(producto);   // Lanza ArgumentNullException si es null.
        if (!resultado.EsValido)
            return resultado;

        var guardado = _repositorio.Agregar(Normalizar(producto));
        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, guardado.Id, Describir(guardado));

        return resultado;
    }

    public ResultadoValidacion Actualizar(Producto producto)
    {
        var resultado = _validador.Validar(producto);
        if (!resultado.EsValido)
            return resultado;

        var anterior = _repositorio.ObtenerPorId(producto.Id);
        if (anterior is null)
            return ResultadoValidacion.Fallido("El producto ya no existe.");

        var nuevo = Normalizar(producto);
        _repositorio.Actualizar(nuevo);
        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, nuevo.Id,
            $"{Describir(anterior)} → {Describir(nuevo)}");

        return resultado;
    }

    public ResultadoValidacion Eliminar(int id)
    {
        var existente = _repositorio.ObtenerPorId(id);
        if (existente is null)
            return ResultadoValidacion.Fallido("El producto ya no existe.");

        // Un producto que aparece en alguna orden no se elimina: las órdenes perderían su historial.
        int enOrdenes = _ordenes.Items.Count(o => o.Lines.Any(l => l.ProductId == id));
        if (enOrdenes > 0)
        {
            return ResultadoValidacion.Fallido(
                $"No se puede eliminar el producto '{existente.Name}': aparece en {enOrdenes} orden(es).");
        }

        _repositorio.Eliminar(id);
        _auditor.Registrar(AccionAuditoria.Baja, EntidadAuditada, id, Describir(existente));

        return ResultadoValidacion.Exitoso();
    }

    // Copia con el nombre sin espacios sobrantes: lo recibido no se modifica.
    private static Producto Normalizar(Producto producto) => new()
    {
        Id = producto.Id,
        Name = producto.Name.Trim(),
        Price = producto.Price,
        Stock = producto.Stock,
        Category = producto.Category
    };

    private static string Describir(Producto p) =>
        $"{p.Name} | {p.Category} | precio {p.Price:N2} | stock {p.Stock}";
}
