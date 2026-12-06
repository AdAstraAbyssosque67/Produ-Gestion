using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

/// <summary>
/// Contrato de almacenamiento de una entidad. Solo guarda y entrega datos:
/// no valida reglas de negocio (eso es responsabilidad de la capa Negocio).
/// </summary>
public interface IRepositorio<T> where T : class, IEntidad
{
    /// <summary>
    /// Lista observable: un DataGridView enlazado a ella se refresca solo.
    /// Es de solo lectura por convención: quien quiera cambiarla debe usar los métodos del repositorio.
    /// </summary>
    BindingList<T> Items { get; }

    /// <summary>Guarda una copia con un Id nuevo y devuelve una copia de lo guardado.</summary>
    T Agregar(T entidad);

    /// <summary>Reemplaza la entidad con el mismo Id. Devuelve false si no existe.</summary>
    bool Actualizar(T entidad);

    /// <summary>Elimina la entidad con ese Id. Devuelve false si no existe.</summary>
    bool Eliminar(int id);

    /// <summary>Devuelve una copia de la entidad, o null si no existe.</summary>
    T? ObtenerPorId(int id);
}
