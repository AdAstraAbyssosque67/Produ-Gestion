using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Validacion;

/// <summary>
/// Aplica las reglas de negocio de un producto. No conoce la interfaz ni cómo se almacenan los datos.
/// </summary>
public class ValidadorProducto
{
    private readonly IRepositorioCategorias _categorias;

    public ValidadorProducto(IRepositorioCategorias categorias)
    {
        ArgumentNullException.ThrowIfNull(categorias);
        _categorias = categorias;
    }

    public ResultadoValidacion Validar(Producto producto)
    {
        // Producto null es un error de programación, no un dato inválido del usuario.
        ArgumentNullException.ThrowIfNull(producto);

        var errores = new List<string>();

        // Regla 1: nombre obligatorio (IsNullOrWhiteSpace rechaza también "   ").
        if (string.IsNullOrWhiteSpace(producto.Name))
            errores.Add("El nombre del producto es obligatorio.");

        // Regla 2: precio siempre mayor a cero (0 también es inválido).
        if (producto.Price <= 0)
            errores.Add("El precio debe ser mayor a cero.");

        // Regla 3: stock puede ser cero, nunca negativo.
        if (producto.Stock < 0)
            errores.Add("El stock no puede ser negativo.");

        // Regla 4: categoría asignada y existente entre las categorías registradas (comparación exacta).
        if (string.IsNullOrWhiteSpace(producto.Category))
        {
            errores.Add("Debe asignar una categoría al producto.");
        }
        else if (!_categorias.Items.Any(c => string.Equals(c.Name, producto.Category, StringComparison.Ordinal)))
        {
            errores.Add($"La categoría '{producto.Category}' no existe.");
        }

        return new ResultadoValidacion(errores);
    }
}
