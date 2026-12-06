using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Gestiona las categorías. Impide eliminar o renombrar una categoría
/// que ya tiene productos asignados, para no dejarlos con una categoría inexistente.
/// </summary>
public class ServicioCategorias
{
    private const string EntidadAuditada = "Categoría";

    private readonly IRepositorioCategorias _categorias;
    private readonly IRepositorioProductos _productos;
    private readonly ValidadorCategoria _validador;
    private readonly IAuditor _auditor;

    public ServicioCategorias(
        IRepositorioCategorias categorias,
        IRepositorioProductos productos,
        ValidadorCategoria validador,
        IAuditor auditor)
    {
        ArgumentNullException.ThrowIfNull(categorias);
        ArgumentNullException.ThrowIfNull(productos);
        ArgumentNullException.ThrowIfNull(validador);
        ArgumentNullException.ThrowIfNull(auditor);

        _categorias = categorias;
        _productos = productos;
        _validador = validador;
        _auditor = auditor;
    }

    /// <summary>Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.</summary>
    public BindingList<Categoria> Categorias => _categorias.Items;

    public ResultadoValidacion Registrar(Categoria categoria)
    {
        var resultado = _validador.Validar(categoria);
        if (!resultado.EsValido)
            return resultado;

        var guardada = _categorias.Agregar(Normalizar(categoria));
        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, guardada.Id, Describir(guardada));

        return resultado;
    }

    public ResultadoValidacion Actualizar(Categoria categoria)
    {
        var resultado = _validador.Validar(categoria);
        if (!resultado.EsValido)
            return resultado;

        var anterior = _categorias.ObtenerPorId(categoria.Id);
        if (anterior is null)
            return ResultadoValidacion.Fallido("La categoría ya no existe.");

        var nueva = Normalizar(categoria);

        bool cambioElNombre = !string.Equals(anterior.Name, nueva.Name, StringComparison.Ordinal);
        int enUso = ContarProductos(anterior.Name);
        if (cambioElNombre && enUso > 0)
        {
            return ResultadoValidacion.Fallido(
                $"No se puede renombrar la categoría '{anterior.Name}': tiene {enUso} producto(s) asignado(s).");
        }

        _categorias.Actualizar(nueva);
        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, nueva.Id,
            $"{Describir(anterior)} → {Describir(nueva)}");

        return resultado;
    }

    public ResultadoValidacion Eliminar(int id)
    {
        var existente = _categorias.ObtenerPorId(id);
        if (existente is null)
            return ResultadoValidacion.Fallido("La categoría ya no existe.");

        int enUso = ContarProductos(existente.Name);
        if (enUso > 0)
        {
            return ResultadoValidacion.Fallido(
                $"No se puede eliminar la categoría '{existente.Name}': tiene {enUso} producto(s) asignado(s).");
        }

        _categorias.Eliminar(id);
        _auditor.Registrar(AccionAuditoria.Baja, EntidadAuditada, id, Describir(existente));

        return ResultadoValidacion.Exitoso();
    }

    private int ContarProductos(string nombreCategoria) =>
        _productos.Items.Count(p => string.Equals(p.Category, nombreCategoria, StringComparison.Ordinal));

    private static Categoria Normalizar(Categoria categoria) => new()
    {
        Id = categoria.Id,
        Name = categoria.Name.Trim(),
        Description = (categoria.Description ?? string.Empty).Trim()
    };

    private static string Describir(Categoria c) =>
        string.IsNullOrWhiteSpace(c.Description) ? c.Name : $"{c.Name} ({c.Description})";
}
