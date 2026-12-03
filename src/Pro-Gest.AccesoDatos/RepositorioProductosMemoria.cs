// src/Pro-Gest.AccesoDatos/RepositorioProductosMemoria.cs
using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos;

/// <summary>
/// Almacenamiento temporal en memoria. Los datos se pierden al cerrar la aplicación.
/// </summary>
public class RepositorioProductosMemoria : IRepositorioProductos
{
    // Contador que nunca retrocede: evita IDs duplicados aunque se eliminen productos.
    private int _ultimoId;

    public BindingList<Producto> Productos { get; } = new();

    public Producto Agregar(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);

        // Se guarda una copia: si el llamador modifica su objeto después,
        // lo almacenado no cambia sin pasar por la validación.
        var guardado = new Producto
        {
            Id = ++_ultimoId,          // Siempre se asigna aquí, aunque llegue con Id.
            Name = producto.Name,
            Price = producto.Price,
            Stock = producto.Stock,
            Category = producto.Category
        };

        Productos.Add(guardado);       // Dispara ListChanged y la grilla se actualiza.
        return guardado;
    }
}