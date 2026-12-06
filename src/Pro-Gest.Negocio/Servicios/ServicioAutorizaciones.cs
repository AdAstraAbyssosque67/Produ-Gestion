using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>
/// Autorizaciones de anulación: cualquier usuario con sesión puede pedir anular una orden,
/// y un administrador la aprueba (la orden se anula) o la rechaza.
/// </summary>
public class ServicioAutorizaciones
{
    private const string EntidadAuditada = "Autorización";

    private readonly IRepositorioSolicitudes _solicitudes;
    private readonly IRepositorioOrdenes _ordenes;
    private readonly ServicioOrdenes _servicioOrdenes;
    private readonly SesionUsuario _sesion;
    private readonly IAuditor _auditor;
    private readonly TimeProvider _reloj;

    public ServicioAutorizaciones(
        IRepositorioSolicitudes solicitudes,
        IRepositorioOrdenes ordenes,
        ServicioOrdenes servicioOrdenes,
        SesionUsuario sesion,
        IAuditor auditor,
        TimeProvider? reloj = null)
    {
        ArgumentNullException.ThrowIfNull(solicitudes);
        ArgumentNullException.ThrowIfNull(ordenes);
        ArgumentNullException.ThrowIfNull(servicioOrdenes);
        ArgumentNullException.ThrowIfNull(sesion);
        ArgumentNullException.ThrowIfNull(auditor);

        _solicitudes = solicitudes;
        _ordenes = ordenes;
        _servicioOrdenes = servicioOrdenes;
        _sesion = sesion;
        _auditor = auditor;
        _reloj = reloj ?? TimeProvider.System;
    }

    /// <summary>Lista para enlazar a la interfaz. No agregar ni quitar elementos directamente.</summary>
    public BindingList<SolicitudAnulacion> Solicitudes => _solicitudes.Items;

    public ResultadoValidacion SolicitarAnulacion(int ordenId, string motivo)
    {
        if (!_sesion.EstaAutenticado)
            return ResultadoValidacion.Fallido("Debe iniciar sesión para solicitar una anulación.");

        var errores = new List<string>();
        string razon = (motivo ?? string.Empty).Trim();

        if (razon.Length == 0)
            errores.Add("Debe indicar el motivo de la anulación.");

        var orden = _ordenes.ObtenerPorId(ordenId);
        if (orden is null)
        {
            errores.Add("La orden no existe.");
        }
        else if (orden.Status == EstadoOrden.Anulada)
        {
            errores.Add("La orden ya está anulada.");
        }
        else if (_solicitudes.Items.Any(s => s.OrderId == ordenId && s.Status == EstadoSolicitud.Pendiente))
        {
            errores.Add("Ya hay una solicitud pendiente para esta orden.");
        }

        if (errores.Count > 0)
            return new ResultadoValidacion(errores);

        var creada = _solicitudes.Agregar(new SolicitudAnulacion
        {
            OrderId = ordenId,
            RequestedBy = _sesion.NombreUsuarioActual,
            RequestedAt = Ahora(),
            Reason = razon,
            Status = EstadoSolicitud.Pendiente
        });

        _auditor.Registrar(AccionAuditoria.Autorizacion, EntidadAuditada, creada.Id,
            $"Solicitud de anulación de la orden {ordenId}. Motivo: {razon}");

        return ResultadoValidacion.Exitoso();
    }

    /// <summary>Aprueba la solicitud y anula la orden. Solo un administrador.</summary>
    public ResultadoValidacion Aprobar(int solicitudId)
    {
        var problema = ValidarResolucion(solicitudId, out var solicitud);
        if (problema is not null)
            return problema;

        var anulacion = _servicioOrdenes.Anular(
            solicitud!.OrderId,
            $"Autorizada por {_sesion.NombreUsuarioActual}. Motivo: {solicitud.Reason}");

        if (!anulacion.EsValido)
            return anulacion;

        Resolver(solicitud, EstadoSolicitud.Aprobada);
        return ResultadoValidacion.Exitoso();
    }

    /// <summary>Rechaza la solicitud; la orden no cambia. Solo un administrador.</summary>
    public ResultadoValidacion Rechazar(int solicitudId)
    {
        var problema = ValidarResolucion(solicitudId, out var solicitud);
        if (problema is not null)
            return problema;

        Resolver(solicitud!, EstadoSolicitud.Rechazada);
        return ResultadoValidacion.Exitoso();
    }

    private ResultadoValidacion? ValidarResolucion(int solicitudId, out SolicitudAnulacion? solicitud)
    {
        solicitud = null;

        if (!_sesion.EsAdministrador)
            return ResultadoValidacion.Fallido("Solo un administrador puede resolver solicitudes.");

        solicitud = _solicitudes.ObtenerPorId(solicitudId);
        if (solicitud is null)
            return ResultadoValidacion.Fallido("La solicitud ya no existe.");

        if (solicitud.Status != EstadoSolicitud.Pendiente)
            return ResultadoValidacion.Fallido("La solicitud ya fue resuelta.");

        return null;
    }

    private void Resolver(SolicitudAnulacion solicitud, EstadoSolicitud estado)
    {
        solicitud.Status = estado;
        solicitud.ResolvedBy = _sesion.NombreUsuarioActual;
        solicitud.ResolvedAt = Ahora();
        _solicitudes.Actualizar(solicitud);

        _auditor.Registrar(AccionAuditoria.Autorizacion, EntidadAuditada, solicitud.Id,
            $"Solicitud de anulación de la orden {solicitud.OrderId}: {estado}");
    }

    private DateTime Ahora() => _reloj.GetLocalNow().DateTime;
}
