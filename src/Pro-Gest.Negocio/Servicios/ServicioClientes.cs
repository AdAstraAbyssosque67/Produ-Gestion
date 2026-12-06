using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>Gestiona los clientes: valida, guarda y deja constancia en la auditoría.</summary>
public class ServicioClientes
{
    private const string EntidadAuditada = "Cliente";

    private readonly IRepositorioClientes _repositorio;
    private readonly ValidadorCliente _validador;
    private readonly IRepositorioOrdenes _ordenes;
    private readonly IAuditor _auditor;

    public ServicioClientes(
        IRepositorioClientes repositorio,
        ValidadorCliente validador,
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

    /// <summary>Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.</summary>
    public BindingList<Cliente> Clientes => _repositorio.Items;

    public ResultadoValidacion Registrar(Cliente cliente)
    {
        var resultado = _validador.Validar(cliente);
        if (!resultado.EsValido)
            return resultado;

        var guardado = _repositorio.Agregar(Normalizar(cliente));
        _auditor.Registrar(AccionAuditoria.Alta, EntidadAuditada, guardado.Id, Describir(guardado));

        return resultado;
    }

    public ResultadoValidacion Actualizar(Cliente cliente)
    {
        var resultado = _validador.Validar(cliente);
        if (!resultado.EsValido)
            return resultado;

        var anterior = _repositorio.ObtenerPorId(cliente.Id);
        if (anterior is null)
            return ResultadoValidacion.Fallido("El cliente ya no existe.");

        var nuevo = Normalizar(cliente);
        _repositorio.Actualizar(nuevo);
        _auditor.Registrar(AccionAuditoria.Modificacion, EntidadAuditada, nuevo.Id,
            $"{Describir(anterior)} → {Describir(nuevo)}");

        return resultado;
    }

    public ResultadoValidacion Eliminar(int id)
    {
        var existente = _repositorio.ObtenerPorId(id);
        if (existente is null)
            return ResultadoValidacion.Fallido("El cliente ya no existe.");

        // Un cliente con órdenes no se elimina: las órdenes perderían su historial.
        int enOrdenes = _ordenes.Items.Count(o => o.CustomerId == id);
        if (enOrdenes > 0)
        {
            return ResultadoValidacion.Fallido(
                $"No se puede eliminar al cliente '{existente.Name}': tiene {enOrdenes} orden(es).");
        }

        _repositorio.Eliminar(id);
        _auditor.Registrar(AccionAuditoria.Baja, EntidadAuditada, id, Describir(existente));

        return ResultadoValidacion.Exitoso();
    }

    private static Cliente Normalizar(Cliente cliente) => new()
    {
        Id = cliente.Id,
        Name = cliente.Name.Trim(),
        Document = cliente.Document.Trim(),
        Phone = (cliente.Phone ?? string.Empty).Trim(),
        Email = (cliente.Email ?? string.Empty).Trim()
    };

    private static string Describir(Cliente c) => $"{c.Name} | documento {c.Document}";
}
