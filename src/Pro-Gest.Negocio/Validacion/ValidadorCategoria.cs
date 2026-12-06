using Pro_Gest.AccesoDatos.Contratos;
using Pro_Gest.Entidades;

namespace Pro_Gest.Negocio.Validacion;

/// <summary>Reglas de negocio de una categoría.</summary>
public class ValidadorCategoria
{
    public const int LongitudMaximaNombre = 50;
    public const int LongitudMaximaDescripcion = 200;

    private readonly IRepositorioCategorias _categorias;

    public ValidadorCategoria(IRepositorioCategorias categorias)
    {
        ArgumentNullException.ThrowIfNull(categorias);
        _categorias = categorias;
    }

    public ResultadoValidacion Validar(Categoria categoria)
    {
        ArgumentNullException.ThrowIfNull(categoria);

        var errores = new List<string>();
        string nombre = (categoria.Name ?? string.Empty).Trim();

        if (nombre.Length == 0)
        {
            errores.Add("El nombre de la categoría es obligatorio.");
        }
        else if (nombre.Length > LongitudMaximaNombre)
        {
            errores.Add($"El nombre no puede superar los {LongitudMaximaNombre} caracteres.");
        }
        else if (_categorias.Items.Any(c => c.Id != categoria.Id &&
                     string.Equals(c.Name.Trim(), nombre, StringComparison.OrdinalIgnoreCase)))
        {
            // c.Id != categoria.Id: al editar, la categoría no choca consigo misma.
            errores.Add($"Ya existe una categoría llamada '{nombre}'.");
        }

        if ((categoria.Description ?? string.Empty).Length > LongitudMaximaDescripcion)
            errores.Add($"La descripción no puede superar los {LongitudMaximaDescripcion} caracteres.");

        return new ResultadoValidacion(errores);
    }
}
