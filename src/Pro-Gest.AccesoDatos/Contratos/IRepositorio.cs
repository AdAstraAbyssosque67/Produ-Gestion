using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Contratos;

// 
// Contrato de almacenamiento de una entidad. Solo guarda y entrega datos:
// no valida reglas de negocio (eso es responsabilidad de la capa Negocio).
// 
public interface IRepositorio<T> where T : class, IEntidad
{
    // 
    // Lista observable: un DataGridView enlazado a ella se refresca solo.
    // Es de solo lectura por convención: quien quiera cambiarla debe usar los métodos del repositorio.
    // 
    BindingList<T> Items { get; }

    // Guarda una copia con un Id nuevo y devuelve una copia de lo guardado.
    T Agregar(T entidad);

    // Reemplaza la entidad con el mismo Id. Devuelve false si no existe.
    bool Actualizar(T entidad);

    // Elimina la entidad con ese Id. Devuelve false si no existe.
    bool Eliminar(int id);

    // Devuelve una copia de la entidad, o null si no existe.
    T? ObtenerPorId(int id);
}
