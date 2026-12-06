namespace Pro_Gest.Presentacion.Controles;

/// <summary>Piezas de interfaz adicionales que completan a FabricaControles y Mensajes.</summary>
internal static class ControlesExtra
{
    public static readonly Font FuenteValor = new("Segoe UI Semibold", 20f);
    public static readonly Font FuenteSeccion = new("Segoe UI Semibold", 8f);

    public static DateTimePicker CrearFecha() => new()
    {
        Format = DateTimePickerFormat.Short
    };

    public static void Informar(IWin32Window propietario, string titulo, string texto)
    {
        MessageBox.Show(propietario, texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
