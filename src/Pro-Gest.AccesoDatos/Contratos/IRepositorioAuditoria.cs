using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

/// <summary>
/// El historial de auditoría solo admite agregar: no hay métodos para modificar ni borrar registros.
/// </summary>
public interface IRepositorioAuditoria
{
    /// <summary>Lista observable para mostrar en pantalla. No debe modificarse directamente.</summary>
    BindingList<RegistroAuditoria> Registros { get; }

    RegistroAuditoria Agregar(RegistroAuditoria registro);
}
