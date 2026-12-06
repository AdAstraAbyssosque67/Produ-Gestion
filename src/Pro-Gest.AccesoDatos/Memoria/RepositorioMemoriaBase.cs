using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos.Memoria;

/// <summary>
/// Lógica común de los repositorios en memoria: asignación de Id, copias defensivas y CRUD.
/// Los datos se pierden al cerrar la aplicación.
/// </summary>
public abstract class RepositorioMemoriaBase<T> where T : class, IEntidad
{
    // Contador que nunca retrocede: evita IDs duplicados aunque se eliminen elementos.
    private int _ultimoId;

    public BindingList<T> Items { get; } = new();

    public T Agregar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        // Se guarda una copia: si el llamador modifica su objeto después,
        // lo almacenado no cambia sin pasar por la validación.
        var guardada = Clonar(entidad);
        guardada.Id = ++_ultimoId;
        Items.Add(guardada);   // Dispara ListChanged y las grillas enlazadas se actualizan.

        // Se devuelve otra copia para no filtrar la instancia que vive dentro del almacén.
        return Clonar(guardada);
    }

    public bool Actualizar(T entidad)
    {
        ArgumentNullException.ThrowIfNull(entidad);

        int indice = BuscarIndice(entidad.Id);
        if (indice < 0)
            return false;

        // Reemplazar el elemento (en vez de editarlo) hace que BindingList avise del cambio.
        Items[indice] = Clonar(entidad);
        return true;
    }

    public bool Eliminar(int id)
    {
        int indice = BuscarIndice(id);
        if (indice < 0)
            return false;

        Items.RemoveAt(indice);
        return true;
    }

    public T? ObtenerPorId(int id)
    {
        int indice = BuscarIndice(id);
        return indice < 0 ? null : Clonar(Items[indice]);
    }

    /// <summary>Crea una copia independiente (incluido el Id) de la entidad.</summary>
    protected abstract T Clonar(T origen);

    private int BuscarIndice(int id)
    {
        for (int i = 0; i < Items.Count; i++)
        {
            if (Items[i].Id == id)
                return i;
        }

        return -1;
    }
}
