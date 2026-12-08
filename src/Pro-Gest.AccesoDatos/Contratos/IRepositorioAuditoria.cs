using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

// 
// El historial de auditoría solo admite agregar: no hay métodos para modificar ni borrar registros.
// 
public interface IRepositorioAuditoria
{
    // Lista observable para mostrar en pantalla. No debe modificarse directamente.
    BindingList<RegistroAuditoria> Registros { get; }

    RegistroAuditoria Agregar(RegistroAuditoria registro);
}
