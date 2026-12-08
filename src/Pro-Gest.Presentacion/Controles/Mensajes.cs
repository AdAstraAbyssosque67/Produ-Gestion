namespace Pro_Gest.Presentacion.Controles;

// Cuadros de mensaje con un texto consistente en toda la aplicación.
internal static class Mensajes
{
    // Muestra todos los errores a la vez, para que el usuario los corrija de una sola vez.
    public static void MostrarErrores(IWin32Window propietario, string titulo, IEnumerable<string> errores)
    {
        string texto = string.Join(Environment.NewLine, errores.Select(e => "• " + e));
        MessageBox.Show(propietario, texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Pide confirmación. El botón por defecto es "No" para evitar borrados accidentales.
    public static bool Confirmar(IWin32Window propietario, string titulo, string pregunta)
    {
        var respuesta = MessageBox.Show(
            propietario, pregunta, titulo,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        return respuesta == DialogResult.Yes;
    }
}
