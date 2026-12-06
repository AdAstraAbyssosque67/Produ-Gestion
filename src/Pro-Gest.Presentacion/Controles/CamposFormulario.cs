namespace Pro_Gest.Presentacion.Controles;

/// <summary>
/// Lista de campos (etiqueta + control) que una vista declara para su formulario.
/// La vista base los coloca en dos columnas.
/// </summary>
internal sealed class CamposFormulario
{
    private readonly List<(string Etiqueta, Control Control)> _campos = new();

    public IReadOnlyList<(string Etiqueta, Control Control)> Items => _campos;

    public void Agregar(string etiqueta, Control control)
    {
        ArgumentNullException.ThrowIfNull(control);
        _campos.Add((etiqueta, control));
    }
}
