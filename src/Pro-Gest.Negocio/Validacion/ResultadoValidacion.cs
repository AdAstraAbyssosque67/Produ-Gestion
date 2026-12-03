// src/Pro-Gest.Negocio/Validacion/ResultadoValidacion.cs
namespace Pro_Gest.Negocio.Validacion;

/// <summary>
/// Resultado inmutable de validar un objeto: éxito o lista de errores.
/// </summary>
public sealed class ResultadoValidacion
{
    public ResultadoValidacion(IEnumerable<string> errores)
    {
        // Copia defensiva: quien creó la lista no puede modificarla después.
        Errores = errores.ToList().AsReadOnly();
    }

    public IReadOnlyList<string> Errores { get; }

    public bool EsValido => Errores.Count == 0;
}