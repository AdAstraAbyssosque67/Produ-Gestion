namespace Pro_Gest.Negocio.Validacion;

/// <summary>
/// Resultado inmutable de una operación de negocio: éxito o lista de errores.
/// Se usa tanto para validar datos como para informar por qué no se pudo registrar, editar o eliminar.
/// </summary>
public sealed class ResultadoValidacion
{
    public ResultadoValidacion(IEnumerable<string> errores)
    {
        ArgumentNullException.ThrowIfNull(errores);

        // Copia defensiva: quien creó la lista no puede modificarla después.
        Errores = errores.ToList().AsReadOnly();
    }

    public IReadOnlyList<string> Errores { get; }

    public bool EsValido => Errores.Count == 0;

    public static ResultadoValidacion Exitoso() => new(Array.Empty<string>());

    public static ResultadoValidacion Fallido(params string[] errores) => new(errores);
}
