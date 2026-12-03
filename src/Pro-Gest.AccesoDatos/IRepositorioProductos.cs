// src/Pro-Gest.AccesoDatos/IRepositorioProductos.cs
using System.ComponentModel;
using Pro_Gest.Entidades;

namespace Pro_Gest.AccesoDatos;

/// <summary>
/// Contrato de almacenamiento de productos. Solo guarda y entrega datos:
/// no valida reglas de negocio (eso es responsabilidad de Negocio).
/// </summary>
public interface IRepositorioProductos
{
    /// <summary>
    /// Lista observable: el DataGridView se refresca solo al enlazarla.
    /// Es de SOLO LECTURA por convención: nadie fuera de AccesoDatos debe llamar Add/Remove.
    /// </summary>
    BindingList<Producto> Productos { get; }

    /// <summary>
    /// Guarda una copia del producto con un Id nuevo y devuelve el producto guardado.
    /// </summary>
    Producto Agregar(Producto producto);
}