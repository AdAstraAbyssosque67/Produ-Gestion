// src/Pro-Gest.Negocio/ServicioProductos.cs
using System.ComponentModel;
using Pro_Gest.AccesoDatos;
using Pro_Gest.Entidades;
using Pro_Gest.Negocio.Validacion;

namespace Pro_Gest.Negocio;

/// <summary>
/// Punto de entrada de la interfaz: valida las reglas y, si pasan, guarda el producto.
/// </summary>
public class ServicioProductos
{
    private readonly IRepositorioProductos _repositorio;
    private readonly ValidadorProducto _validador;

    public ServicioProductos(IRepositorioProductos repositorio, ValidadorProducto validador)
    {
        ArgumentNullException.ThrowIfNull(repositorio);
        ArgumentNullException.ThrowIfNull(validador);
        _repositorio = repositorio;
        _validador = validador;
    }

    /// <summary>Lista para enlazar al DataGridView. No agregar ni quitar elementos directamente.</summary>
    public BindingList<Producto> Productos => _repositorio.Productos;

    /// <summary>
    /// Registra un producto. Si incumple alguna regla, no se guarda y se devuelven todos los errores.
    /// </summary>
    public ResultadoValidacion Registrar(Producto producto)
    {
        var resultado = _validador.Validar(producto);   // Lanza ArgumentNullException si es null.

        if (resultado.EsValido)
            _repositorio.Agregar(producto);

        return resultado;
    }
}