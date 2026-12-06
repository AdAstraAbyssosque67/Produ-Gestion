namespace Pro_Gest.Presentacion.Controles;

/// <summary>Cuadros de mensaje con un texto consistente en toda la aplicación.</summary>
internal static class Mensajes
{
    /// <summary>Muestra todos los errores a la vez, para que el usuario los corrija de una sola vez.</summary>
    public static void MostrarErrores(IWin32Window propietario, string titulo, IEnumerable<string> errores)
    {
        string texto = string.Join(Environment.NewLine, errores.Select(e => "• " + e));
        MessageBox.Show(propietario, texto, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Pide confirmación. El botón por defecto es "No" para evitar borrados accidentales.</summary>
    public static bool Confirmar(IWin32Window propietario, string titulo, string pregunta)
    {
        var respuesta = MessageBox.Show(
            propietario, pregunta, titulo,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

        return respuesta == DialogResult.Yes;
    }
}
