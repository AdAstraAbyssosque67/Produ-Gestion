using System.ComponentModel;
using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

/// <summary>
/// Historial de auditoría en memoria. Aunque la clase base ofrece Actualizar y Eliminar,
/// el contrato IRepositorioAuditoria solo expone Agregar y la lista para mostrar.
/// </summary>
public class RepositorioAuditoriaMemoria : RepositorioMemoriaBase<RegistroAuditoria>, IRepositorioAuditoria
{
    public BindingList<RegistroAuditoria> Registros => Items;

    protected override RegistroAuditoria Clonar(RegistroAuditoria origen) => new()
    {
        Id = origen.Id,
        Timestamp = origen.Timestamp,
        UserName = origen.UserName,
        Action = origen.Action,
        Entity = origen.Entity,
        EntityId = origen.EntityId,
        Detail = origen.Detail
    };
}
