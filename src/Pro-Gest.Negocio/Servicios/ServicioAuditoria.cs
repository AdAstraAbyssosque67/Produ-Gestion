using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Seguridad;

namespace Pro_Gest.Negocio.Servicios;

/// <summary>Registra y expone el historial de auditoría. Es de solo lectura para la interfaz.</summary>
public class ServicioAuditoria : IAuditor
{
    private readonly IRepositorioAuditoria _repositorio;
    private readonly SesionUsuario _sesion;
    private readonly TimeProvider _reloj;

    public ServicioAuditoria(IRepositorioAuditoria repositorio, SesionUsuario sesion, TimeProvider? reloj = null)
    {
        ArgumentNullException.ThrowIfNull(repositorio);
        ArgumentNullException.ThrowIfNull(sesion);

        _repositorio = repositorio;
        _sesion = sesion;
        _reloj = reloj ?? TimeProvider.System;   // Inyectable para poder probar con una hora fija.
    }

    /// <summary>Lista para mostrar en pantalla. No agregar ni quitar elementos directamente.</summary>
    public BindingList<RegistroAuditoria> Registros => _repositorio.Registros;

    public void Registrar(AccionAuditoria accion, string entidad, int? entidadId, string detalle, string? usuario = null)
    {
        _repositorio.Agregar(new RegistroAuditoria
        {
            Timestamp = _reloj.GetLocalNow().DateTime,
            UserName = usuario ?? _sesion.NombreUsuarioActual,
            Action = accion,
            Entity = entidad,
            EntityId = entidadId,
            Detail = detalle
        });
    }
}
